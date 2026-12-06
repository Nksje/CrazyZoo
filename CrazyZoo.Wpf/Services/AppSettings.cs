using System.IO;
using System.Text.Json;

namespace CrazyZoo.Wpf.Services;

// Seadistus failist appsettings.json (kopeeritakse exe kõrvale)
public class AppSettings
{
    // "File" = JSON/XML failid, "AdoNet" (või "Sql") = LocalDB + ADO.NET, "Ef" = LocalDB + EF Core
    public string Storage { get; set; } = "File";

    // ADO.NET andmebaas (tabelid loob db/create.sql)
    public string ConnectionString { get; set; } = "";

    // EF Core andmebaas (skeemi loovad migratsioonid)
    public string EfConnectionString { get; set; } =
        @"Server=(localdb)\MSSQLLocalDB;Database=CrazyZooEf;Integrated Security=true;TrustServerCertificate=true";

    public static AppSettings Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
            return new AppSettings();

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }
}
