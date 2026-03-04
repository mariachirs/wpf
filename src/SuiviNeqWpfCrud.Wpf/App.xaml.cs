using System.Windows;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using SuiviNeqWpfCrud.Application.Interfaces;
using SuiviNeqWpfCrud.Application.Services;
using SuiviNeqWpfCrud.Domain.Mapping;
using SuiviNeqWpfCrud.Infrastructure.Repositories;
using SuiviNeqWpfCrud.Wpf.ViewModels;
using SuiviNeqWpfCrud.Wpf.Views;

namespace SuiviNeqWpfCrud.Wpf;

public partial class App 
{
    private ServiceProvider? _provider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // TODO: ajuste aqui
        var connectionString =
            "Server=.;Database=SeuDb;Trusted_Connection=True;TrustServerCertificate=True;";

        var services = new ServiceCollection();

        // AutoMapper
        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<OrganisationProfile>());
        mapperConfig.AssertConfigurationIsValid();
        services.AddSingleton<IMapper>(_ => mapperConfig.CreateMapper());

        // App services
        services.AddSingleton<IOrganisationSnapshotRepository>(_ => new OrganisationSnapshotRepository(connectionString));
        services.AddSingleton<IOrganisationSnapshotService, OrganisationSnapshotService>();

        // ViewModels + Views
        services.AddTransient<SuiviNeqViewModel>();
        services.AddTransient<SuiviNeqView>();

        _provider = services.BuildServiceProvider();

        var view = _provider.GetRequiredService<SuiviNeqView>();
        view.DataContext = _provider.GetRequiredService<SuiviNeqViewModel>();

        var window = new MainWindow
        {
            Title = "Suivi NEQ (SQL direto + AutoMapper)",
            Content = view,
            Width = 1000,
            Height = 740,
            WindowStartupLocation = WindowStartupLocation.CenterScreen
        };

        window.Show();
    }
}
