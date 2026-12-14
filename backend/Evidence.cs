using System.Drawing;
using System.Drawing.Imaging;
using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Point = NetTopologySuite.Geometries.Point;
using E = WorkEvidenceRow;
using IO = System.IO;

public record EvidenceDecision([Required(ErrorMessage = "Review status is required"), RegularExpression("^(NOT_REVIEWED|PENDING_REVIEW|APPROVED|REJECTED)$")] string ReviewStatus, string? ReviewNotes);
public static class EvidenceImages
{
    public static string Checksum(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
    public static string Mime(byte[] b)
    {
        if (b.Length < 8)
            throw new ApiFailure("File header is too small to be a valid image.");
        if (b[0] == 255 && b[1] == 216 && b[2] == 255)
            return "image/jpeg";
        if (b[0] == 137 && b[1] == 80 && b[2] == 78 && b[3] == 71)
            return "image/png";
        if (b.Length >= 12 && b.AsSpan(0, 4).SequenceEqual("RIFF"u8) && b.AsSpan(8, 4).SequenceEqual("WEBP"u8))
            return "image/webp";
        throw new ApiFailure("Invalid file format. Only genuine JPEG, PNG, and WebP images are permitted.");
    }
    public static void Coordinates(E row, WorkZonesRow zone)
    {
        row.GeofenceStatus = "UNVERIFIED_NO_GPS";
        if (row.Latitude == null || row.Longitude == null || zone.CenterLatitude == null || zone.CenterLongitude == null)
            return;
        var point = new Point((double)row.Longitude, (double)row.Latitude) { SRID = 4326 };
        var center = new Point((double)zone.CenterLongitude, (double)zone.CenterLatitude) { SRID = 4326 };
        const double rad = Math.PI / 180;
        double lat = point.Y * rad, lat2 = center.Y * rad;
        double a = Math.Pow(Math.Sin((lat2 - lat) / 2), 2) + Math.Cos(lat) * Math.Cos(lat2) * Math.Pow(Math.Sin((center.X * rad - point.X * rad) / 2), 2);
        var distance = 6371000 * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        row.DistanceFromZoneCenterMeters = Math.Round((decimal)distance, 2, MidpointRounding.AwayFromZero);
        row.GeofenceStatus = row.GpsAccuracyMeters > 50 ? "ACCURACY_TOO_LOW" : distance > zone.GeofenceRadiusMeters ? "OUT_OF_BOUNDS" : "VERIFIED";
    }
    public static byte[]? Decode(E row, byte[] bytes)
    {
        var mime = Mime(bytes);
        row.MimeType = mime;
        var meta = new Dictionary<string, object> { ["mimeType"] = mime };
        var stream = new MemoryStream(bytes, false);
        byte[]? preview = null;
        int width, height;
        if (mime == "image/webp")
        {
            if (bytes.Length < 30)
                throw new ApiFailure("Image content is corrupted and could not be rendered.");
            var b = bytes.AsSpan();
            if (b[15] == 88)
            {
                width = 1 + (BitConverter.ToInt32(b[24..]) & 0xffffff);
                height = 1 + b[27] + (b[28] << 8) + (b[29] << 16);
            }
            else if (b[15] == 76)
            {
                var dims = BitConverter.ToUInt32(b[21..]);
                width = 1 + (int)(dims & 16383);
                height = 1 + (int)((dims >> 14) & 16383);
            }
            else
            {
                width = BitConverter.ToUInt16(b[26..]) & 16383;
                height = BitConverter.ToUInt16(b[28..]) & 16383;
            }
        }
        else
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
                throw new PlatformNotSupportedException();
            try
            {
                using var image = Image.FromStream(stream, false, true);
                width = image.Width;
                height = image.Height;
                Validate(width, height);
                meta["width"] = width;
                meta["height"] = height;
                double ratio = Math.Min(1d, 400d / Math.Max(width, height));
                using var thumb = new Bitmap(Math.Max(1, (int)Math.Floor(width * ratio + .5)), Math.Max(1, (int)Math.Floor(height * ratio + .5)));
                using (var g = Graphics.FromImage(thumb))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(image, 0, 0, thumb.Width, thumb.Height);
                }
                using var memory = new MemoryStream();
                thumb.Save(memory, ImageFormat.Jpeg);
                preview = memory.ToArray();
                using var scaled = new Bitmap(9, 8);
                using (var g = Graphics.FromImage(scaled))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                    g.DrawImage(image, 0, 0, 9, 8);
                }
                int Gray(int x, int y)
                {
                    var c = scaled.GetPixel(x, y);
                    return (299 * c.R + 587 * c.G + 114 * c.B + 500) / 1000;
                }
                ulong hash = 0;
                for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                if (Gray(x, y) > Gray(x + 1, y))
                    hash |= 1UL << (y * 8 + x);
                row.PerceptualHash = hash.ToString("x16");
            }
            catch (ArgumentException) { throw new ApiFailure("Image content is corrupted and could not be rendered."); }
        }
        Validate(width, height);
        row.ImageWidth = width;
        row.ImageHeight = height;
        try
        {
            stream.Position = 0;
            var tags = ImageMetadataReader.ReadMetadata(stream);
            var exif = tags.OfType<ExifSubIfdDirectory>().FirstOrDefault();
            if (exif != null && exif.TryGetDateTime(ExifDirectoryBase.TagDateTimeOriginal, out var date))
            {
                row.CaptureTimestamp = new DateTimeOffset(date).ToUniversalTime();
                meta["exifCaptureDate"] = date.ToString("ddd MMM dd HH:mm:ss yyyy");
            }
            var camera = tags.OfType<ExifIfd0Directory>().FirstOrDefault();
            if (camera?.GetString(ExifDirectoryBase.TagMake) is string make)
                meta["cameraMake"] = make;
            if (camera?.GetString(ExifDirectoryBase.TagModel) is string model)
                meta["cameraModel"] = model;
            if (camera != null && camera.TryGetInt32(ExifDirectoryBase.TagOrientation, out int orientation))
                meta["orientation"] = orientation;
            var gpsDirectory = tags.OfType<GpsDirectory>().FirstOrDefault();
            meta["hasExifGps"] = false;
            if (gpsDirectory != null && gpsDirectory.TryGetGeoLocation(out var gps))
            {
                meta["hasExifGps"] = true;
                row.Latitude = Math.Round((decimal)gps.Latitude, 6, MidpointRounding.AwayFromZero);
                row.Longitude = Math.Round((decimal)gps.Longitude, 6, MidpointRounding.AwayFromZero);
                meta["gpsLatitude"] = row.Latitude.Value;
                meta["gpsLongitude"] = row.Longitude.Value;
            }
        }
        catch (Exception) { meta["exifStatus"] = "NOT_AVAILABLE"; }
        row.MetadataJson = JsonSerializer.Serialize(meta);
        return preview;
    }
    static void Validate(int width, int height)
    {
        if (width < 50 || height < 50)
            throw new ApiFailure($"Image dimensions ({width}x{height}) are smaller than minimum allowed (50x50).");
        if (width > 8000 || height > 8000)
            throw new ApiFailure($"Image dimensions ({width}x{height}) exceed maximum allowed (8000x8000).");
    }
    public static async Task Detect(InfraDb db, E row)
    {
        var match = await db.WorkEvidence.FirstOrDefaultAsync(e => !e.IsDeleted && e.ChecksumSha256 == row.ChecksumSha256);
        if (match != null)
        {
            row.DuplicateStatus = "DUPLICATE_CONFIRMED";
            row.DuplicateOfEvidenceId = match.Id;
            return;
        }
        if (row.PerceptualHash != null)
        {
            var hash = Convert.ToUInt64(row.PerceptualHash, 16);
            foreach (var item in await db.WorkEvidence.Where(e => e.ProjectId == row.ProjectId && !e.IsDeleted && e.PerceptualHash != null).ToListAsync())
            {
                if (ulong.TryParse(item.PerceptualHash, System.Globalization.NumberStyles.HexNumber, null, out var other) && BitOperations.PopCount(hash ^ other) <= 5)
                {
                    row.DuplicateStatus = "DUPLICATE_SUSPECTED";
                    row.DuplicateOfEvidenceId = item.Id;
                    return;
                }
            }
        }
        if (row.CaptureTimestamp is DateTimeOffset capture && row.ServerReceiptTimestamp is DateTimeOffset received && (capture > received.AddMinutes(5) || (long)(received - capture).TotalHours > 72))
            row.DuplicateStatus = "STALE_CAPTURE_TIMESTAMP";
    }
}
[Route("api/v1")]
public class EvidenceController(InfraDb context, AuditService auditLogger) : Operations(context, auditLogger)
{
    static readonly Dictionary<string, string> Categories = new() { ["BEFORE_WORK"] = "Before Work", ["WORK_IN_PROGRESS"] = "Work in Progress", ["AFTER_WORK"] = "After Work", ["COMPLETION"] = "Completion", ["CORRECTIVE_ACTION"] = "Corrective Action", ["MATERIAL_EVIDENCE"] = "Material Evidence", ["SITE_CONDITION"] = "Site Condition", ["COMPLETION_EVIDENCE"] = "Completion Evidence", ["SUPPORTING_DOCUMENT"] = "Supporting Document" };
    static string Title(string s) => string.Join(' ', s.Split('_').Select(x => x[..1] + x[1..].ToLowerInvariant()));
    static string Size(long bytes)
    {
        if (bytes < 1024)
            return bytes + " B";
        var n = (int)Math.Log(bytes, 1024);
        return $"{bytes / Math.Pow(1024, n):F1} {"KMGTPE"[n - 1]}B";
    }
    static byte[] Content(E e) => e.FileContent ?? throw new ApiFailure("Evidence bytes unavailable", 404);
    static ApiFailure Denied() => new("Access denied: Insufficient privileges to perform this operation.", 403);
    async Task<WorkAssignmentsRow> Assignment(string id)
    {
        var a = await db.WorkAssignments.FindAsync(id) ?? throw new ApiFailure("Work assignment not found: " + id);
        if (Role == "VENDOR" && !await db.Vendors.AnyAsync(v => v.Id == a.VendorId && v.UserId == Actor))
            throw Denied();
        if (Role == "PROJECT_MANAGER" && !await db.Projects.AnyAsync(p => p.Id == a.ProjectId && p.ProjectManagerId == Actor))
            throw Denied();
        return a;
    }
    async Task<E> Find(string id, bool access = true)
    {
        var e = await db.WorkEvidence.FirstOrDefaultAsync(e => !e.IsDeleted && e.Id == id) ?? throw new ApiFailure("Evidence not found: " + id);
        if (access)
            await Assignment(e.AssignmentId);
        return e;
    }
    async Task<object> Dto(E e)
    {
        var p = (await db.Projects.FindAsync(e.ProjectId))!;
        var z = (await db.WorkZones.FindAsync(e.WorkZoneId))!;
        var a = (await db.WorkAssignments.FindAsync(e.AssignmentId))!;
        var v = (await db.Vendors.FindAsync(e.VendorId))!;
        var u = (await db.Users.FindAsync(e.UploadedBy))!;
        var vision = await (from i in db.AiInferences join q in db.AiImageQuality on i.Id equals q.InferenceId
            where i.EvidenceId == e.Id orderby i.CreatedAt descending
            select new { i.ModelId, i.ModelVersion, q.QualityStatus, q.BlurScore }).FirstOrDefaultAsync();
        var measurement = await (from m in db.PhysicalMeasurements join q in db.QualityAssessments on m.AssessmentId equals q.Id
            join inspector in db.Users on m.InspectorId equals inspector.Id
            where q.AssignmentId == e.AssignmentId orderby m.MeasuredAt descending
            select new { m.MeasurementType, m.MeasuredValue, m.Unit, m.VerificationStatus, m.InstrumentReference, inspector.FullName }).FirstOrDefaultAsync();
        return new
        {
            vision, measurement,
            e.Id,
            e.EvidenceCode,
            e.ProjectId,
            p.ProjectName,
            p.ProjectCode,
            e.WorkZoneId,
            workZoneName = z.ZoneName,
            z.ZoneCode,
            z.Pincode,
            e.AssignmentId,
            a.AssignmentCode,
            a.WorkType,
            workTypeDisplayName = SchedulingService.Name(a.WorkType),
            e.VendorId,
            vendorName = v.CompanyName,
            v.VendorCode,
            uploadedById = u.Id,
            uploadedByName = u.FullName,
            uploadedByRole = u.Role,
            e.EvidenceCategory,
            evidenceCategoryDisplayName = Categories[e.EvidenceCategory],
            e.OriginalFileName,
            e.MimeType,
            e.FileSize,
            fileSizeFormatted = Size(e.FileSize),
            e.ChecksumSha256,
            e.ImageWidth,
            e.ImageHeight,
            e.CaptureTimestamp,
            e.UploadedAt,
            e.Description,
            e.Latitude,
            e.Longitude,
            e.MetadataJson,
            e.ProcessingStatus,
            processingStatusDisplayName = Title(e.ProcessingStatus),
            e.ReviewStatus,
            reviewStatusDisplayName = Title(e.ReviewStatus),
            e.ReviewNotes,
            reviewedByName = e.ReviewedBy == null ? null : (await db.Users.FindAsync(e.ReviewedBy))?.FullName,
            e.ReviewedAt,
            hasPreview = e.PreviewStorageKey != null,
            fileDownloadUrl = $"/api/v1/evidence/{e.Id}/file",
            previewUrl = $"/api/v1/evidence/{e.Id}/preview",
            e.GpsAccuracyMeters,
            e.ServerReceiptTimestamp,
            e.GeofenceStatus,
            e.DistanceFromZoneCenterMeters,
            e.PerceptualHash,
            e.DuplicateStatus,
            e.DuplicateOfEvidenceId,
            e.DeviceOrientationJson,
            e.DeviceIntegrityStatus
        };
    }
    async Task Log(E e, string type, string text, string? reason = null) => await audit.Record(await Current(), new() { EventType = type, EventCategory = AuditService.DeduceCategory(type), EntityType = "WorkEvidence", EntityId = e.Id, Summary = text, Reason = reason });
    [HttpPost("work-assignments/{assignmentId}/evidence"), Authorize(Policy = "SUBMIT_EVIDENCE"), RequestSizeLimit(52428800)]
    public async Task<IActionResult> Upload(string assignmentId, [FromForm] List<IFormFile> files, [FromForm] string category, [FromForm] string? description, [FromForm] string? captureTimestamp, [FromForm] decimal? latitude, [FromForm] decimal? longitude)
    {
        if (files.Count == 0)
            throw new ApiFailure("At least one photographic evidence file must be provided.");
        if (files.Count > 10)
            throw new ApiFailure("Cannot upload more than 10 evidence photographs per request.");
        if (!Categories.ContainsKey(category))
            throw new ApiFailure("Invalid evidence category");
        var a = await Assignment(assignmentId);
        var z = (await db.WorkZones.FindAsync(a.WorkZoneId))!;
        if (a.Status == "CANCELLED")
            throw new ApiFailure("Cannot upload evidence to a cancelled work assignment.");
        var actor = await Current();
        await using var tx = await db.Database.BeginTransactionAsync();
        List<object> items = [];
        foreach (var file in files)
        {
            if (file.Length == 0)
                throw new ApiFailure("Evidence file must not be empty.");
            if (file.Length > 10485760)
                throw new ApiFailure($"File size ({file.Length} bytes) exceeds the maximum allowed limit of 10 MB.");
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (new[] { ".exe", ".bat", ".cmd", ".sh", ".bin", ".elf", ".js", ".html", ".htm", ".svg", ".php", ".py", ".jar", ".war", ".vbs", ".ps1" }.Contains(ext))
                throw new ApiFailure("Unsupported or restricted file type: " + ext);
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var bytes = stream.ToArray();
            var now = DateTimeOffset.UtcNow;
            var e = new E { Id = NewId(), ProjectId = a.ProjectId, WorkZoneId = a.WorkZoneId, AssignmentId = a.Id, VendorId = a.VendorId, UploadedBy = actor.Id, EvidenceCategory = category, OriginalFileName = Path.GetFileName(file.FileName), StorageProvider = "SQL_SERVER", FileSize = bytes.Length, ChecksumSha256 = EvidenceImages.Checksum(bytes), UploadedAt = now, Description = description, ProcessingStatus = "READY", ReviewStatus = "NOT_REVIEWED", CreatedAt = now, UpdatedAt = now, ServerReceiptTimestamp = now, DeviceIntegrityStatus = "WEB_UNATTESTED", DuplicateStatus = "UNIQUE" };
            var preview = EvidenceImages.Decode(e, bytes);
            if (e.CaptureTimestamp == null && !string.IsNullOrWhiteSpace(captureTimestamp))
                e.CaptureTimestamp = DateTimeOffset.TryParse(captureTimestamp, out var captured) ? captured.ToUniversalTime() : now;
            if (e.Latitude == null && latitude != null && longitude != null)
            {
                e.Latitude = latitude;
                e.Longitude = longitude;
            }
            EvidenceImages.Coordinates(e, z);
            if(e.Latitude!=null && e.Longitude!=null && await db.Extents.AnyAsync(m=>m.ZoneId==z.Id && m.Status=="APPROVED")){
                var point=new Point((double)e.Longitude,(double)e.Latitude){SRID=4326};
                e.GeofenceStatus=e.GpsAccuracyMeters>50?"ACCURACY_TOO_LOW":
                    await db.Extents.AnyAsync(m=>m.ZoneId==z.Id&&m.Status=="APPROVED"&&m.Shape.Intersects(point))?"VERIFIED":"OUT_OF_BOUNDS";
            }
            await EvidenceImages.Detect(db, e);
            var seq = (await db.Database.SqlQueryRaw<long>("SELECT NEXT VALUE FOR work_evidence_seq AS [Value]").ToListAsync()).Single();
            e.EvidenceCode = $"EVD-{seq:D4}";
            if (ext is not (".jpg" or ".jpeg" or ".webp" or ".png"))
                ext = e.MimeType switch
                {
                    "image/png" => ".png",
                    "image/webp" => ".webp",
                    _ => ".jpg"
                };
            var folder = $"{DateTime.Now:yyyy/MM}/" + Regex.Replace(a.Id, "[^a-zA-Z0-9_-]", "") + "/";
            e.StorageKey = folder + NewId() + ext;
            e.FileContent = bytes;
            if (preview != null)
            {
                e.PreviewStorageKey = folder + "previews/" + NewId() + "_preview.jpg";
                e.PreviewContent = preview;
            }
            db.WorkEvidence.Add(e);
            var reviewer=await ScopePolicy.Live(db,now).Where(g=>g.Action=="REVIEW" && g.UserId!=actor.Id &&
                g.ProjectId==a.ProjectId && db.Parties.Any(p=>p.Id==g.PartyId && p.VendorId==null) &&
                db.Users.Any(u=>u.Id==g.UserId && u.Role=="FIELD_ENGINEER"))
                .OrderBy(g=>g.ValidFrom).ThenBy(g=>g.Id).FirstOrDefaultAsync();
            if(reviewer!=null)
                db.Tasks.Add(new(){EvidenceId=e.Id,GrantId=reviewer.Id,GrantRevision=reviewer.Revision});
            await db.SaveChangesAsync();
            await Log(e, "EVIDENCE_UPLOADED", $"Evidence {e.EvidenceCode} uploaded for assignment {a.AssignmentCode} by {actor.FullName}");
            await Log(e, "GPS_VERIFICATION_" + e.GeofenceStatus, $"GPS Geofence status: {e.GeofenceStatus} (distance: {e.DistanceFromZoneCenterMeters?.ToString() ?? "null"} m, accuracy: null m)");
            if (e.DuplicateStatus != "UNIQUE")
                await Log(e, "EVIDENCE_DUPLICATE_FLAGGED", $"Evidence flagged as {e.DuplicateStatus} (matched: {e.DuplicateOfEvidenceId ?? "null"})");
            items.Add(await Dto(e));
        }
        await tx.CommitAsync();
        return StatusCode(201, Envelope.Ok(items, "Photographic evidence uploaded successfully"));
    }
    [HttpGet("work-assignments/{assignmentId}/evidence"), HttpGet("evidence"), Authorize(Policy = "VisionRead")]
    public async Task<Envelope> List(string? assignmentId, string? category, int page = 0, int size = 20)
    {
        if (assignmentId != null) await Assignment(assignmentId);
        var q = db.WorkEvidence.AsNoTracking().Where(e => !e.IsDeleted && (assignmentId == null || e.AssignmentId == assignmentId) && (category == null || e.EvidenceCategory == category));
        if (Role == "VENDOR") q = q.Where(e => db.Vendors.Any(v => v.Id == e.VendorId && v.UserId == Actor));
        if (Role == "PROJECT_MANAGER") q = q.Where(e => db.Projects.Any(p => p.Id == e.ProjectId && p.ProjectManagerId == Actor));
        var totalElements = await q.CountAsync();
        size = Math.Clamp(size, 1, 2000);
        page = Math.Max(0, page);
        List<object> evidence = [];
        foreach (var e in await q.OrderByDescending(e => e.UploadedAt).Skip(page * size).Take(size).ToListAsync())
            evidence.Add(await Dto(e));
        return Envelope.Ok(new
        {
            evidence,
            page,
            size,
            totalElements,
            totalPages = (totalElements + size - 1) / size
        });
    }
    [HttpGet("evidence/{evidenceId}"), Authorize(Policy = "VisionRead")]
    public async Task<Envelope> Detail(string evidenceId)
    {
        var e = await Find(evidenceId);
        await Log(e, "EVIDENCE_VIEWED", "Evidence details viewed: " + e.EvidenceCode);
        return Envelope.Ok(await Dto(e));
    }
    [HttpGet("evidence/{evidenceId}/file"), Authorize(Policy = "VisionRead")]
    public async Task<IActionResult> Download(string evidenceId)
    {
        var e = await Find(evidenceId);
        await Log(e, "EVIDENCE_VIEWED", "Evidence details viewed: " + e.EvidenceCode);
        Response.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("inline") { FileNameStar = e.OriginalFileName }.ToString();
        return File(Content(e), e.MimeType);
    }
    [HttpGet("evidence/{evidenceId}/preview"), Authorize(Policy = "VisionRead")]
    public async Task<IActionResult> Preview(string evidenceId)
    {
        var e = await Find(evidenceId);
        Response.Headers.ContentDisposition = $"inline; filename=\"preview_{e.Id}.jpg\"";
        return e.PreviewContent is { } jpeg ? File(jpeg, "image/jpeg") : File(Content(e), e.MimeType);
    }
    [HttpGet("evidence/{evidenceId}/integrity"), Authorize(Policy = "REVIEW_EVIDENCE")]
    public async Task<Envelope> Integrity(string evidenceId)
    {
        var e = await Find(evidenceId);
        var calculatedChecksum = EvidenceImages.Checksum(Content(e));
        var valid = calculatedChecksum == e.ChecksumSha256;
        await Log(e, valid ? "EVIDENCE_INTEGRITY_VERIFIED" : "EVIDENCE_INTEGRITY_FAILED", valid ? "Cryptographic SHA-256 integrity match verified" : "Integrity mismatch detected!", $"Stored: {e.ChecksumSha256}, Calculated: {calculatedChecksum}");
        return Envelope.Ok(new
        {
            evidenceId,
            e.EvidenceCode,
            storedChecksum = e.ChecksumSha256,
            calculatedChecksum,
            integrityValid = valid,
            verifiedAt = DateTime.UtcNow,
            statusMessage = valid ? "SHA-256 Checksum verified authentic and uncorrupted." : "Integrity violation: file checksum does not match persisted fingerprint."
        });
    }
    [HttpPost("evidence/{evidenceId}/review"), Authorize(Policy = "REVIEW_EVIDENCE")]
    public async Task<Envelope> Review(string evidenceId, EvidenceDecision r)
    {
        if (Role == "VENDOR")
            throw Denied();
        var e = await Find(evidenceId, false);
        var grant=DecisionGuard.Grant(HttpContext);
        if(e.UploadedBy==Actor) throw Denied();
        var task=await db.Tasks.SingleOrDefaultAsync(t=>t.EvidenceId==e.Id);
        if(task==null) throw new ApiFailure("An assigned independent reviewer is required",403);
        if(task.GrantId!=grant.Id || task.GrantRevision!=grant.Revision) throw new ApiFailure(ScopePolicy.Lost,403);
        if(task.SignedAt!=null || task.Status!="PENDING" || task.Revision!=DecisionGuard.Revision(HttpContext))
            throw new ApiFailure("Stale decision",409);
        if(r.ReviewStatus is not ("APPROVED" or "REJECTED")) throw new ApiFailure("Final decision required",422);
        task.SignedBy=Actor;
        task.SignedAt=DateTimeOffset.UtcNow;
        task.Status=r.ReviewStatus;
        task.Revision++;
        e.ReviewStatus = r.ReviewStatus;
        e.ReviewNotes = r.ReviewNotes;
        e.ReviewedBy = Actor;
        e.ReviewedAt = DateTimeOffset.UtcNow;
        e.UpdatedAt = e.ReviewedAt;
        await db.SaveChangesAsync();
        await Log(e, "EVIDENCE_REVIEWED", $"Evidence {e.EvidenceCode} review status updated to {e.ReviewStatus} by {(await Current()).FullName}", e.ReviewNotes);
        return Envelope.Ok(await Dto(e), "Evidence review status updated successfully");
    }
    [HttpDelete("evidence/{evidenceId}"), Authorize(Policy = "SUBMIT_EVIDENCE")]
    public async Task<Envelope> Withdraw(string evidenceId, string reason = "Withdrawn by uploader")
    {
        var e = await Find(evidenceId, false);
        if (Role != "PLATFORM_ADMIN" && e.UploadedBy != Actor)
            throw Denied();
        if (Role != "PLATFORM_ADMIN" && e.ReviewStatus == "APPROVED")
            throw new ApiFailure("Approved photographic evidence cannot be deleted without administrative override.");
        if(await db.Holds.AnyAsync(h=>h.ProjectId==e.ProjectId && (h.EvidenceId==null || h.EvidenceId==e.Id)
            && h.EffectiveAt<=DateTimeOffset.UtcNow && h.ReleasedAt==null))
            throw new ApiFailure("Preservation hold active. Contact the records officer.",409);
        e.IsDeleted = true;
        e.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
        await Log(e, "EVIDENCE_DELETED", $"Evidence {e.EvidenceCode} withdrawn/deleted by {(await Current()).FullName}", reason);
        return Envelope.Ok(null, "Evidence withdrawn successfully");
    }
}