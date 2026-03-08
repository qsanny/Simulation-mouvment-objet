using Microsoft.Extensions.DependencyInjection;
using SimKinema2D.Services;
using SimKinema2D.ViewModels;
using System.Windows;

namespace SimKinema2D;

public partial class App : Application
{
    public static ServiceProvider ServiceProvider { get; private set; } = null!;

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        var services = new ServiceCollection();

        // Services
        services.AddSingleton<IFunctionEvaluator, NCalcFunctionEvaluator>();
        services.AddSingleton<IKinematicTransformer, KinematicTransformer>();
        services.AddSingleton<IConfigService, JsonConfigService>();
        services.AddSingleton<IWebViewInteropService, WebViewInteropService>();


        // ViewModels
        services.AddSingleton<MainViewModel>();

        ServiceProvider = services.BuildServiceProvider();

        var mainWindow = new MainWindow
        {
            DataContext = ServiceProvider.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();
    }
}
