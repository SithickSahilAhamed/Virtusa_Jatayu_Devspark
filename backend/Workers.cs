using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Security.Cryptography;
using System.ComponentModel.DataAnnotations;
[Route("api/v1/workertrust"), Route("api/workertrust")]
public class WorkerTrustController(InfraDb context, AuditService recorder) : Operations(context, recorder)
{
    static DateTimeOffset Now => DateTimeOffset.UtcNow;
    static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);
    Task<UsersRow?> UserBy(string? id) => db.Users.FindAsync(id).AsTask();
    async Task<WorkersRow> Worker(string id, string msg = "Worker not found with ID: ") => await db.Workers.FindAsync(id) ?? throw new ApiFailure(msg + id, 404);
    Task<VendorsRow?> Employer(string worker) => (from a in db.WorkerVendorAssociations join v in db.Vendors on a.VendorId equals v.Id where a.WorkerId == worker && a.AssociationStatus == "ACTIVE" select v).FirstOrDefaultAsync();
    async Task<VendorsRow> OwnVendor(string message = "No authorized vendor entity found") => await db.Vendors.FirstOrDefaultAsync(v => v.UserId == Actor) ?? throw new ApiFailure(message, 403);
    async Task CheckVendor(string worker)
    {
        if (Role != "VENDOR")
            return;
        var vendor = await OwnVendor();
        if (!await db.WorkerVendorAssociations.AnyAsync(a => a.WorkerId == worker && a.VendorId == vendor.Id && a.AssociationStatus == "ACTIVE"))
            throw new ApiFailure("Access denied: Worker does not belong to your vendor organization", 403);
    }
    IQueryable<WorkerProjectAssignmentsRow> Active(string worker) => db.WorkerProjectAssignments.Where(a => a.WorkerId == worker && a.AssignmentStatus == "ACTIVE" && a.StartDate <= Today && a.EndDate >= Today);
    IQueryable<WorkerSiteAccessRow> OnSite() => db.WorkerSiteAccess.Where(s => s.ExitTime == null && s.AccessStatus == "ALLOW_ENTRY");
    Task<bool> Suspended(string worker) => db.WorkerAccessSuspensions.AnyAsync(s => s.WorkerId == worker && s.SuspensionStatus == "ACTIVE");
    Task<WorkerQrCredentialsRow?> Badge(string worker) => db.WorkerQrCredentials.Where(q => q.WorkerId == worker && q.CredentialStatus == "ACTIVE").OrderByDescending(q => q.IssuedAt).FirstOrDefaultAsync();
    async Task Revoke(string id)
    {
        if (await Badge(id) is { } q)
        {
            q.CredentialStatus = "REVOKED";
            q.RevokedAt = Now;
        }
    }
    async Task<WorkerQrCredentialsRow> Issue(WorkersRow w)
    {
        await Revoke(w.Id);
        var token = "WRK-SEC-" + Guid.NewGuid().ToString("N") + "-" + Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(16));
        var row = new WorkerQrCredentialsRow { Id = NewId(), WorkerId = w.Id, TokenHash = IdentityService.Hash(token), CredentialPayload = $"INFRAPULSE:WRK:{token}:{w.WorkerCode}", IssuedAt = Now, ExpiresAt = Now.AddDays(180), CredentialStatus = "ACTIVE", IssuedBy = Actor };
        db.Add(row);
        return row;
    }
    async Task<object> BadgeDto(WorkersRow w, WorkerQrCredentialsRow q)
    {
        var vendor = await Employer(w.Id);
        var a = await Active(w.Id).FirstOrDefaultAsync();
        return new
        {
            credentialId = q.Id,
            workerId = w.Id,
            w.WorkerCode,
            w.FullName,
            w.JobRole,
            w.PhotoReference,
            vendorName = vendor?.CompanyName ?? "Unassigned",
            vendorCode = vendor?.VendorCode,
            activeProjectName = (await db.Projects.FindAsync(a?.ProjectId))?.ProjectName,
            activeWorkZoneName = (await db.WorkZones.FindAsync(a?.WorkZoneId))?.ZoneName,
            q.TokenHash,
            opaqueToken = q.CredentialPayload,
            q.CredentialStatus,
            q.IssuedAt,
            q.ExpiresAt,
            isValid = q.CredentialStatus == "ACTIVE" && q.ExpiresAt > Now
        };
    }
    async Task<object> Document(WorkerDocumentsRow d) => new { d.Id, d.DocumentType, d.SecureStorageReference, d.OriginalFilename, d.ContentType, d.FileSize, d.DocumentStatus, d.ReviewNotes, d.UploadedAt, uploadedByName = (await UserBy(d.UploadedBy))?.FullName ?? "System" };
    async Task<object> Verification(WorkerIdentityVerificationsRow v) => new { v.Id, v.VerificationMethod, v.VerificationReference, v.VerificationStatus, verifiedByName = (await UserBy(v.VerifiedBy))?.FullName, v.VerifiedAt, v.ReviewNotes, v.CreatedAt };
    async Task<object> Certificate(WorkerCertificationsRow c) => new { c.Id, c.CertificationType, c.IssuingAuthority, c.CertificateNumber, c.IssueDate, c.ExpiryDate, c.VerificationStatus, c.DocumentReference, isExpired = c.ExpiryDate < Today, c.VerifiedAt, verifiedByName = (await UserBy(c.VerifiedBy))?.FullName };
    async Task<object> Assignment(WorkerProjectAssignmentsRow a)
    {
        var p = (await db.Projects.FindAsync(a.ProjectId))!;
        var z = (await db.WorkZones.FindAsync(a.WorkZoneId))!;
        return new
        {
            a.Id,
            a.ProjectId,
            p.ProjectCode,
            p.ProjectName,
            a.WorkZoneId,
            workZoneCode = z.ZoneCode,
            workZoneName = z.ZoneName,
            a.VendorId,
            vendorName = (await db.Vendors.FindAsync(a.VendorId))?.CompanyName,
            a.StartDate,
            a.EndDate,
            a.AssignmentStatus,
            a.RequiredRole,
            assignedByName = (await UserBy(a.AssignedBy))?.FullName,
            a.CreatedAt
        };
    }
    async Task<object> Access(WorkerSiteAccessRow a)
    {
        var w = await Worker(a.WorkerId);
        var p = await db.Projects.FindAsync(a.ProjectId);
        return new
        {
            a.Id,
            a.WorkerId,
            w.WorkerCode,
            workerName = w.FullName,
            workerRole = w.JobRole,
            vendorName = (await Employer(w.Id))?.CompanyName ?? "Unassigned",
            a.ProjectId,
            projectCode = p?.ProjectCode,
            projectName = p?.ProjectName,
            a.WorkZoneId,
            workZoneName = (await db.WorkZones.FindAsync(a.WorkZoneId))?.ZoneName,
            a.EntryTime,
            a.ExitTime,
            a.AccessStatus,
            a.BlockingReason,
            recordingOfficerName = (await UserBy(a.RecordingOfficerId))?.FullName ?? "Gate Terminal",
            isCurrentlyOnSite = a.ExitTime == null && a.AccessStatus == "ALLOW_ENTRY"
        };
    }
    async Task<object> Incident(WorkerIncidentsRow i)
    {
        var w = await db.Workers.FindAsync(i.WorkerId);
        var p = await db.Projects.FindAsync(i.ProjectId);
        return new
        {
            i.Id,
            i.IncidentReference,
            i.ProjectId,
            projectCode = p?.ProjectCode,
            projectName = p?.ProjectName,
            i.WorkZoneId,
            workZoneName = (await db.WorkZones.FindAsync(i.WorkZoneId))?.ZoneName,
            i.WorkerId,
            workerCode = w?.WorkerCode,
            workerName = w?.FullName,
            i.IncidentType,
            i.Severity,
            i.Description,
            i.ImmediateActionTaken,
            i.IncidentStatus,
            reportedByName = (await UserBy(i.ReportedBy))?.FullName,
            assignedInvestigatorName = (await UserBy(i.AssignedInvestigatorId))?.FullName,
            i.Resolution,
            i.ReportedAt,
            i.ResolvedAt
        };
    }
    async Task<object> Suspension(WorkerAccessSuspensionsRow s) => new { s.Id, s.Reason, imposedByName = (await UserBy(s.ImposedBy))?.FullName, s.StartTime, s.ReviewDate, s.EndTime, s.SuspensionStatus, s.ResolutionNotes, isActive = s.SuspensionStatus == "ACTIVE" };
    static async Task<List<object>> Rows<T>(IEnumerable<T> items, Func<T, Task<object>> map)
    {
        List<object> result = [];
        foreach (var x in items)
            result.Add(await map(x));
        return result;
    }
    Task<object> Summary(WorkersRow w) => Describe(w, false);
    async Task<object> Describe(WorkersRow w, bool detail = true)
    {
        var v = await Employer(w.Id);
        var a = await Active(w.Id).FirstOrDefaultAsync();
        var activeProjectName = (await db.Projects.FindAsync(a?.ProjectId))?.ProjectName;
        var activeWorkZoneName = (await db.WorkZones.FindAsync(a?.WorkZoneId))?.ZoneName;
        var certs = await db.WorkerCertifications.Where(c => c.WorkerId == w.Id).ToListAsync();
        var isCurrentlyOnSite = await OnSite().AnyAsync(s => s.WorkerId == w.Id);
        var isSuspended = await Suspended(w.Id);
        if (!detail)
            return new
            {
                w.Id,
                w.WorkerCode,
                w.FullName,
                w.MobileNumber,
                w.Email,
                w.DateOfBirth,
                w.JobRole,
                w.CurrentStatus,
                vendorId = v?.Id,
                vendorName = v?.CompanyName ?? "Unassigned",
                vendorCode = v?.VendorCode,
                activeProjectId = a?.ProjectId,
                activeProjectName,
                activeWorkZoneId = a?.WorkZoneId,
                activeWorkZoneName,
                activeCertificationsCount = certs.Count(c => !(c.ExpiryDate < Today) && c.VerificationStatus == "VERIFIED"),
                expiredCertificationsCount = certs.Count(c => c.ExpiryDate < Today),
                isCurrentlyOnSite,
                isSuspended,
                w.CreatedAt
            };
        var finance = Role == "FINANCE_OFFICER";
        var qr = finance ? null : await Badge(w.Id);
        return new
        {
            w.Id,
            w.WorkerCode,
            w.FullName,
            w.PhotoReference,
            w.MobileNumber,
            w.Email,
            w.DateOfBirth,
            w.JobRole,
            w.SkillsExperience,
            w.EmergencyContactName,
            w.EmergencyContactPhone,
            w.CurrentStatus,
            vendorId = v?.Id,
            vendorName = v?.CompanyName ?? "Unassigned",
            vendorCode = v?.VendorCode,
            activeProjectId = a?.ProjectId,
            activeProjectName,
            activeWorkZoneId = a?.WorkZoneId,
            activeWorkZoneName,
            isCurrentlyOnSite,
            isSuspended,
            documents = finance ? [] : await Rows(await db.WorkerDocuments.Where(d => d.WorkerId == w.Id).ToListAsync(), Document),
            verifications = finance ? [] : await Rows(await db.WorkerIdentityVerifications.Where(d => d.WorkerId == w.Id).ToListAsync(), Verification),
            certifications = await Rows(certs, Certificate),
            assignments = await Rows(await db.WorkerProjectAssignments.Where(d => d.WorkerId == w.Id).ToListAsync(), Assignment),
            recentSiteAccess = await Rows(await db.WorkerSiteAccess.Where(d => d.WorkerId == w.Id).OrderByDescending(d => d.EntryTime).Take(15).ToListAsync(), Access),
            incidents = finance ? [] : await Rows(await db.WorkerIncidents.Where(d => d.WorkerId == w.Id).ToListAsync(), Incident),
            suspensions = finance ? [] : await Rows(await db.WorkerAccessSuspensions.Where(d => d.WorkerId == w.Id).OrderByDescending(d => d.StartTime).ToListAsync(), Suspension),
            qrBadge = qr == null ? null : await BadgeDto(w, qr),
            w.CreatedAt,
            w.UpdatedAt
        };
    }
    [HttpPost("workers"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR")]
    public async Task<IActionResult> Register(RegisterWorkerRequest x)
    {
        if (x.ConsentGranted != true)
            throw new ApiFailure("Explicit worker privacy consent must be acknowledged before registration");
        var v = Role == "VENDOR" ? await OwnVendor("No authorized vendor entity found for vendor user: " + (await Current()).Email) : string.IsNullOrWhiteSpace(x.VendorId) ? await db.Vendors.FirstOrDefaultAsync() ?? throw new ApiFailure("No vendors configured in system to associate worker") : await db.Vendors.FindAsync(x.VendorId) ?? throw new ApiFailure("Vendor not found with ID: " + x.VendorId, 404);
        long seq = (await db.Database.SqlQueryRaw<long>("SELECT NEXT VALUE FOR worker_code_seq AS [Value]").ToListAsync()).Single();
        var w = new WorkersRow { Id = NewId(), WorkerCode = $"INF-WRK-{Today.Year}-{seq:D6}", FullName = x.FullName.Trim(), MobileNumber = x.MobileNumber.Trim(), Email = x.Email?.Trim(), DateOfBirth = x.DateOfBirth, JobRole = string.IsNullOrWhiteSpace(x.JobRole) ? "GENERAL_WORKER" : x.JobRole, SkillsExperience = x.SkillsExperience, EmergencyContactName = x.EmergencyContactName, EmergencyContactPhone = x.EmergencyContactPhone, CurrentStatus = "PENDING_REVIEW", CreatedBy = Actor, CreatedAt = Now, UpdatedAt = Now };
        db.Add(w);
        db.Add(new WorkerVendorAssociationsRow { Id = NewId(), WorkerId = w.Id, VendorId = v.Id, AssociationStatus = "ACTIVE", StartDate = Today, CreatedAt = Now });
        db.Add(new WorkerConsentsRow { Id = NewId(), WorkerId = w.Id, ConsentType = "WORKER_IDENTITY_AND_SITE_SAFETY", Purpose = "Consent for internal infrastructure worker identity verification, skills assessment, and worksite safety compliance under applicable DPDP regulations.", ConsentVersion = "1.0", RecordedBy = Actor, GrantedAt = Now });
        var reference = x.VerificationReference;
        db.Add(new WorkerIdentityVerificationsRow { Id = NewId(), WorkerId = w.Id, VerificationMethod = x.VerificationMethod ?? "MANUAL_REVIEW", VerificationReference = string.IsNullOrWhiteSpace(reference) ? "REF-PENDING-" + seq : reference.Length <= 4 ? "XXXX-****" : "XXXX-XXXX-" + reference[^4..], VerificationStatus = "PENDING", CreatedAt = Now });
        await Save("WORKER_REGISTERED", "WORKER", w.Id, $"Worker registered: {w.WorkerCode} ({w.FullName}) under vendor {v.CompanyName}", "REGISTRATION");
        return StatusCode(201, Envelope.Ok(await Summary(w), "Worker registered successfully with unique ID"));
    }
    [HttpGet("workers"), Authorize("WORKER_VIEW")]
    public async Task<Envelope> Workers(string? status, string? search, string? vendorId, int page = 0, int size = 15)
    {
        if (Role == "VENDOR")
            vendorId = (await OwnVendor()).Id;
        var q = db.Workers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(vendorId))
            q = q.Where(w => db.WorkerVendorAssociations.Any(a => a.WorkerId == w.Id && a.VendorId == vendorId && a.AssociationStatus == "ACTIVE"));
        if (status != null)
            q = q.Where(w => w.CurrentStatus == status);
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            q = q.Where(w => w.FullName.Contains(search) || w.WorkerCode.Contains(search) || w.MobileNumber.Contains(search));
        }
        return await Pages.Map(q, page, size, Summary, "Workers retrieved successfully");
    }
    [HttpGet("workers/{id}"), Authorize("WORKER_VIEW")]
    public async Task<Envelope> Detail(string id)
    {
        var w = await Worker(id);
        await CheckVendor(id);
        return Envelope.Ok(await Describe(w), "Worker details retrieved successfully");
    }
    [HttpPost("workers/{id}/documents"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR")]
    public async Task<IActionResult> Upload(string id)
    {
        var form = Request.HasFormContentType ? await Request.ReadFormAsync() : null;
        string? Param(string k) => Request.Query[k].FirstOrDefault() ?? form?[k].FirstOrDefault();
        var kind = Param("documentType");
        if (kind is not ("PHOTO_ID" or "GOVT_ID_OFFLINE_VERIFY" or "SKILL_CERTIFICATE" or "SAFETY_TRAINING_RECORD" or "MEDICAL_FITNESS") || Param("originalFilename") == null || Param("contentType") == null || !long.TryParse(Param("fileSize"), out var length))
            throw new ApiFailure("Validation failed");
        var w = await Worker(id);
        await CheckVendor(id);
        var d = new WorkerDocumentsRow { Id = NewId(), WorkerId = id, DocumentType = kind, SecureStorageReference = Param("secureStorageReference") ?? $"vault://workers/{w.WorkerCode}/{NewId()}", OriginalFilename = Param("originalFilename")!, ContentType = Param("contentType")!, FileSize = length, DocumentStatus = "PENDING", UploadedBy = Actor, UploadedAt = Now };
        db.Add(d);
        await Save("WORKER_DOCUMENT_UPLOADED", "WORKER_DOCUMENT", d.Id, $"Document {kind} uploaded for worker {w.WorkerCode}", "DOCUMENT_UPLOAD");
        return StatusCode(201, Envelope.Ok(await Document(d), "Document uploaded successfully to secure vault"));
    }
    [HttpPatch("documents/{documentId}/review"), Authorize("WORKER_VERIFY")]
    public async Task<Envelope> ReviewDocument(string documentId, ReviewDocumentRequest x)
    {
        var d = await db.WorkerDocuments.FindAsync(documentId) ?? throw new ApiFailure("Document not found with ID: " + documentId, 404);
        d.DocumentStatus = x.DocumentStatus;
        d.ReviewNotes = x.ReviewNotes;
        await Save("WORKER_DOCUMENT_REVIEWED", "WORKER_DOCUMENT", d.Id, $"Document {d.DocumentType} reviewed with status {x.DocumentStatus}", "DOCUMENT_REVIEW");
        return Envelope.Ok(await Document(d), "Document review updated successfully");
    }
    [HttpPatch("verifications/{verificationId}/review"), Authorize("WORKER_VERIFY")]
    public async Task<Envelope> Verify(string verificationId, UpdateVerificationRequest x)
    {
        var v = await db.WorkerIdentityVerifications.FindAsync(verificationId) ?? throw new ApiFailure("Verification record not found: " + verificationId, 404);
        v.VerificationStatus = x.VerificationStatus;
        v.ReviewNotes = x.ReviewNotes;
        v.VerifiedBy = Actor;
        v.VerifiedAt = Now;
        await Save("WORKER_IDENTITY_VERIFIED", "WORKER_VERIFICATION", v.Id, $"Identity verification updated to {x.VerificationStatus} for worker {(await Worker(v.WorkerId)).WorkerCode}", "IDENTITY_VERIFICATION");
        return Envelope.Ok(await Verification(v), "Verification status updated successfully");
    }
    [HttpPost("workers/{id}/certifications"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER,VENDOR")]
    public async Task<IActionResult> AddCertification(string id, AddCertificationRequest x)
    {
        var w = await Worker(id, "Worker not found: ");
        await CheckVendor(id);
        var c = new WorkerCertificationsRow { Id = NewId(), WorkerId = id, CertificationType = x.CertificationType, IssuingAuthority = x.IssuingAuthority.Trim(), CertificateNumber = x.CertificateNumber, IssueDate = x.IssueDate!.Value, ExpiryDate = x.ExpiryDate, VerificationStatus = "PENDING", DocumentReference = x.DocumentReference, CreatedAt = Now };
        db.Add(c);
        await Save("WORKER_CERTIFICATION_ADDED", "WORKER_CERTIFICATION", c.Id, $"Certification {c.CertificationType} added for worker {w.WorkerCode}", "CERTIFICATION_SUBMISSION");
        return StatusCode(201, Envelope.Ok(await Certificate(c), "Certification added successfully"));
    }
    [HttpPatch("certifications/{certId}/verify"), Authorize("WORKER_VERIFY")]
    public async Task<Envelope> VerifyCert(string certId, [RegularExpression("^(PENDING|VERIFIED|REJECTED|EXPIRED)$")] string status)
    {
        var c = await db.WorkerCertifications.FindAsync(certId) ?? throw new ApiFailure("Certification not found: " + certId, 404);
        c.VerificationStatus = status;
        c.VerifiedBy = Actor;
        c.VerifiedAt = Now;
        await Save("WORKER_CERTIFICATION_VERIFIED", "WORKER_CERTIFICATION", c.Id, $"Certification {c.CertificationType} status set to {status}", "CERTIFICATION_VERIFICATION");
        return Envelope.Ok(await Certificate(c), "Certification verification updated");
    }

    [HttpPost("workers/{id}/approval"), Authorize("WORKER_APPROVE")]
    public async Task<Envelope> Approve(string id, WorkerApprovalRequest x)
    {
        var w = await Worker(id, "Worker not found: ");
        if (await Suspended(id))
            throw new ApiFailure("Cannot approve worker with an active suspension");
        db.Add(new WorkerApprovalsRow { Id = NewId(), WorkerId = id, ReviewerId = Actor, Decision = x.Decision, Reason = x.Reason, DecidedAt = Now });
        w.CurrentStatus = x.Decision == "CORRECTION_REQUESTED" ? "REQUIRES_CORRECTION" : x.Decision;
        w.UpdatedAt = Now;
        if (x.Decision == "APPROVED")
            await Issue(w);
        await Save("WORKER_APPROVAL_DECISION", "WORKER", id, $"Worker {w.WorkerCode} decision: {x.Decision}. Reason: {x.Reason}", "APPROVAL_DECISION");
        return Envelope.Ok(await Describe(w), "Worker approval decision recorded successfully");
    }
    [HttpPost("workers/{id}/suspend"), Authorize("WORKER_SAFETY")]
    public async Task<Envelope> Suspend(string id, SuspendWorkerRequest x)
    {
        var w = await Worker(id, "Worker not found: ");
        await CheckVendor(id);
        w.CurrentStatus = "SUSPENDED";
        w.UpdatedAt = Now;
        db.Add(new WorkerAccessSuspensionsRow { Id = NewId(), WorkerId = id, Reason = x.Reason.Trim(), ImposedBy = Actor, StartTime = Now, ReviewDate = x.ReviewDate, SuspensionStatus = "ACTIVE" });
        await Revoke(id);
        if (await OnSite().FirstOrDefaultAsync(s => s.WorkerId == id) is { } open)
        {
            open.ExitTime = Now;
            open.BlockingReason = "AUTOMATIC_EXIT_UPON_SUSPENSION";
        }
        await Save("WORKER_SUSPENDED", "WORKER", id, $"Worker {w.WorkerCode} suspended. Reason: {x.Reason}", "SAFETY_SUSPENSION");
        return Envelope.Ok(await Describe(w), "Worker access suspended successfully");
    }
    [HttpPost("workers/{id}/reactivate"), Authorize("WORKER_SAFETY")]
    public async Task<Envelope> Reactivate(string id, ReactivateWorkerRequest x)
    {
        var w = await Worker(id, "Worker not found: ");
        await CheckVendor(id);
        if (await db.WorkerAccessSuspensions.FirstOrDefaultAsync(s => s.WorkerId == id && s.SuspensionStatus == "ACTIVE") is { } s)
        {
            s.SuspensionStatus = "LIFTED";
            s.EndTime = Now;
            s.ResolutionNotes = x.ResolutionNotes.Trim();
        }
        w.CurrentStatus = await Active(id).AnyAsync() ? "ASSIGNED" : "APPROVED";
        w.UpdatedAt = Now;
        await Issue(w);
        await Save("WORKER_REACTIVATED", "WORKER", id, $"Worker {w.WorkerCode} reactivated. Justification: {x.ResolutionNotes}", "SAFETY_REACTIVATION");
        return Envelope.Ok(await Describe(w), "Worker reactivated and cleared for assignment");
    }
    [HttpGet("workers/{id}/qr-badge"), Authorize("WORKER_VIEW")]
    public async Task<Envelope> Qr(string id)
    {
        var w = await Worker(id, "Worker not found: ");
        await CheckVendor(id);
        if (w.CurrentStatus is not ("APPROVED" or "ASSIGNED" or "ACTIVE_ON_SITE"))
            throw new ApiFailure("Worker must be in APPROVED or ASSIGNED status to have an active QR badge. Current status: " + w.CurrentStatus);
        if (await Suspended(id))
            throw new ApiFailure("Cannot generate badge for SUSPENDED worker");
        var cred = await Badge(id) ?? await Issue(w);
        await db.SaveChangesAsync();
        return Envelope.Ok(await BadgeDto(w, cred), "Worker QR badge retrieved successfully");
    }
    [HttpPost("workers/{id}/assignments"), Authorize("WORKER_ASSIGN")]
    public async Task<IActionResult> Assign(string id, AssignWorkerRequest x)
    {
        var w = await Worker(id);
        if (w.CurrentStatus is not ("APPROVED" or "ASSIGNED"))
            throw new ApiFailure("Worker cannot be assigned unless APPROVED. Current status: " + w.CurrentStatus);
        if (await Suspended(id))
            throw new ApiFailure("Worker is currently SUSPENDED and cannot be assigned to project or site");
        var v = await Employer(id) ?? throw new ApiFailure("Worker has no active vendor association");
        var p = await db.Projects.FindAsync(x.ProjectId) ?? throw new ApiFailure("Project not found with ID: " + x.ProjectId, 404);
        var z = await db.WorkZones.FindAsync(x.WorkZoneId) ?? throw new ApiFailure("Work Zone not found with ID: " + x.WorkZoneId, 404);
        if (z.ProjectId != p.Id)
            throw new ApiFailure($"Work Zone {z.ZoneCode} does not belong to Project {p.ProjectCode}");
        if (x.EndDate < x.StartDate)
            throw new ApiFailure("Assignment end date cannot be earlier than start date");
        var cert = await db.WorkerCertifications.Where(c => c.WorkerId == id && c.VerificationStatus == "VERIFIED" && (c.ExpiryDate == null || c.ExpiryDate >= Today)).Select(c => c.CertificationType).ToListAsync();
        string job = x.RequiredRole ?? w.JobRole;
        string role = job.ToUpperInvariant();
        if ((role.Contains("ELECTRIC") || role.Contains("POWER")) && !cert.Contains("ELECTRICAL_SAFETY"))
            throw new ApiFailure("Safety rule violation: Worker requires a valid, verified ELECTRICAL_SAFETY certification for electrical roles");
        if ((role.Contains("EXCAVAT") || role.Contains("TRENCH") || role.Contains("OPERATOR")) && !cert.Any(c => c is "EXCAVATION_SAFETY" or "HEAVY_EQUIPMENT_OPERATION"))
            throw new ApiFailure("Safety rule violation: Worker requires a valid, verified EXCAVATION_SAFETY or HEAVY_EQUIPMENT_OPERATION certification for excavation/trenching operations");
        if ((role.Contains("HEIGHT") || role.Contains("SCAFFOLD") || role.Contains("ROOF")) && !cert.Contains("WORKING_AT_HEIGHT"))
            throw new ApiFailure("Safety rule violation: Worker requires a valid, verified WORKING_AT_HEIGHT certification for elevated worksites");
        var overlap = await db.WorkerProjectAssignments.FirstOrDefaultAsync(a => a.WorkerId == id && a.AssignmentStatus == "ACTIVE" && a.EndDate >= x.StartDate && a.StartDate <= x.EndDate);
        if (overlap != null)
            throw new ApiFailure($"Worker already has an active assignment on Project {(await db.Projects.FindAsync(overlap.ProjectId))!.ProjectCode} ({overlap.StartDate:yyyy-MM-dd} to {overlap.EndDate:yyyy-MM-dd}) overlapping with requested dates");
        var a = new WorkerProjectAssignmentsRow { Id = NewId(), WorkerId = id, ProjectId = p.Id, WorkZoneId = z.Id, VendorId = v.Id, StartDate = x.StartDate!.Value, EndDate = x.EndDate!.Value, AssignmentStatus = "ACTIVE", RequiredRole = job, AssignedBy = Actor, CreatedAt = Now };
        db.Add(a);
        w.CurrentStatus = "ASSIGNED";
        w.UpdatedAt = Now;
        await Save("WORKER_ASSIGNED_TO_ZONE", "WORKER_ASSIGNMENT", a.Id, $"Assigned worker {w.WorkerCode} to Project {p.ProjectCode} / Zone {z.ZoneCode} ({a.StartDate:yyyy-MM-dd} to {a.EndDate:yyyy-MM-dd})", "ZONE_ASSIGNMENT");
        return StatusCode(201, Envelope.Ok(await Assignment(a), "Worker assigned to project work zone successfully"));
    }
    [HttpDelete("assignments/{assignmentId}"), Authorize("WORKER_ASSIGN")]
    public async Task<Envelope> Cancel(string assignmentId)
    {
        var a = await db.WorkerProjectAssignments.FindAsync(assignmentId) ?? throw new ApiFailure("Assignment not found with ID: " + assignmentId, 404);
        var w = await Worker(a.WorkerId);
        a.AssignmentStatus = "CANCELLED";
        if (w.CurrentStatus == "ASSIGNED" && !await Active(w.Id).AnyAsync(x => x.Id != assignmentId))
        {
            w.CurrentStatus = "APPROVED";
            w.UpdatedAt = Now;
        }
        await Save("WORKER_ASSIGNMENT_CANCELLED", "WORKER_ASSIGNMENT", a.Id, $"Cancelled assignment {assignmentId} for worker {w.WorkerCode}", "ASSIGNMENT_CANCELLED");
        return Envelope.Ok(await Assignment(a), "Worker assignment cancelled successfully");
    }
    async Task<WorkersRow?> ResolveWorker(string raw)
    {
        var input = raw.Trim();
        var payload = input.StartsWith("INFRAPULSE:WRK:", StringComparison.Ordinal);
        var parts = input.Split(':');
        if (payload && parts.Length < 4)
            return null;
        var hash = IdentityService.Hash(payload ? parts[2] : input);
        var q = await db.WorkerQrCredentials.FirstOrDefaultAsync(q => q.TokenHash == hash);
        if (q != null && q.CredentialStatus == "ACTIVE" && q.ExpiresAt > Now)
        {
            var w = await Worker(q.WorkerId);
            return !payload || w.WorkerCode == parts[3] ? w : null;
        }
        return payload ? null : await db.Workers.FirstOrDefaultAsync(w => w.WorkerCode == input || w.Id == input);
    }
    async Task<object> Scan(WorkersRow? w, ProjectsRow? p, WorkZonesRow? z, WorkerSiteAccessRow? session, string? blockingReason, string humanReadableReason)
    {
        var allowed = blockingReason == null;
        return new
        {
            allowed,
            accessStatus = allowed ? "ALLOW_ENTRY" : "BLOCK_ENTRY",
            blockingReason,
            humanReadableReason,
            siteAccessId = session?.Id,
            workerId = w?.Id,
            workerCode = w?.WorkerCode ?? "N/A",
            fullName = w?.FullName ?? "Unverified Worker",
            jobRole = w?.JobRole ?? "N/A",
            vendorName = w == null ? "Unknown" : (await Employer(w.Id))?.CompanyName ?? "Unassigned",
            projectId = p?.Id,
            projectName = p?.ProjectName,
            workZoneId = z?.Id,
            workZoneName = z?.ZoneName,
            photoReference = w?.PhotoReference,
            timestamp = session?.ExitTime ?? session?.EntryTime ?? Now
        };
    }
    [HttpPost("site-access/check-in"), Authorize("WORKER_SITE_ACCESS")]
    public async Task<Envelope> CheckIn(SiteCheckInRequest x)
    {
        var p = await db.Projects.FindAsync(x.ProjectId) ?? throw new ApiFailure("Project not found with ID: " + x.ProjectId, 404);
        var z = string.IsNullOrWhiteSpace(x.WorkZoneId) ? null : await db.WorkZones.FindAsync(x.WorkZoneId) ?? throw new ApiFailure("Work Zone not found with ID: " + x.WorkZoneId, 404);
        var w = await ResolveWorker(x.TokenOrWorkerCode);
        async Task<Envelope> Block(string code, string text)
        {
            if (w != null)
            {
                db.Add(new WorkerSiteAccessRow { Id = NewId(), WorkerId = w.Id, ProjectId = p.Id, WorkZoneId = z?.Id, EntryTime = Now, AccessStatus = "BLOCK_ENTRY", RecordingOfficerId = Actor, BlockingReason = code, DeviceReference = x.DeviceReference, CreatedAt = Now });
                await db.SaveChangesAsync();
            }
            return Envelope.Ok(await Scan(w, p, z, null, code, text), "Site entry BLOCKED: " + code);
        }
        if (w == null)
            return await Block("INVALID_OR_REVOKED_QR", "Invalid or unrecognized Worker QR credential / Worker ID");
        if (await Suspended(w.Id))
            return await Block("WORKER_SUSPENDED", "Worker site access is currently SUSPENDED due to an active safety or compliance hold");
        if (w.CurrentStatus is not ("APPROVED" or "ASSIGNED" or "ACTIVE_ON_SITE"))
            return await Block("WORKER_NOT_APPROVED", "Worker has not been APPROVED by a Project Manager. Current status: " + w.CurrentStatus);
        var assignment = await Active(w.Id).FirstOrDefaultAsync(a => a.ProjectId == p.Id);
        if (assignment == null)
            return await Block("NO_ACTIVE_ASSIGNMENT", "Worker does not have an active authorized assignment on Project: " + p.ProjectName);
        var zone = (await db.WorkZones.FindAsync(assignment.WorkZoneId))!;
        if (z == null)
            z = zone;
        else if (z.Id != zone.Id)
            return await Block("WRONG_WORK_ZONE", $"Worker is assigned to Zone {zone.ZoneCode} ({zone.ZoneName}), but attempted entry at Zone {z.ZoneCode}");
        if (await db.WorkerCertifications.AnyAsync(c => c.WorkerId == w.Id && c.VerificationStatus == "VERIFIED" && c.ExpiryDate < Today))
            return await Block("CERTIFICATION_EXPIRED", "Worker possesses one or more EXPIRED mandatory safety certifications. Recertification required before site entry.");
        if (await OnSite().FirstOrDefaultAsync(s => s.WorkerId == w.Id) is { } open)
            return await Block("ALREADY_CHECKED_IN", $"Worker is already checked in on-site (Active session since {open.EntryTime.UtcDateTime:yyyy-MM-ddTHH:mm:ss.FFFFFFZ}). Check out previous session first.");
        var s = new WorkerSiteAccessRow { Id = NewId(), WorkerId = w.Id, ProjectId = p.Id, WorkZoneId = z.Id, EntryTime = Now, AccessStatus = "ALLOW_ENTRY", RecordingOfficerId = Actor, DeviceReference = x.DeviceReference, CreatedAt = Now };
        db.Add(s);
        w.CurrentStatus = "ACTIVE_ON_SITE";
        w.UpdatedAt = Now;
        await Save("WORKER_SITE_ENTRY_ALLOWED", "SITE_ACCESS", s.Id, $"Site entry ALLOWED for worker {w.WorkerCode} ({w.FullName}) at Project {p.ProjectCode} / Zone {z.ZoneCode}", "GATE_ENTRY");
        return Envelope.Ok(await Scan(w, p, z, s, null, "Access Granted: Worker identity, active project allocation, and safety certifications verified."), "Site entry ALLOWED");
    }
    [HttpPost("site-access/check-out"), Authorize("WORKER_SITE_ACCESS")]
    public async Task<Envelope> CheckOut(SiteCheckOutRequest x)
    {
        var input = x.Identifier.Trim();
        var s = await db.WorkerSiteAccess.FindAsync(input);
        if (s == null && await ResolveWorker(input) is { } found)
            s = await OnSite().FirstOrDefaultAsync(a => a.WorkerId == found.Id);
        if (s == null || s.ExitTime != null)
            throw new ApiFailure("No active on-site check-in session found for identifier: " + input);
        var w = await Worker(s.WorkerId);
        var p = await db.Projects.FindAsync(s.ProjectId);
        var z = await db.WorkZones.FindAsync(s.WorkZoneId);
        s.ExitTime = Now;
        w.CurrentStatus = await Active(w.Id).AnyAsync() ? "ASSIGNED" : "APPROVED";
        w.UpdatedAt = Now;
        await Save("WORKER_SITE_EXIT_RECORDED", "SITE_ACCESS", s.Id, $"Site exit recorded for worker {w.WorkerCode} ({w.FullName}) at Project {p?.ProjectCode ?? "N/A"}", "GATE_EXIT");
        return Envelope.Ok(await Scan(w, p, z, s, null, "Check-out successful. Site exit timestamp recorded."), "Site check-out recorded successfully");
    }

    static Dictionary<string, int> Counts(IEnumerable<string> items) => items.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
    [HttpGet("site-access/emergency-headcount"), Authorize("WORKER_HEADCOUNT")]
    public async Task<Envelope> Headcount(string? projectId, string? workZoneId)
    {
        // Spring passes an explicit empty query value through to the repository.
        // Only an omitted filter is a wildcard in the original JPQL query.
        if (Request.Query.TryGetValue("projectId", out var project)) projectId = project.ToString();
        if (Request.Query.TryGetValue("workZoneId", out var zone)) workZoneId = zone.ToString();
        var active = await OnSite().Where(s => (projectId == null || s.ProjectId == projectId) && (workZoneId == null || s.WorkZoneId == workZoneId)).ToListAsync();
        List<string> projects = [], zones = [], vendors = [];
        foreach (var s in active)
        {
            if (await db.Projects.FindAsync(s.ProjectId) is { } p)
                projects.Add(p.ProjectName);
            if (await db.WorkZones.FindAsync(s.WorkZoneId) is { } z)
                zones.Add(z.ZoneName);
            vendors.Add((await Employer(s.WorkerId))?.CompanyName ?? "Independent / Unassigned");
        }
        await Save("EMERGENCY_HEADCOUNT_VIEWED", "SITE_ACCESS", projectId ?? "SYSTEM", "Emergency headcount requested. Total active personnel: " + active.Count, "EMERGENCY_HEADCOUNT");
        return Envelope.Ok(new
        {
            totalCheckedIn = active.Count,
            workersByProject = Counts(projects),
            workersByWorkZone = Counts(zones),
            workersByVendor = Counts(vendors),
            activePersonnel = await Rows(active, Access),
            generatedAt = Now
        }, "Emergency workforce headcount generated");
    }
    [HttpGet("site-access/attendance"), Authorize("WORKER_VIEW")]
    public async Task<Envelope> Attendance(string? vendorId, int page = 0, int size = 20)
    {
        if (Role == "VENDOR")
            vendorId = (await OwnVendor()).Id;
        var source = db.WorkerSiteAccess.AsQueryable();
        if (!string.IsNullOrWhiteSpace(vendorId))
            source = source.Where(s => db.WorkerVendorAssociations.Any(v => v.WorkerId == s.WorkerId && v.VendorId == vendorId));
        return await Pages.Map(source, page, size, Access, "Attendance history retrieved successfully");
    }
    [HttpPost("incidents"), Authorize("WORKER_SAFETY")]
    public async Task<IActionResult> Report(ReportIncidentRequest x)
    {
        var p = await db.Projects.FindAsync(x.ProjectId);
        var z = await db.WorkZones.FindAsync(x.WorkZoneId);
        var w = await db.Workers.FindAsync(x.WorkerId);
        var seq = (await db.Database.SqlQueryRaw<long>("SELECT NEXT VALUE FOR worker_incident_seq AS [Value]").ToListAsync()).Single();
        var i = new WorkerIncidentsRow { Id = NewId(), IncidentReference = $"INC-{Today.Year}-{seq:D4}", ProjectId = p?.Id, WorkZoneId = z?.Id, WorkerId = w?.Id, IncidentType = x.IncidentType, Severity = x.Severity, Description = x.Description.Trim(), ImmediateActionTaken = x.ImmediateActionTaken, IncidentStatus = "REPORTED", ReportedBy = Actor, ReportedAt = Now };
        db.Add(i);
        if (p?.ProjectManagerId != null)
            db.Add(new WorkerNotificationsRow { Id = NewId(), RecipientUserId = p.ProjectManagerId, NotificationType = "SAFETY_INCIDENT_REPORTED", Message = $"Safety Incident [{i.IncidentReference}] ({x.IncidentType} / {x.Severity}) reported on Project {p.ProjectCode}: {x.Description}", ReferenceType = "INCIDENT", ReferenceId = i.Id, CreatedAt = Now });
        await Save("SAFETY_INCIDENT_REPORTED", "WORKER_INCIDENT", i.Id, $"Incident {i.IncidentReference} reported with severity {x.Severity} on Project {p?.ProjectCode ?? "N/A"}", "SAFETY_INCIDENT");
        return StatusCode(201, Envelope.Ok(await Incident(i), "Safety incident reported successfully"));
    }
    [HttpGet("incidents"), Authorize("WORKER_SAFETY")]
    public Task<Envelope> Incidents(string? status, string? severity, string? projectId, int page = 0, int size = 15) => Pages.Map(db.WorkerIncidents.Where(i => (status == null || i.IncidentStatus == status) && (severity == null || i.Severity == severity) && (projectId == null || i.ProjectId == projectId)), page, size, Incident, "Incidents retrieved successfully");
    [HttpPatch("incidents/{id}/resolve"), Authorize("WORKER_SAFETY")]
    public async Task<Envelope> Resolve(string id, ResolveIncidentRequest x)
    {
        var i = await db.WorkerIncidents.FindAsync(id) ?? throw new ApiFailure("Incident not found with ID: " + id, 404);
        i.IncidentStatus = x.IncidentStatus;
        i.Resolution = x.Resolution.Trim();
        i.AssignedInvestigatorId = Actor;
        if (i.IncidentStatus is "RESOLVED" or "CLOSED")
            i.ResolvedAt = Now;
        await Save("SAFETY_INCIDENT_RESOLVED", "WORKER_INCIDENT", i.Id, $"Incident {i.IncidentReference} updated to status {x.IncidentStatus} with resolution: {x.Resolution}", "INCIDENT_RESOLUTION");
        return Envelope.Ok(await Incident(i), "Incident resolved and closed");
    }
    [HttpGet("analytics"), Authorize("WORKER_VIEW")]
    public async Task<Envelope> Analytics(string? projectId, string? vendorId)
    {
        var states = await db.Workers.Select(w => w.CurrentStatus).ToListAsync();
        var workersByStatus = Counts(states);
        var certs = await db.WorkerCertifications.ToListAsync();
        var expiredCertificationsCount = certs.Count(c => c.ExpiryDate < Today);
        var verified = certs.Count(c => c.VerificationStatus == "VERIFIED");
        var certificationComplianceRate = certs.Count == 0 ? 100d : Math.Max(0, Math.Floor((verified - expiredCertificationsCount) * 1000d / certs.Count + 0.5) / 10d);
        var attendance = await db.WorkerSiteAccess.Where(a => a.AccessStatus == "ALLOW_ENTRY").Select(a => a.EntryTime).ToListAsync();
        var dailyAttendanceTrend = Enumerable.Range(-6, 7).Select(i => new { date = Today.AddDays(i), count = attendance.Count(d => DateOnly.FromDateTime(d.UtcDateTime) == Today.AddDays(i)) }).ToList();
        var workersByVendor = Counts(await (from a in db.WorkerVendorAssociations join v in db.Vendors on a.VendorId equals v.Id select v.CompanyName).ToListAsync());
        var workersByProject = Counts(await (from a in db.WorkerProjectAssignments join p in db.Projects on a.ProjectId equals p.Id where a.AssignmentStatus == "ACTIVE" select p.ProjectName).ToListAsync());
        var incidents = await db.WorkerIncidents.Select(i => i.IncidentStatus).ToListAsync();
        return Envelope.Ok(new
        {
            totalRegisteredWorkers = states.Count,
            approvedWorkers = workersByStatus.GetValueOrDefault("APPROVED"),
            pendingVerification = workersByStatus.GetValueOrDefault("PENDING_REVIEW"),
            underVerification = workersByStatus.GetValueOrDefault("UNDER_VERIFICATION"),
            rejectedWorkers = workersByStatus.GetValueOrDefault("REJECTED"),
            suspendedWorkers = workersByStatus.GetValueOrDefault("SUSPENDED"),
            activeOnSiteWorkers = await OnSite().CountAsync(),
            activeAssignmentsCount = await db.WorkerProjectAssignments.CountAsync(a => a.AssignmentStatus == "ACTIVE"),
            certificationComplianceRate,
            expiredCertificationsCount,
            expiringWithin30DaysCertificationsCount = certs.Count(c => c.ExpiryDate >= Today && c.ExpiryDate <= Today.AddDays(30)),
            openSafetyIncidents = incidents.Count(s => s is "REPORTED" or "UNDER_INVESTIGATION" or "ACTION_REQUIRED"),
            totalSafetyIncidents = incidents.Count,
            workersByStatus,
            workersByVendor,
            workersByProject,
            dailyAttendanceTrend
        }, "Workforce analytics retrieved successfully");
    }
}