using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OxyPlot;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using SimKinema2D.Models;
using SimKinema2D.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace SimKinema2D.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IConfigService _configService;
    private readonly IKinematicTransformer _transformer;
    private readonly IWebViewInteropService _interopService;
    private readonly DispatcherTimer _simTimer;
    private readonly Stopwatch _stopwatch = new();
    
    private double _lastTime;

    public CanvasViewModel CanvasVm { get; } = new();

    [ObservableProperty] private bool _isEditMode = true;
    partial void OnIsEditModeChanged(bool value)
    {
        OnPropertyChanged(nameof(IsActiveWeb));
        OnPropertyChanged(nameof(IsActiveOxy));
    }

    public bool IsActiveWeb => !IsEditMode && UseWebSimulation;
    public bool IsActiveOxy => !IsEditMode && !UseWebSimulation;

    [ObservableProperty] private string _selectedTool = "select"; // 'select', 'rect', 'circle', 'poly'

    private SimObjectViewModel? _selectedObject;
    public SimObjectViewModel? SelectedObject
    {
        get => _selectedObject;
        set
        {
            if (_selectedObject != null)
                _selectedObject.PropertyChanged -= SelectedObject_PropertyChanged;

            SetProperty(ref _selectedObject, value);

            if (_selectedObject != null)
                _selectedObject.PropertyChanged += SelectedObject_PropertyChanged;
        }
    }
    
    [ObservableProperty] private bool _isPlaying;
    [ObservableProperty] private double _timeT;
    partial void OnTimeTChanged(double value)
    {
        if (!IsEditMode) UpdateAnnotations(value);
    }

    [ObservableProperty] private int _stressTestCount = 100;

    [ObservableProperty] private double _speed = 1.0;

    public ObservableCollection<double> AvailableSpeeds { get; } = new() { 0.5, 1.0, 2.0, 5.0 };

    [ObservableProperty]
    private bool _useWebSimulation = false;

    partial void OnUseWebSimulationChanged(bool value)
    {
        OnPropertyChanged(nameof(IsActiveWeb));
        OnPropertyChanged(nameof(IsActiveOxy));
        
        if (value && !IsEditMode)
        {
            _interopService.SendInitializeScene(CanvasVm.Objects.Select(o => o.Model));
        }
    }

    public MainViewModel(IConfigService configService, IKinematicTransformer transformer, IWebViewInteropService interopService)
    {
        _configService = configService;
        _transformer = transformer;
        _interopService = interopService;
        
        _interopService.MessageReceived += InteropService_MessageReceived;

        _simTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) }; // ~60fps
        _simTimer.Tick += OnSimTick;

        SetupOxyPlot();
        
        // Demo rect
        AddDemoObject();
    }

    private void SetupOxyPlot()
    {
        var pm = CanvasVm.SimPlotModel;
        pm.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.Dot });
        pm.Axes.Add(new LinearAxis { Position = AxisPosition.Left, MajorGridlineStyle = LineStyle.Solid, MinorGridlineStyle = LineStyle.Dot });
    }

    private bool _isUpdatingFromWeb = false;

    private void InteropService_MessageReceived(object? sender, string messageJson)
    {
        try
        {
            var msg = System.Text.Json.JsonSerializer.Deserialize<InteropMessage>(messageJson);
            if (msg?.Type == "WebUpdateFunction")
            {
                var data = System.Text.Json.JsonSerializer.Deserialize<UpdateFunctionData>(msg.Data);
                if (data != null && SelectedObject != null && SelectedObject.Id == data.ObjectId)
                {
                    _isUpdatingFromWeb = true;
                    SelectedObject.Function = data.NewFunction;
                    _isUpdatingFromWeb = false;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[MainViewModel Interop Error] {ex.Message}");
        }
    }

    private void SelectedObject_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SimObjectViewModel.Function) && SelectedObject != null)
        {
            if (!_isUpdatingFromWeb)
            {
                // Send update to Web Simulation
                _interopService.SendUpdateFunction(SelectedObject.Id, SelectedObject.Function);
            }
        }
    }

    private void AddDemoObject()
    {
        var demo = new SimObject
        {
            Id = "obj_1", Name = "Rail principal", Type = ObjectType.Rectangle,
            OrigX = 325, OrigY = 280, Width = 150, Height = 40,
            AxisType = AxisType.LinearX, Function = "50 * sin(t)"
        };
        CanvasVm.Objects.Add(new SimObjectViewModel(demo));
    }

    [RelayCommand]
    private void OpenWebSimulation()
    {
        var win = new WebSimulationWindow(_interopService);
        win.Show();
    }

    [RelayCommand]
    private void GenerateStressTestObjects()
    {
        ClearAll();
        
        var rand = new Random();
        string[] funcs = { "50 * sin(t*{0})", "30 * cos(t+{0})", "100 * sin(t)", "20 * t", "40 * sin(t) * cos(t)" };
        
        for (int i = 0; i < StressTestCount; i++)
        {
            bool isRect = rand.NextDouble() > 0.5;
            var obj = new SimObject
            {
                Id = $"obj_{i+1}",
                Name = $"StressObj {i+1}",
                Type = isRect ? ObjectType.Rectangle : ObjectType.Circle,
                OrigX = rand.Next(50, 800),
                OrigY = rand.Next(50, 500),
                Width = isRect ? rand.Next(10, 50) : 0,
                Height = isRect ? rand.Next(10, 50) : 0,
                Radius = isRect ? 0 : rand.Next(10, 30),
                AxisType = rand.NextDouble() > 0.5 ? AxisType.LinearX : AxisType.LinearY,
                Function = string.Format(funcs[rand.Next(funcs.Length)], rand.Next(1, 5)),
                FillHex = $"#{rand.Next(0x1000000):X6}",
                StrokeHex = $"#{rand.Next(0x1000000):X6}",
                StrokeWidth = 1
            };
            CanvasVm.Objects.Add(new SimObjectViewModel(obj));
        }

        if (UseWebSimulation && !IsEditMode)
        {
            _interopService.SendInitializeScene(CanvasVm.Objects.Select(o => o.Model));
        }
    }

    [RelayCommand]
    private void ToggleMode()
    {
        IsEditMode = !IsEditMode;
        if (IsEditMode)
        {
            StopSimulation();
            CanvasVm.SimPlotModel.Annotations.Clear();
            CanvasVm.SimPlotModel.InvalidatePlot(true);
            TimeT = 0;
        }
        else
        {
            SelectedObject = null;
            BuildOxyPlotAnnotations();
            
            if (UseWebSimulation)
            {
                _interopService.SendInitializeScene(CanvasVm.Objects.Select(o => o.Model));
            }
        }
    }

    [RelayCommand]
    private void ClearAll()
    {
        StopSimulation();
        CanvasVm.Objects.Clear();
        SelectedObject = null;
        TimeT = 0;
    }

    [RelayCommand]
    private void ToggleWebSimulation()
    {
        UseWebSimulation = !UseWebSimulation;
    }

    [RelayCommand]
    private void SetTool(string toolName)
    {
        SelectedTool = toolName;
    }

    [RelayCommand]
    private void TogglePlay()
    {
        if (IsPlaying) PauseSimulation();
        else StartSimulation();
    }

    [RelayCommand]
    private void StopCommand()
    {
        StopSimulation();
        TimeT = 0;
        if (!IsEditMode) UpdateAnnotations(0);
    }

    private void StartSimulation()
    {
        if (IsEditMode) return;
        IsPlaying = true;
        _lastTime = _stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Start();
        _simTimer.Start();
    }

    private void PauseSimulation()
    {
        IsPlaying = false;
        _simTimer.Stop();
        _stopwatch.Stop();
    }

    private void StopSimulation()
    {
        PauseSimulation();
        _stopwatch.Reset();
    }

    private void OnSimTick(object? sender, EventArgs e)
    {
        double current = _stopwatch.Elapsed.TotalSeconds;
        double dt = current - _lastTime;
        _lastTime = current;

        double nextTime = TimeT + (dt * Speed);
        if (nextTime > 100) nextTime = 0; // loop slider max

        TimeT = nextTime;
    }

    private void BuildOxyPlotAnnotations()
    {
        var pm = CanvasVm.SimPlotModel;
        pm.Annotations.Clear();

        foreach (var objVm in CanvasVm.Objects)
        {
            Annotation ann = null!;
            if (objVm.Type == ObjectType.Rectangle)
            {
                ann = new RectangleAnnotation
                {
                    Tag = objVm.Id,
                    Fill = OxyColor.Parse(objVm.FillHex),
                    Stroke = OxyColor.Parse(objVm.StrokeHex),
                    StrokeThickness = objVm.Model.StrokeWidth,
                    MinimumX = objVm.OrigX, MaximumX = objVm.OrigX + objVm.Width,
                    MinimumY = objVm.OrigY, MaximumY = objVm.OrigY + objVm.Height
                };
            }
            else if (objVm.Type == ObjectType.Circle)
            {
                ann = new EllipseAnnotation
                {
                    Tag = objVm.Id,
                    Fill = OxyColor.Parse(objVm.FillHex),
                    Stroke = OxyColor.Parse(objVm.StrokeHex),
                    StrokeThickness = objVm.Model.StrokeWidth,
                    X = objVm.OrigX, Y = objVm.OrigY,
                    Width = objVm.Radius * 2, Height = objVm.Radius * 2
                };
            }
            // Polygon omitted for brevity, logic follows Ellipse.

            if (ann != null) pm.Annotations.Add(ann);
        }
        UpdateAnnotations(0);
    }

    private void UpdateAnnotations(double t)
    {
        var allModels = CanvasVm.Objects.Select(o => o.Model).ToList();

        foreach (var objVm in CanvasVm.Objects)
        {
            var ann = CanvasVm.SimPlotModel.Annotations.FirstOrDefault(a => a.Tag as string == objVm.Id);
            if (ann == null) continue;

            if (ann is RectangleAnnotation ra)
            {
                var cx = objVm.OrigX + objVm.Width / 2;
                var cy = objVm.OrigY + objVm.Height / 2;
                var nc = _transformer.TransformPointThrough(cx, cy, objVm.Model, t, allModels);
                
                ra.MinimumX = nc.X - objVm.Width / 2;
                ra.MaximumX = nc.X + objVm.Width / 2;
                ra.MinimumY = nc.Y - objVm.Height / 2;
                ra.MaximumY = nc.Y + objVm.Height / 2;
                
                Console.WriteLine($"[UpdateAnnotations] t={t:F2}, ra.Key={objVm.Id}, X={nc.X}, Y={nc.Y}");
                
                // Oxyplot primitive annotations lack exact center rotation, 
                // but position translation is fully supported.
            }
            else if (ann is EllipseAnnotation ea)
            {
                var nc = _transformer.TransformPointThrough(objVm.OrigX, objVm.OrigY, objVm.Model, t, allModels);
                ea.X = nc.X;
                ea.Y = nc.Y;
                Console.WriteLine($"[UpdateAnnotations] t={t:F2}, ea.Key={objVm.Id}, X={nc.X}, Y={nc.Y}");
            }
        }
        CanvasVm.SimPlotModel.InvalidatePlot(true);
    }
}
