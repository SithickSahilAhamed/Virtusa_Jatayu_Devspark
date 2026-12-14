using Microsoft.EntityFrameworkCore;
// Only records from ProjectVendorDemoSeedRunner in the supplied source.
public static class ProjectSeed
{
    public static async Task Run(InfraDb db)
    {
        var admin = await db.Users.FirstOrDefaultAsync(u => u.Role == "PLATFORM_ADMIN");
        if (admin == null)
            return;
        var pm = await db.Users.FirstOrDefaultAsync(u => u.Email == "pm@infrapulse.gov.in");
        var vendorUser = await db.Users.FirstOrDefaultAsync(u => u.Email == "vendor@infrapulse.gov.in");
        string Id() => Guid.NewGuid().ToString();
        var now = DateTimeOffset.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        if (!await db.Vendors.AnyAsync())
        {
            var v1 = new VendorsRow { Id = Id(), VendorCode = "VND-1001", CompanyName = "ABC Infrastructure Services", ContactPerson = "Rajesh Kumar", Email = "contact@abcinfra.example", PhoneNumber = "+91 98765 43210", AlternatePhone = "+91 98765 43219", AddressLine = "Plot 14, Industrial Estate, Guindy", City = "Chennai", District = "Chennai", State = "Tamil Nadu", Pincode = "600032", GstNumber = "33AAAAA1111A1Z1", RegistrationNumber = "CIN-U45200TN2020PTC123456", Status = "ACTIVE", UserId = vendorUser?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Vendors.Add(v1);
            db.VendorServiceCategories.Add(new()
            {
                VendorId = v1.Id,
                ServiceCategory = "TRENCHING"
            });
            db.VendorServiceCategories.Add(new()
            {
                VendorId = v1.Id,
                ServiceCategory = "ROAD_RESURFACING"
            });
            var v2 = new VendorsRow { Id = Id(), VendorCode = "VND-1002", CompanyName = "Metro Utility Contractors", ContactPerson = "Suresh Raina", Email = "info@metroutility.example", PhoneNumber = "+91 98111 22334", AlternatePhone = null, AddressLine = "2nd Main, Peenya Industrial Area", City = "Bengaluru", District = "Bengaluru Urban", State = "Karnataka", Pincode = "560058", GstNumber = "29BBBBB2222B1Z2", RegistrationNumber = "CIN-U45300KA2019PTC654321", Status = "ACTIVE", UserId = null, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Vendors.Add(v2);
            db.VendorServiceCategories.Add(new()
            {
                VendorId = v2.Id,
                ServiceCategory = "UNDERGROUND_CABLE_INSTALLATION"
            });
            db.VendorServiceCategories.Add(new()
            {
                VendorId = v2.Id,
                ServiceCategory = "BACKFILLING"
            });
            var v3 = new VendorsRow { Id = Id(), VendorCode = "VND-1003", CompanyName = "Southern Roadworks Pvt Ltd", ContactPerson = "Anand Murthy", Email = "projects@southernroads.example", PhoneNumber = "+91 98450 99887", AlternatePhone = null, AddressLine = "NH-44 Bypass Junction", City = "Hyderabad", District = "Hyderabad", State = "Telangana", Pincode = "500034", GstNumber = "36CCCCC3333C1Z3", RegistrationNumber = "CIN-U45400TG2021PTC987654", Status = "PENDING_VERIFICATION", UserId = null, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Vendors.Add(v3);
            db.VendorServiceCategories.Add(new()
            {
                VendorId = v3.Id,
                ServiceCategory = "ROAD_RESURFACING"
            });
            db.VendorServiceCategories.Add(new()
            {
                VendorId = v3.Id,
                ServiceCategory = "FINAL_INSPECTION"
            });
            await db.SaveChangesAsync();
        }
        var vendors = await db.Vendors.ToDictionaryAsync(v => v.VendorCode);
        if (!await db.Projects.AnyAsync())
        {
            var p1 = new ProjectsRow { Id = Id(), ProjectCode = "PRJ-CHE-101", ProjectName = "Chennai Fiber Network Expansion", Description = "High-capacity optical fiber roll-out across northern operational zones.", ProjectType = "FIBER_OPTIC", ClientName = "Infrastructure Development Authority", Region = "Chennai North", State = "Tamil Nadu", District = "Chennai", PrimaryPincode = "600001", StartDate = new DateOnly(2026, 11, 10), TargetEndDate = new DateOnly(2027, 6, 30), Budget = 25000000.00m, Status = "ACTIVE", ProjectManagerId = pm?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Projects.Add(p1);
            if (pm != null)
                db.ProjectManagerAssignments.Add(new()
                {
                    Id = Id(),
                    ManagerId = pm.Id,
                    ProjectId = p1.Id,
                    AssignedBy = admin.Id,
                    AssignedAt = now,
                    Active = true
                });
            if (vendors.ContainsKey("VND-1001"))
                db.ProjectVendors.Add(new()
                {
                    Id = Id(),
                    ProjectId = p1.Id,
                    VendorId = vendors["VND-1001"].Id,
                    AssociatedBy = admin.Id,
                    AssociationStatus = "ACTIVE",
                    AssociatedAt = now,
                    Notes = "Primary contractor for civil trenching and fiber ducting."
                });
            var p2 = new ProjectsRow { Id = Id(), ProjectCode = "PRJ-BLR-202", ProjectName = "Bengaluru Smart Utility Corridor", Description = "Underground utility ducting and power grid resilience modernization.", ProjectType = "UTILITY", ClientName = "Karnataka Urban Infrastructure Corp", Region = "Bengaluru South", State = "Karnataka", District = "Bengaluru Urban", PrimaryPincode = "560001", StartDate = new DateOnly(2026, 12, 1), TargetEndDate = new DateOnly(2027, 8, 15), Budget = 42000000.00m, Status = "PLANNED", ProjectManagerId = pm?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Projects.Add(p2);
            if (pm != null)
                db.ProjectManagerAssignments.Add(new()
                {
                    Id = Id(),
                    ManagerId = pm.Id,
                    ProjectId = p2.Id,
                    AssignedBy = admin.Id,
                    AssignedAt = now,
                    Active = true
                });
            if (vendors.ContainsKey("VND-1002"))
                db.ProjectVendors.Add(new()
                {
                    Id = Id(),
                    ProjectId = p2.Id,
                    VendorId = vendors["VND-1002"].Id,
                    AssociatedBy = admin.Id,
                    AssociationStatus = "ACTIVE",
                    AssociatedAt = now,
                    Notes = "Contractor for underground power conduit encasement."
                });
            var p3 = new ProjectsRow { Id = Id(), ProjectCode = "PRJ-BLR-101", ProjectName = "Smart Grid Optical Fiber & Underground Ducting", Description = "High-density municipal optical conduit network and IoT sub-surface sensors.", ProjectType = "FIBER_OPTIC", ClientName = "Bengaluru Smart City Development Ltd", Region = "Bengaluru Central", State = "Karnataka", District = "Bengaluru Urban", PrimaryPincode = "560038", StartDate = new DateOnly(2026, 10, 1), TargetEndDate = new DateOnly(2027, 5, 31), Budget = 35000000.00m, Status = "ACTIVE", ProjectManagerId = pm?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Projects.Add(p3);
            if (pm != null)
                db.ProjectManagerAssignments.Add(new()
                {
                    Id = Id(),
                    ManagerId = pm.Id,
                    ProjectId = p3.Id,
                    AssignedBy = admin.Id,
                    AssignedAt = now,
                    Active = true
                });
            if (vendors.ContainsKey("VND-1001"))
                db.ProjectVendors.Add(new()
                {
                    Id = Id(),
                    ProjectId = p3.Id,
                    VendorId = vendors["VND-1001"].Id,
                    AssociatedBy = admin.Id,
                    AssociationStatus = "ACTIVE",
                    AssociatedAt = now,
                    Notes = "Approved optical fiber package contractor."
                });
            var p4 = new ProjectsRow { Id = Id(), ProjectCode = "PRJ-HYD-404", ProjectName = "Cyberabad Telecom Conduit & 5G Micro-Cell Spine", Description = "Dedicated telecom corridor ducting and micro-cell station infrastructure.", ProjectType = "TELECOM", ClientName = "Hyderabad Metropolitan Development Authority", Region = "Hyderabad West", State = "Telangana", District = "Hyderabad", PrimaryPincode = "500081", StartDate = new DateOnly(2026, 11, 1), TargetEndDate = new DateOnly(2027, 7, 31), Budget = 28500000.00m, Status = "ACTIVE", ProjectManagerId = pm?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Projects.Add(p4);
            if (pm != null)
                db.ProjectManagerAssignments.Add(new()
                {
                    Id = Id(),
                    ManagerId = pm.Id,
                    ProjectId = p4.Id,
                    AssignedBy = admin.Id,
                    AssignedAt = now,
                    Active = true
                });
            if (vendors.ContainsKey("VND-1002"))
                db.ProjectVendors.Add(new()
                {
                    Id = Id(),
                    ProjectId = p4.Id,
                    VendorId = vendors["VND-1002"].Id,
                    AssociatedBy = admin.Id,
                    AssociationStatus = "ACTIVE",
                    AssociatedAt = now,
                    Notes = "Specialist telecom duct routing contractor."
                });
            var p5 = new ProjectsRow { Id = Id(), ProjectCode = "PRJ-PUN-505", ProjectName = "Pune Ring Road High-Tension Electrical Undergrounding", Description = "Safe underground encasement of overhead 33kV distribution lines and sub-station links.", ProjectType = "ELECTRICAL", ClientName = "Maharashtra State Electricity Distribution Co", Region = "Pune East", State = "Maharashtra", District = "Pune", PrimaryPincode = "411014", StartDate = new DateOnly(2026, 7, 1), TargetEndDate = new DateOnly(2027, 4, 30), Budget = 64000000.00m, Status = "ACTIVE", ProjectManagerId = pm?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Projects.Add(p5);
            if (pm != null)
                db.ProjectManagerAssignments.Add(new()
                {
                    Id = Id(),
                    ManagerId = pm.Id,
                    ProjectId = p5.Id,
                    AssignedBy = admin.Id,
                    AssignedAt = now,
                    Active = true
                });
            if (vendors.ContainsKey("VND-1003"))
                db.ProjectVendors.Add(new()
                {
                    Id = Id(),
                    ProjectId = p5.Id,
                    VendorId = vendors["VND-1003"].Id,
                    AssociatedBy = admin.Id,
                    AssociationStatus = "ACTIVE",
                    AssociatedAt = now,
                    Notes = "Civil excavation and high-tension trench shielding."
                });
            var p6 = new ProjectsRow { Id = Id(), ProjectCode = "PRJ-DEL-606", ProjectName = "National Capital Central Utility Vault Modernization", Description = "Modular pre-cast concrete utility vaults and multi-operator shared conduits.", ProjectType = "UTILITY", ClientName = "Delhi Transco Limited", Region = "Delhi Central", State = "Delhi", District = "New Delhi", PrimaryPincode = "110001", StartDate = new DateOnly(2026, 6, 15), TargetEndDate = new DateOnly(2027, 9, 30), Budget = 75000000.00m, Status = "ON_HOLD", ProjectManagerId = pm?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Projects.Add(p6);
            if (pm != null)
                db.ProjectManagerAssignments.Add(new()
                {
                    Id = Id(),
                    ManagerId = pm.Id,
                    ProjectId = p6.Id,
                    AssignedBy = admin.Id,
                    AssignedAt = now,
                    Active = true
                });
            if (vendors.ContainsKey("VND-1001"))
                db.ProjectVendors.Add(new()
                {
                    Id = Id(),
                    ProjectId = p6.Id,
                    VendorId = vendors["VND-1001"].Id,
                    AssociatedBy = admin.Id,
                    AssociationStatus = "ACTIVE",
                    AssociatedAt = now,
                    Notes = "Pre-cast vault placement and civil works."
                });
            var p7 = new ProjectsRow { Id = Id(), ProjectCode = "PRJ-MUM-707", ProjectName = "Mumbai Coastal Arterial Resurfacing & Drainage Package", Description = "Heavy corridor mastic asphalt resurfacing, curb realignment, and storm runoff drainage.", ProjectType = "ROAD_INFRASTRUCTURE", ClientName = "Brihanmumbai Municipal Corporation", Region = "Mumbai South", State = "Maharashtra", District = "Mumbai City", PrimaryPincode = "400001", StartDate = new DateOnly(2027, 1, 10), TargetEndDate = new DateOnly(2027, 11, 30), Budget = 92000000.00m, Status = "PLANNED", ProjectManagerId = pm?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Projects.Add(p7);
            if (pm != null)
                db.ProjectManagerAssignments.Add(new()
                {
                    Id = Id(),
                    ManagerId = pm.Id,
                    ProjectId = p7.Id,
                    AssignedBy = admin.Id,
                    AssignedAt = now,
                    Active = true
                });
            if (vendors.ContainsKey("VND-1003"))
                db.ProjectVendors.Add(new()
                {
                    Id = Id(),
                    ProjectId = p7.Id,
                    VendorId = vendors["VND-1003"].Id,
                    AssociatedBy = admin.Id,
                    AssociationStatus = "ACTIVE",
                    AssociatedAt = now,
                    Notes = "High-density asphalt paving and deep stormwater line laying."
                });
            var p8 = new ProjectsRow { Id = Id(), ProjectCode = "PRJ-KOL-808", ProjectName = "Kolkata Port Feeder Road & Utility Ducting Grid", Description = "Heavy-duty road foundation reconstruction and integrated stormwater drainage conduits.", ProjectType = "ROAD_INFRASTRUCTURE", ClientName = "Syama Prasad Mookerjee Port Authority", Region = "Kolkata West", State = "West Bengal", District = "Kolkata", PrimaryPincode = "700043", StartDate = new DateOnly(2026, 1, 1), TargetEndDate = new DateOnly(2026, 10, 31), Budget = 21000000.00m, Status = "COMPLETED", ProjectManagerId = pm?.Id, CreatedBy = admin.Id, CreatedAt = now, UpdatedAt = now };
            db.Projects.Add(p8);
            if (pm != null)
                db.ProjectManagerAssignments.Add(new()
                {
                    Id = Id(),
                    ManagerId = pm.Id,
                    ProjectId = p8.Id,
                    AssignedBy = admin.Id,
                    AssignedAt = now,
                    Active = true
                });
            if (vendors.ContainsKey("VND-1003"))
                db.ProjectVendors.Add(new()
                {
                    Id = Id(),
                    ProjectId = p8.Id,
                    VendorId = vendors["VND-1003"].Id,
                    AssociatedBy = admin.Id,
                    AssociationStatus = "ACTIVE",
                    AssociatedAt = now,
                    Notes = "Sub-grade stabilization and finished asphalt wear course."
                });
            await db.SaveChangesAsync();
        }
        var projects = await db.Projects.ToDictionaryAsync(p => p.ProjectCode);
        if (!await db.WorkZones.AnyAsync() && projects.ContainsKey("PRJ-CHE-101"))
        {
            if (projects.ContainsKey("PRJ-CHE-101"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-CHE-101"].Id,
                    ZoneCode = "WZ-600040-001",
                    ZoneName = "Anna Nagar Sector A",
                    Description = "High-density commercial corridor along 2nd Avenue.",
                    Pincode = "600040",
                    Locality = "Anna Nagar",
                    District = "Chennai",
                    State = "Tamil Nadu",
                    CenterLatitude = 13.085000m,
                    CenterLongitude = 80.210100m,
                    Status = "ACTIVE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-CHE-101"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-CHE-101"].Id,
                    ZoneCode = "WZ-600040-002",
                    ZoneName = "Anna Nagar Sector B",
                    Description = "Residential grid and school zone along 5th Main Road.",
                    Pincode = "600040",
                    Locality = "Anna Nagar East",
                    District = "Chennai",
                    State = "Tamil Nadu",
                    CenterLatitude = 13.088000m,
                    CenterLongitude = 80.218000m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-CHE-101"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-CHE-101"].Id,
                    ZoneCode = "WZ-600001-001",
                    ZoneName = "George Town Heritage Zone",
                    Description = "Historic arterial transit and harbor feeder route.",
                    Pincode = "600001",
                    Locality = "George Town",
                    District = "Chennai",
                    State = "Tamil Nadu",
                    CenterLatitude = 13.090000m,
                    CenterLongitude = 80.290000m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-BLR-202"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-BLR-202"].Id,
                    ZoneCode = "WZ-560001-001",
                    ZoneName = "MG Road Metro Corridor",
                    Description = "Central business district and rapid transit underground ducting.",
                    Pincode = "560001",
                    Locality = "MG Road",
                    District = "Bengaluru Urban",
                    State = "Karnataka",
                    CenterLatitude = 12.975600m,
                    CenterLongitude = 77.606600m,
                    Status = "ACTIVE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-BLR-202"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-BLR-202"].Id,
                    ZoneCode = "WZ-560001-002",
                    ZoneName = "Brigade Junction Sector 2",
                    Description = "Commercial intersection with pedestrian subways.",
                    Pincode = "560001",
                    Locality = "Brigade Road",
                    District = "Bengaluru Urban",
                    State = "Karnataka",
                    CenterLatitude = 12.971600m,
                    CenterLongitude = 77.607000m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-BLR-101"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-BLR-101"].Id,
                    ZoneCode = "WZ-560038-001",
                    ZoneName = "Indiranagar 100 Feet Road Corridor",
                    Description = "High-density commercial corridor with integrated optical fiber backbone.",
                    Pincode = "560038",
                    Locality = "Indiranagar",
                    District = "Bengaluru Urban",
                    State = "Karnataka",
                    CenterLatitude = 12.978400m,
                    CenterLongitude = 77.640800m,
                    Status = "ACTIVE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-BLR-101"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-BLR-101"].Id,
                    ZoneCode = "WZ-560038-002",
                    ZoneName = "CMH Road Sub-Surface Vault",
                    Description = "Metro feeder corridor sub-surface conduit chambers.",
                    Pincode = "560038",
                    Locality = "CMH Road",
                    District = "Bengaluru Urban",
                    State = "Karnataka",
                    CenterLatitude = 12.979000m,
                    CenterLongitude = 77.644000m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-HYD-404"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-HYD-404"].Id,
                    ZoneCode = "WZ-500081-001",
                    ZoneName = "HITEC City Cyber Towers Ring",
                    Description = "IT tech corridor micro-trenching and 5G base conduit node.",
                    Pincode = "500081",
                    Locality = "HITEC City",
                    District = "Hyderabad",
                    State = "Telangana",
                    CenterLatitude = 17.450400m,
                    CenterLongitude = 78.380800m,
                    Status = "ACTIVE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-HYD-404"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-HYD-404"].Id,
                    ZoneCode = "WZ-500081-002",
                    ZoneName = "Madhapur Metro Station Flank",
                    Description = "Urban pedestrian thoroughfare sub-surface telecom ducting.",
                    Pincode = "500081",
                    Locality = "Madhapur",
                    District = "Hyderabad",
                    State = "Telangana",
                    CenterLatitude = 17.448500m,
                    CenterLongitude = 78.390800m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-PUN-505"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-PUN-505"].Id,
                    ZoneCode = "WZ-411014-001",
                    ZoneName = "Viman Nagar Substation Corridor",
                    Description = "High-voltage 33kV cable encasement and concrete duct banks.",
                    Pincode = "411014",
                    Locality = "Viman Nagar",
                    District = "Pune",
                    State = "Maharashtra",
                    CenterLatitude = 18.567900m,
                    CenterLongitude = 73.914300m,
                    Status = "ACTIVE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-PUN-505"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-PUN-505"].Id,
                    ZoneCode = "WZ-411014-002",
                    ZoneName = "Kharadi IT Park Feeder Trench",
                    Description = "Underground distribution line trenching and safety shielding.",
                    Pincode = "411014",
                    Locality = "Kharadi",
                    District = "Pune",
                    State = "Maharashtra",
                    CenterLatitude = 18.551500m,
                    CenterLongitude = 73.934800m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-DEL-606"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-DEL-606"].Id,
                    ZoneCode = "WZ-110001-001",
                    ZoneName = "Connaught Place Radial 1 Vault",
                    Description = "Modular pre-cast concrete multi-utility tunnel placement.",
                    Pincode = "110001",
                    Locality = "Connaught Place",
                    District = "New Delhi",
                    State = "Delhi",
                    CenterLatitude = 28.632800m,
                    CenterLongitude = 77.219700m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-DEL-606"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-DEL-606"].Id,
                    ZoneCode = "WZ-110001-002",
                    ZoneName = "Barakhamba Road Junction Vault",
                    Description = "Deep utility vault inspection and automated monitoring system.",
                    Pincode = "110001",
                    Locality = "Barakhamba Road",
                    District = "New Delhi",
                    State = "Delhi",
                    CenterLatitude = 28.629000m,
                    CenterLongitude = 77.227000m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-MUM-707"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-MUM-707"].Id,
                    ZoneCode = "WZ-400001-001",
                    ZoneName = "Marine Drive South Promenade Sector",
                    Description = "Mastic asphalt wear-course resurfacing and storm drain clearing.",
                    Pincode = "400001",
                    Locality = "Marine Drive",
                    District = "Mumbai City",
                    State = "Maharashtra",
                    CenterLatitude = 18.943800m,
                    CenterLongitude = 72.823200m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-MUM-707"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-MUM-707"].Id,
                    ZoneCode = "WZ-400001-002",
                    ZoneName = "Nariman Point Stormwater Outfall",
                    Description = "Reinforced concrete tidal flap valve installation and trenching.",
                    Pincode = "400001",
                    Locality = "Nariman Point",
                    District = "Mumbai City",
                    State = "Maharashtra",
                    CenterLatitude = 18.926000m,
                    CenterLongitude = 72.822000m,
                    Status = "AVAILABLE",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-KOL-808"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-KOL-808"].Id,
                    ZoneCode = "WZ-700043-001",
                    ZoneName = "Garden Reach Circular Road Port Link",
                    Description = "Heavy-duty sub-base reconstruction and drainage culverts.",
                    Pincode = "700043",
                    Locality = "Garden Reach",
                    District = "Kolkata",
                    State = "West Bengal",
                    CenterLatitude = 22.541000m,
                    CenterLongitude = 88.305000m,
                    Status = "COMPLETED",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            if (projects.ContainsKey("PRJ-KOL-808"))
                db.WorkZones.Add(new()
                {
                    Id = Id(),
                    ProjectId = projects["PRJ-KOL-808"].Id,
                    ZoneCode = "WZ-700043-002",
                    ZoneName = "Kidderpore Dock Feeder Sector",
                    Description = "Industrial asphalt finishing and subterranean cable ducting.",
                    Pincode = "700043",
                    Locality = "Kidderpore",
                    District = "Kolkata",
                    State = "West Bengal",
                    CenterLatitude = 22.535000m,
                    CenterLongitude = 88.318000m,
                    Status = "COMPLETED",
                    GeofenceRadiusMeters = 500,
                    CreatedBy = admin.Id,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            await db.SaveChangesAsync();
            var zones = await db.WorkZones.ToDictionaryAsync(z => z.ZoneCode);
            if (!await db.WorkAssignments.AnyAsync())
            {
                if (zones.ContainsKey("WZ-600040-001") && vendors.ContainsKey("VND-1001"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-001001",
                        ProjectId = zones["WZ-600040-001"].ProjectId,
                        WorkZoneId = zones["WZ-600040-001"].Id,
                        VendorId = vendors["VND-1001"].Id,
                        WorkType = "TRENCHING",
                        Title = "Trenching - Anna Nagar Sector A",
                        Description = "Mechanical excavation and trench preparation for optical fiber duct installation.",
                        PlannedStartDate = new DateOnly(2026, 11, 10),
                        TargetEndDate = new DateOnly(2026, 11, 20),
                        Priority = "HIGH",
                        Status = "ACCEPTED",
                        Instructions = "Follow approved infrastructure safety procedures and prepare trench for conduit laying.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-600001-001") && vendors.ContainsKey("VND-1001"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-001002",
                        ProjectId = zones["WZ-600001-001"].ProjectId,
                        WorkZoneId = zones["WZ-600001-001"].Id,
                        VendorId = vendors["VND-1001"].Id,
                        WorkType = "ROAD_RESURFACING",
                        Title = "Surface Restoration - George Town Heritage Corridor",
                        Description = "High-grade asphalt mastic resurfacing and compaction over backfilled trench line.",
                        PlannedStartDate = new DateOnly(2026, 11, 15),
                        TargetEndDate = new DateOnly(2026, 11, 28),
                        Priority = "MEDIUM",
                        Status = "ASSIGNED",
                        Instructions = "Ensure smooth transitions with existing pavement levels and clean curb edges.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-600040-002") && vendors.ContainsKey("VND-1001"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-001003",
                        ProjectId = zones["WZ-600040-002"].ProjectId,
                        WorkZoneId = zones["WZ-600040-002"].Id,
                        VendorId = vendors["VND-1001"].Id,
                        WorkType = "BACKFILLING",
                        Title = "Trench Backfilling & Compaction - Anna Nagar East",
                        Description = "Graded granular backfill with pneumatic layer compaction and safety tape embedment.",
                        PlannedStartDate = new DateOnly(2026, 11, 5),
                        TargetEndDate = new DateOnly(2026, 11, 14),
                        Priority = "HIGH",
                        Status = "COMPLETED",
                        Instructions = "Achieve 95% standard proctor compaction density prior to asphalt resurfacing handover.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-560001-001") && vendors.ContainsKey("VND-1002"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-002001",
                        ProjectId = zones["WZ-560001-001"].ProjectId,
                        WorkZoneId = zones["WZ-560001-001"].Id,
                        VendorId = vendors["VND-1002"].Id,
                        WorkType = "UNDERGROUND_CABLE_INSTALLATION",
                        Title = "Underground Cable Ducting - MG Road Metro Corridor",
                        Description = "High-density HDPE conduit stringing and optical fiber splicing along central metro corridor.",
                        PlannedStartDate = new DateOnly(2026, 12, 1),
                        TargetEndDate = new DateOnly(2026, 12, 20),
                        Priority = "HIGH",
                        Status = "IN_PROGRESS",
                        Instructions = "Coordinate with metro rail authority for overnight execution window (01:00 to 04:30).",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-560001-002") && vendors.ContainsKey("VND-1002"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-002002",
                        ProjectId = zones["WZ-560001-002"].ProjectId,
                        WorkZoneId = zones["WZ-560001-002"].Id,
                        VendorId = vendors["VND-1002"].Id,
                        WorkType = "BACKFILLING",
                        Title = "Sub-surface Encasement - Brigade Junction",
                        Description = "Controlled low-strength material backfill around multi-service utility conduits.",
                        PlannedStartDate = new DateOnly(2026, 12, 15),
                        TargetEndDate = new DateOnly(2026, 12, 30),
                        Priority = "MEDIUM",
                        Status = "ASSIGNED",
                        Instructions = "Verify warning ribbon placement 300mm above top pipe crown.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-560038-001") && vendors.ContainsKey("VND-1001"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-003001",
                        ProjectId = zones["WZ-560038-001"].ProjectId,
                        WorkZoneId = zones["WZ-560038-001"].Id,
                        VendorId = vendors["VND-1001"].Id,
                        WorkType = "TRENCHING",
                        Title = "Micro-Trenching - Indiranagar 100ft Road",
                        Description = "Precision pavement micro-trenching for urban optical fiber spine.",
                        PlannedStartDate = new DateOnly(2026, 10, 5),
                        TargetEndDate = new DateOnly(2026, 10, 25),
                        Priority = "HIGH",
                        Status = "COMPLETED",
                        Instructions = "Clean vacuum slurry extraction required during trench cut.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-560038-002") && vendors.ContainsKey("VND-1001"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-003002",
                        ProjectId = zones["WZ-560038-002"].ProjectId,
                        WorkZoneId = zones["WZ-560038-002"].Id,
                        VendorId = vendors["VND-1001"].Id,
                        WorkType = "UNDERGROUND_CABLE_INSTALLATION",
                        Title = "Fiber Blowing & Pulling - CMH Road Sub-Surface Vault",
                        Description = "Compressed air fiber blowing through 4-way sub-ducts into distribution vault.",
                        PlannedStartDate = new DateOnly(2026, 11, 1),
                        TargetEndDate = new DateOnly(2026, 11, 25),
                        Priority = "HIGH",
                        Status = "IN_PROGRESS",
                        Instructions = "Document OTDR bi-directional attenuation test results per fiber strand.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-500081-001") && vendors.ContainsKey("VND-1002"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-004001",
                        ProjectId = zones["WZ-500081-001"].ProjectId,
                        WorkZoneId = zones["WZ-500081-001"].Id,
                        VendorId = vendors["VND-1002"].Id,
                        WorkType = "TRENCHING",
                        Title = "Telecom Trenching - HITEC City Cyber Towers Ring",
                        Description = "Sidewalk micro-trenching along Cyber Towers peripheral road.",
                        PlannedStartDate = new DateOnly(2026, 11, 2),
                        TargetEndDate = new DateOnly(2026, 11, 18),
                        Priority = "HIGH",
                        Status = "IN_PROGRESS",
                        Instructions = "Maintain continuous pedestrian safety barricades and illuminated signage.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-500081-002") && vendors.ContainsKey("VND-1002"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-004002",
                        ProjectId = zones["WZ-500081-002"].ProjectId,
                        WorkZoneId = zones["WZ-500081-002"].Id,
                        VendorId = vendors["VND-1002"].Id,
                        WorkType = "UNDERGROUND_CABLE_INSTALLATION",
                        Title = "Conduit Routing - Madhapur Metro Station Flank",
                        Description = "Subterranean conduit installation and feeder junction link to metro station concourse.",
                        PlannedStartDate = new DateOnly(2026, 11, 12),
                        TargetEndDate = new DateOnly(2026, 11, 30),
                        Priority = "MEDIUM",
                        Status = "ACCEPTED",
                        Instructions = "Strict adherence to municipal underground utility depth guidelines (min 1.2m depth).",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-411014-001") && vendors.ContainsKey("VND-1003"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-005001",
                        ProjectId = zones["WZ-411014-001"].ProjectId,
                        WorkZoneId = zones["WZ-411014-001"].Id,
                        VendorId = vendors["VND-1003"].Id,
                        WorkType = "ROAD_RESURFACING",
                        Title = "Asphalt Patch Resurfacing - Viman Nagar Substation Corridor",
                        Description = "Trench backfill bituminous macadam resurfacing and hot mix asphalt rolling.",
                        PlannedStartDate = new DateOnly(2026, 10, 15),
                        TargetEndDate = new DateOnly(2026, 11, 10),
                        Priority = "HIGH",
                        Status = "IN_PROGRESS",
                        Instructions = "Ensure seamless joint welding with adjacent asphalt wear course.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-411014-002") && vendors.ContainsKey("VND-1003"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-005002",
                        ProjectId = zones["WZ-411014-002"].ProjectId,
                        WorkZoneId = zones["WZ-411014-002"].Id,
                        VendorId = vendors["VND-1003"].Id,
                        WorkType = "FINAL_INSPECTION",
                        Title = "Substation Trench Final Quality Inspection - Kharadi IT Park",
                        Description = "Comprehensive engineering audit of civil reinstatement and conduit isolation.",
                        PlannedStartDate = new DateOnly(2026, 11, 8),
                        TargetEndDate = new DateOnly(2026, 11, 20),
                        Priority = "MEDIUM",
                        Status = "SUBMITTED_FOR_REVIEW",
                        Instructions = "Submit photographic evidence and compaction test certificates for PM review.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-110001-001") && vendors.ContainsKey("VND-1001"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-006001",
                        ProjectId = zones["WZ-110001-001"].ProjectId,
                        WorkZoneId = zones["WZ-110001-001"].Id,
                        VendorId = vendors["VND-1001"].Id,
                        WorkType = "TRENCHING",
                        Title = "Pre-cast Vault Excavation - Connaught Place Radial 1",
                        Description = "Deep shored excavation for pre-cast modular utility chamber installation.",
                        PlannedStartDate = new DateOnly(2026, 8, 1),
                        TargetEndDate = new DateOnly(2026, 9, 15),
                        Priority = "HIGH",
                        Status = "COMPLETED",
                        Instructions = "Install heavy-duty trench safety shoring boxes to prevent wall collapse.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-700043-001") && vendors.ContainsKey("VND-1003"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-008001",
                        ProjectId = zones["WZ-700043-001"].ProjectId,
                        WorkZoneId = zones["WZ-700043-001"].Id,
                        VendorId = vendors["VND-1003"].Id,
                        WorkType = "ROAD_RESURFACING",
                        Title = "Heavy-Duty Road Base & Asphalt Paving - Garden Reach Port Link",
                        Description = "Sub-grade soil stabilization, wet-mix macadam base, and dense bituminous asphalt wear course.",
                        PlannedStartDate = new DateOnly(2026, 3, 1),
                        TargetEndDate = new DateOnly(2026, 7, 31),
                        Priority = "HIGH",
                        Status = "COMPLETED",
                        Instructions = "Passed 100% core sample density and surface smoothness specifications.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                if (zones.ContainsKey("WZ-700043-002") && vendors.ContainsKey("VND-1003"))
                    db.WorkAssignments.Add(new()
                    {
                        Id = Id(),
                        AssignmentCode = "INF-WA-2026-008002",
                        ProjectId = zones["WZ-700043-002"].ProjectId,
                        WorkZoneId = zones["WZ-700043-002"].Id,
                        VendorId = vendors["VND-1003"].Id,
                        WorkType = "FINAL_INSPECTION",
                        Title = "Port Feeder Final Infrastructure Engineering Handover - Kidderpore",
                        Description = "Final municipal handover inspection and storm runoff cross-drain clearance.",
                        PlannedStartDate = new DateOnly(2026, 8, 1),
                        TargetEndDate = new DateOnly(2026, 9, 30),
                        Priority = "MEDIUM",
                        Status = "COMPLETED",
                        Instructions = "Formal municipal acceptance certificate issued with zero defect liability notices.",
                        CreatedBy = admin.Id,
                        ReleaseStatus = "PENDING_RELEASE",
                        CreatedAt = now,
                        UpdatedAt = now
                    });
                await db.SaveChangesAsync();
            }
        }
        await tx.CommitAsync();
    }
}