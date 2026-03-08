using SimKinema2D.Models;
using SimKinema2D.ViewModels;
using System;
using System.Windows;
using System.Windows.Input;

namespace SimKinema2D;

public partial class MainWindow : Window
{
    private MainViewModel Vm => (MainViewModel)DataContext;
    
    private Point _drawStart;
    private SimObjectViewModel? _currentDrawObj;

    public MainWindow()
    {
        InitializeComponent();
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
