using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Windows;

namespace SimKinema2D;

public partial class WebSimulationWindow : Window
{
    private readonly Services.IWebViewInteropService _interopService;

    public WebSimulationWindow(Services.IWebViewInteropService interopService)
    {
        InitializeComponent();
        _interopService = interopService;
        InitializeAsync();
    }

    private async void InitializeAsync()
    {
        // Must await initialization before setting Source
        await webView.EnsureCoreWebView2Async(null);

        // Bridge setup
        _interopService.Initialize(webView.CoreWebView2);

        // Construct absolute path to simulation.html located in the parent directory of SimKinema2D.sln
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        // bin/Debug/net8.0-windows is typically the baseDir, so we go up 4 levels to get to SimKinema2D root, then up 1 more to the original project directory
        string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", ".."));
        string htmlPath = Path.Combine(projectRoot, "simulation.html");

        if (File.Exists(htmlPath))
        {
            webView.Source = new Uri(htmlPath);
        }
        else
        {
            MessageBox.Show($"File not found:\n{htmlPath}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
