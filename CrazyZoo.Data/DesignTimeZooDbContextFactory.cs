using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CrazyZoo.Data;

// Design-time factory: dotnet-ef loob selle abil konteksti migratsioonikäskude jaoks
// (WPF-akent pole vaja käivitada). Rakendus ise kasutab IDbContextFactory<ZooDbContext> (App.xaml.cs).
public class DesignTimeZooDbContextFactory : IDesignTimeDbContextFactory<ZooDbContext>
{
    public const string LocalDbConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=CrazyZooEf;Integrated Security=True;TrustServerCertificate=True";

    public ZooDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ZooDbContext>()
            .UseSqlServer(LocalDbConnectionString)
            .Options;

        return new ZooDbContext(options);
    }
}
