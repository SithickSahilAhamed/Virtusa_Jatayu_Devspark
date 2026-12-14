using Microsoft.EntityFrameworkCore;
public static class Bootstrap
{
    public static async Task Accounts(IServiceProvider services, IConfiguration config)
    {
        if (!config.GetValue<bool>("SEED_DEMO_DATA"))
            return;
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<InfraDb>();
        async Task Add(string email, string name, string phone, string role, string? pass)
        {
            if (string.IsNullOrEmpty(pass) || await db.Users.AnyAsync(x => x.Email == email))
                return;
            db.Users.Add(new()
            {
                Id = Guid.NewGuid().ToString(),
                Email = email,
                FullName = name,
                PhoneNumber = phone,
                Role = role,
                Status = "ACTIVE",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(pass, 12),
                EmailVerified = false,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            });
        }
        if (!await db.Users.AnyAsync(x => x.Role == "PLATFORM_ADMIN"))
            await Add((config["INFRAPULSE_ADMIN_EMAIL"] ?? "admin@infrapulse.gov.in").Trim().ToLowerInvariant(), config["INFRAPULSE_ADMIN_NAME"] ?? "Platform Administrator", "+91 80 2297 5000", "PLATFORM_ADMIN", config["INFRAPULSE_ADMIN_PASSWORD"]);
        var demo = config["INFRAPULSE_DEMO_PASSWORD"];
        await Add("pm@infrapulse.gov.in", "Priya Sharma (PM)", "+91 98450 11223", "PROJECT_MANAGER", demo);
        await Add("vendor@infrapulse.gov.in", "Apex Infrastructure Ltd (Vendor)", "+91 99801 44556", "VENDOR", demo);
        await Add("field@infrapulse.gov.in", "Kavita Reddy (Field QA)", "+91 97410 77889", "FIELD_ENGINEER", demo);
        await Add("finance@infrapulse.gov.in", "Rohan Mehta (Finance)", "+91 96112 33445", "FINANCE_OFFICER", demo);
        await db.SaveChangesAsync();
        await ProjectSeed.Run(db);
        await WorkerSeed.Run(db);
        await IntelligenceSeed.Run(db);
    }
}

