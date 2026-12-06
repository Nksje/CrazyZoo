using System.Windows;
using CrazyZoo.Core.Persistence;
using CrazyZoo.Core.Services;
using CrazyZoo.Data;
using CrazyZoo.Wpf.Services;
using CrazyZoo.Wpf.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CrazyZoo.Wpf;

// App koostab objektid ühe korra (DI). StartupUri on App.xaml-ist eemaldatud.
public partial class App : Application
{
    private ServiceProvider? _provider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ConfigureServices();

        MainWindow = _provider!.GetRequiredService<MainWindow>();
        MainWindow.Show();
    }

    private void ConfigureServices()
    {
        AppSettings settings = AppSettings.Load();
        var services = new ServiceCollection();

        // Siin ja ainult siin valitakse salvestusteostus (appsettings.json → "Storage").
        // Kõik teostused täidavad sama lepingut IWorldStorage.
        if (Is(settings.Storage, "Ef"))
        {
            // Vol.5: EF Core. Factory loob igale salvestamisele/laadimisele uue konteksti.
            services.AddDbContextFactory<ZooDbContext>(options =>
                options.UseSqlServer(settings.EfConnectionString));
            services.AddSingleton<IWorldStorage, EfWorldStorage>();
            services.AddSingleton<IStorageLocationPicker>(new FixedLocationPicker("default"));
        }
        else if (Is(settings.Storage, "AdoNet") || Is(settings.Storage, "Sql"))
        {
            // Vol.4: ADO.NET
            services.AddSingleton<IWorldStorage>(new SqlWorldStorage(settings.ConnectionString));
            services.AddSingleton<IStorageLocationPicker>(new FixedLocationPicker("default"));
        }
        else
        {
            services.AddSingleton<JsonWorldStorage>();
            services.AddSingleton<XmlWorldStorage>();
            services.AddSingleton<IWorldStorage, FileWorldStorage>();
            services.AddSingleton<IStorageLocationPicker, FileDialogLocationPicker>();
        }

        // Vol.5: rakendusteenus, mida ViewModel kasutab
        services.AddSingleton<WorldPersistenceService>();

        services.AddTransient<MainViewModel>();
        services.AddTransient<MainWindow>();

        _provider = services.BuildServiceProvider();
    }

    private static bool Is(string value, string expected)
        => string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);

    protected override void OnExit(ExitEventArgs e)
    {
        _provider?.Dispose();
        base.OnExit(e);
    }
}
