using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/v1/vendors"), Route("api/vendors")]
public class VendorController(InfraDb context, AuditService audit) : Operations(context, audit)
{
    async Task<VendorsRow> Find(string id) => await db.Vendors.FindAsync(id) ?? throw new ApiFailure("Vendor not found with id: " + id, 404);
    public record VendorDto(string Id, string VendorCode, string CompanyName, string ContactPerson, string Email, string PhoneNumber, string? AlternatePhone, string? AddressLine, string? City, string? District, string? State, string Pincode, string? GstNumber, string? RegistrationNumber, string Status, string[] ServiceCategories, string? UserId, DateTimeOffset? CreatedAt, DateTimeOffset? UpdatedAt, int ActiveProjectsCount)
    {
        public object? AssociatedProjects
        {
            get; set;
        }
        public object? AuditTrail
        {
            get; set;
        }
    }
    IQueryable<VendorDto> View(IQueryable<VendorsRow> q) => q.Select(v => new VendorDto(v.Id, v.VendorCode, v.CompanyName, v.ContactPerson, v.Email, v.PhoneNumber, v.AlternatePhone, v.AddressLine, v.City, v.District, v.State, v.Pincode, v.GstNumber, v.RegistrationNumber, v.Status, db.VendorServiceCategories.Where(c => c.VendorId == v.Id).Select(c => c.ServiceCategory).ToArray(), v.UserId, v.CreatedAt, v.UpdatedAt, db.ProjectVendors.Count(a => a.VendorId == v.Id && a.AssociationStatus == "ACTIVE")));
    Task<VendorDto> Dto(string id) => View(db.Vendors.Where(v => v.Id == id)).SingleAsync();
    [HttpGet, Authorize(Policy = "VENDOR_VIEW")]
    public Task<Envelope> List(string? search, string? status, string? category, string? city, string? district, int page = 0, int size = 10, string sort = "createdAt,desc")
    {
        var q = db.Vendors.AsQueryable();
        if (status != null)
            q = q.Where(v => v.Status == status);
        if (Role == "VENDOR")
            q = q.Where(v => v.UserId == Actor);
        else
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = "%" + search.Trim() + "%";
                q = q.Where(v => EF.Functions.Like(v.CompanyName, pattern) || EF.Functions.Like(v.ContactPerson, pattern) || EF.Functions.Like(v.VendorCode, pattern) || EF.Functions.Like(v.Email, pattern));
            }
            if (!string.IsNullOrWhiteSpace(city))
                q = q.Where(v => v.City == city.Trim());
            if (!string.IsNullOrWhiteSpace(district))
                q = q.Where(v => v.District == district.Trim());
            if (category != null)
                q = q.Where(v => db.VendorServiceCategories.Any(c => c.VendorId == v.Id && c.ServiceCategory == category));
        }
        return Pages.Of(View(q.Sort(sort)), page, size);
    }
    [HttpGet("{id}"), Authorize(Policy = "VENDOR_VIEW")]
    public async Task<Envelope> Detail(string id)
    {
        var v = await Find(id);
        if (Role == "VENDOR" && v.UserId != Actor)
            throw new ApiFailure("Access denied: you can only view your own vendor profile", 403);
        var dto = await Dto(id);
        dto.AssociatedProjects = await (from a in db.ProjectVendors join p in db.Projects on a.ProjectId equals p.Id where a.VendorId == id select new { associationId = a.Id, a.ProjectId, p.ProjectCode, p.ProjectName, p.ProjectType, projectStatus = p.Status, p.Region, p.State, p.StartDate, p.TargetEndDate, a.AssociationStatus, a.AssociatedAt, a.DeactivatedAt, a.Notes }).ToListAsync();
        dto.AuditTrail = await Trail("VENDOR", id).ToListAsync();
        return Envelope.Ok(dto);
    }
    async Task Apply(VendorsRow v, UpdateVendorRequest r)
    {
        string email = r.Email.Trim().ToLowerInvariant();
        if (await db.Vendors.AnyAsync(x => x.Id != v.Id && x.Email == email))
            throw new ApiFailure("A vendor with this email already exists: " + r.Email, 409);
        if (Role == "PLATFORM_ADMIN")
        {
            v.CompanyName = r.CompanyName.Trim();
            v.GstNumber = r.GstNumber;
            v.RegistrationNumber = r.RegistrationNumber;
            var previous = await db.VendorServiceCategories.Where(c => c.VendorId == v.Id).ToListAsync();
            foreach (var c in previous.Where(c => !r.ServiceCategories.Contains(c.ServiceCategory)))
                db.VendorServiceCategories.Remove(c);
            foreach (var category in r.ServiceCategories.Except(previous.Select(c => c.ServiceCategory)))
            {
                if (category != "OTHER")
                    SchedulingService.Name(category);
                db.VendorServiceCategories.Add(new()
                {
                    VendorId = v.Id,
                    ServiceCategory = category
                });
            }
        }
        v.ContactPerson = r.ContactPerson.Trim();
        v.Email = email;
        v.PhoneNumber = r.PhoneNumber.Trim();
        v.AlternatePhone = r.AlternatePhone;
        v.AddressLine = r.AddressLine;
        v.City = r.City;
        v.District = r.District;
        v.State = r.State;
        v.Pincode = r.Pincode.Trim();
        v.UpdatedAt = DateTimeOffset.UtcNow;
    }
    [HttpPost, Authorize(Policy = "VENDOR_CREATE")]
    public async Task<IActionResult> Create(CreateVendorRequest r)
    {
        string code;
        int attempts = 0;
        do
        {
            code = "VND-" + (++attempts > 50 ? NewId()[..8].ToUpperInvariant() : Random.Shared.Next(1000, 10000).ToString());
        } while (await db.Vendors.AnyAsync(v => v.VendorCode == code));
        var v = new VendorsRow { Id = NewId(), VendorCode = code, CreatedBy = Actor, Status = "PENDING_VERIFICATION", CreatedAt = DateTimeOffset.UtcNow };
        await Apply(v, new(r.CompanyName, r.ContactPerson, r.Email, r.PhoneNumber, r.AlternatePhone, r.AddressLine, r.City, r.District, r.State, r.Pincode, r.GstNumber, r.RegistrationNumber, r.ServiceCategories));
        if (!string.IsNullOrWhiteSpace(r.UserId))
            v.UserId = (await db.Users.FindAsync(r.UserId) ?? throw new ApiFailure("Linked user not found")).Id;
        db.Vendors.Add(v);
        await Save("VENDOR_CREATED", "VENDOR", v.Id, $"Vendor {v.CompanyName} ({code}) created in PENDING_VERIFICATION status");
        return StatusCode(201, Envelope.Ok(await Dto(v.Id), "Vendor created successfully"));
    }
    [HttpPut("{id}"), Authorize(Roles = "PLATFORM_ADMIN,VENDOR")]
    public async Task<Envelope> Update(string id, UpdateVendorRequest r)
    {
        var v = await Find(id);
        if (Role != "PLATFORM_ADMIN" && v.UserId != Actor)
            throw new ApiFailure("You do not have permission to update this vendor", 403);
        await Apply(v, r);
        await Save("VENDOR_UPDATED", "VENDOR", id, $"Vendor {v.CompanyName} details updated by {(await Current()).FullName}");
        return Envelope.Ok(await Dto(id), "Vendor updated successfully");
    }
    [HttpPatch("{id}/status"), Authorize(Policy = "VENDOR_STATUS_MANAGE")]
    public async Task<Envelope> Status(string id, UpdateVendorStatusRequest r)
    {
        var v = await Find(id);
        string old = v.Status;
        if (old != r.Status && (r.Status == "PENDING_VERIFICATION" || old == "PENDING_VERIFICATION" && r.Status == "SUSPENDED"))
            throw new ApiFailure($"Invalid vendor status transition from {old} to {r.Status}");
        v.Status = r.Status;
        v.UpdatedAt = DateTimeOffset.UtcNow;
        string reason = r.Reason?.Trim() ?? "No reason provided";
        string type = v.Status switch
        {
            "ACTIVE" => "VENDOR_ACTIVATED",
            "SUSPENDED" => "VENDOR_SUSPENDED",
            "INACTIVE" => "VENDOR_DEACTIVATED",
            _ => "VENDOR_STATUS_CHANGED"
        };
        await Save(type, "VENDOR", id, $"Vendor status changed from {old} to {v.Status}. Reason: {reason}", reason);
        return Envelope.Ok(await Dto(id), "Vendor status updated successfully");
    }
}