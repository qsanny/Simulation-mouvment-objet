using SimKinema2D.Models;
using SimKinema2D.ViewModels;
using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using SimKinema2D.Services;

namespace SimKinema2D;

public partial class MainWindow : Window
{
    private MainViewModel Vm => (MainViewModel)DataContext;
    private readonly IWebViewInteropService _interopService;
    
    private Point _drawStart;
    private SimObjectViewModel? _currentDrawObj;

    public MainWindow()
    {
        InitializeComponent();
        
        // Grab service from App (since MainWindow doesn't have a constructor with params yet in generic app.xaml setups)
        _interopService = App.ServiceProvider.GetRequiredService<IWebViewInteropService>();

        InitializeAsync();
    }

    private async void InitializeAsync()
    {
        await SimWebView.EnsureCoreWebView2Async(null);
        SimWebView.CoreWebView2InitializationCompleted += SimWebView_CoreWebView2InitializationCompleted;
        
        // Load the HTML file
        string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..", "simulation.html");
        htmlPath = Path.GetFullPath(htmlPath);
        if (File.Exists(htmlPath))
        {
            SimWebView.Source = new Uri(htmlPath);
        }
        else
        {
            // Fallback for published builds
            string localHtmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "simulation.html");
            if (File.Exists(localHtmlPath))
            {
                SimWebView.Source = new Uri(localHtmlPath);
            }
        }
    }

    private void SimWebView_CoreWebView2InitializationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
    {
        if (e.IsSuccess)
        {
            _interopService.Initialize(SimWebView.CoreWebView2);
        }
    }

    private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (!Vm.IsEditMode) return;
        
        if (Vm.SelectedTool == "select")
        {
            if (e.OriginalSource is FrameworkElement fe && fe.DataContext is SimObjectViewModel clickedObj)
            {
                Vm.SelectedObject = clickedObj;
            }
            else
            {
                Vm.SelectedObject = null;
            }
            return;
        }

        var pos = e.GetPosition((IInputElement)sender);
        _drawStart = pos;

        var obj = new SimObject
        {
            Id = $"obj_{Vm.CanvasVm.Objects.Count + 1}",
            Type = Vm.SelectedTool == "rect" ? ObjectType.Rectangle : ObjectType.Circle,
            OrigX = pos.X,
            OrigY = pos.Y,
            Width = 0, Height = 0, Radius = 0,
            Name = "New " + Vm.SelectedTool
        };

        _currentDrawObj = new SimObjectViewModel(obj);
        Vm.CanvasVm.Objects.Add(_currentDrawObj);
        Vm.SelectedObject = _currentDrawObj;
    }

    private void Canvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (_currentDrawObj == null || e.LeftButton != MouseButtonState.Pressed) return;

        var pos = e.GetPosition((IInputElement)sender);
        double dx = pos.X - _drawStart.X;
        double dy = pos.Y - _drawStart.Y;

        if (_currentDrawObj.Type == ObjectType.Rectangle)
        {
            _currentDrawObj.OrigX = Math.Min(_drawStart.X, pos.X);
            _currentDrawObj.OrigY = Math.Min(_drawStart.Y, pos.Y);
            _currentDrawObj.Width = Math.Abs(dx);
            _currentDrawObj.Height = Math.Abs(dy);
        }
        else if (_currentDrawObj.Type == ObjectType.Circle)
        {
            _currentDrawObj.Radius = Math.Sqrt(dx * dx + dy * dy);
        }
    }

    private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_currentDrawObj != null)
        {
            if (_currentDrawObj.Type == ObjectType.Rectangle && _currentDrawObj.Width < 5)
                Vm.CanvasVm.Objects.Remove(_currentDrawObj);
            else if (_currentDrawObj.Type == ObjectType.Circle && _currentDrawObj.Radius < 5)
                Vm.CanvasVm.Objects.Remove(_currentDrawObj);
            
            _currentDrawObj = null;
            Vm.SetToolCommand.Execute("select");
        }
    }
}
