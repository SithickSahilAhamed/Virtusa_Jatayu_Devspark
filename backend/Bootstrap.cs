using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public static class Bootstrap
{
    public const string Sandbox = "InfraPulse_S01_Sandbox";
    public const string Instance = @".\SQLEXPRESS";
    public const string Marker = "S01-v1";

    public static bool Valid(IConfiguration c, string env)
    {
        try
        {
            var cs = new SqlConnectionStringBuilder(c.GetConnectionString("InfraPulse"));
            bool Address(string a) => Uri.TryCreate(a, UriKind.Absolute, out var u)
                && u.GetLeftPart(UriPartial.Authority) == a && u.UserInfo == ""
                && (u.Scheme == "https" || u.Scheme == "http" && u.IsLoopback);
            return env is "QA" or "Development" or "Production"
                && (env == "QA" ? Allowed(cs) : !cs.InitialCatalog.Equals(Sandbox,StringComparison.OrdinalIgnoreCase))
                && cs.DataSource.Trim().Length > 0 && cs.InitialCatalog.Trim().Length > 0
                && (cs.IntegratedSecurity || cs.UserID.Length > 0 && cs.Password.Length > 0)
                && cs.ConnectTimeout is > 0 and <= 60 && cs.AttachDBFilename == "" && cs.FailoverPartner == ""
                && c["INFRAPULSE_JWT_SECRET"] is { Length: >= 48 } key && key.Distinct().Count() >= 12
                && int.TryParse(c["SERVER_PORT"] ?? "8080",out var port) && port is > 0 and <= 65535
                && int.TryParse(c["JWT_ACCESS_TOKEN_EXPIRATION_MS"] ?? "900000",out var a) && a is >= 1000 and <= 3600000
                && long.TryParse(c["JWT_REFRESH_TOKEN_EXPIRATION_MS"] ?? "604800000",out var r) && r > a && r <= 2592000000L
                && Address(c["AI_SERVICE_URL"] ?? "http://127.0.0.1:8014")
                && (c["CORS_ALLOWED_ORIGINS"] ?? "http://localhost:3000,http://127.0.0.1:3000").Split(',').All(Address);
        }
        catch { return false; }
    }
    static bool Allowed(SqlConnectionStringBuilder b) => b.DataSource == Instance && b.InitialCatalog == Sandbox
        && b.IntegratedSecurity && b.AttachDBFilename == "" && b.FailoverPartner == "" && !b.UserInstance;

    public static async Task Target(InfraDb db, bool create = false, bool dry = false)
    {
        var b = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        if (!Allowed(b)) throw new InvalidOperationException();
        b.InitialCatalog = "master";
        await using var master = new SqlConnection(b.ConnectionString);
        await master.OpenAsync();
        async Task<int> Query(SqlConnection conn, string sql) =>
            Convert.ToInt32(await new SqlCommand(sql, conn).ExecuteScalarAsync());
        const string local = "CONVERT(nvarchar(128),SERVERPROPERTY('MachineName'))=@host AND SERVERPROPERTY('InstanceName')='SQLEXPRESS' AND SERVERPROPERTY('ProductMajorVersion')='16'";
        async Task Check(SqlConnection conn, string catalog)
        {
            var cmd = new SqlCommand($"SELECT CASE WHEN {local} AND DB_NAME()=@db THEN 1 ELSE 0 END",conn);
            cmd.Parameters.AddWithValue("@host",Environment.MachineName);
            cmd.Parameters.AddWithValue("@db",catalog);
            if (Convert.ToInt32(await cmd.ExecuteScalarAsync()) != 1) throw new InvalidOperationException();
        }
        await Check(master,"master");
        bool fresh = await Query(master,$"SELECT ISNULL(DB_ID('{Sandbox}'),0)") == 0;
        if (fresh)
        {
            if (dry) return;
            if (!create) throw new InvalidOperationException();
            await new SqlCommand($"CREATE DATABASE [{Sandbox}]",master).ExecuteNonQueryAsync();
        }
        await using var target = new SqlConnection(db.Database.GetConnectionString());
        await target.OpenAsync();
        await Check(target,Sandbox);
        if (fresh) await new SqlCommand($"EXEC sys.sp_addextendedproperty @name=N'InfraPulseFixture', @value=N'{Marker}'",target).ExecuteNonQueryAsync();
        if (await Query(target,$"SELECT COUNT(*) FROM sys.extended_properties WHERE class=0 AND name='InfraPulseFixture' AND value='{Marker}'") != 1)
            throw new InvalidOperationException();
    }
}
