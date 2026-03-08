using CommunityToolkit.Mvvm.ComponentModel;
using SimKinema2D.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace SimKinema2D.ViewModels;

public partial class SimObjectViewModel : ObservableObject
{
    private readonly SimObject _model;

    [ObservableProperty]
    private bool _isSelected;

    public SimObject Model => _model;

    public SimObjectViewModel(SimObject model)
    {
        _model = model;
    }

    public string Id
    {
        get => _model.Id;
        set { SetProperty(_model.Id, value, _model, (m, v) => m.Id = v); }
    }

    public string Name
    {
        get => _model.Name;
        set { SetProperty(_model.Name, value, _model, (m, v) => m.Name = v); OnPropertyChanged(nameof(DisplayName)); }
    }

    public string DisplayName => $"{Name} [{Id}]";

    public ObjectType Type
    {
        get => _model.Type;
        set { SetProperty(_model.Type, value, _model, (m, v) => m.Type = v); }
    }

    public string? ParentId
    {
        get => _model.ParentId;
        set { SetProperty(_model.ParentId, value, _model, (m, v) => m.ParentId = v); }
    }

    public string Function
    {
        get => _model.Function;
        set { SetProperty(_model.Function, value, _model, (m, v) => m.Function = v); }
    }

    public AxisType AxisType
    {
        get => _model.AxisType;
        set { SetProperty(_model.AxisType, value, _model, (m, v) => m.AxisType = v); }
    }

    public double? PivotX
    {
        get => _model.PivotX;
        set { SetProperty(_model.PivotX, value, _model, (m, v) => m.PivotX = v); }
    }
    public double? PivotY
    {
        get => _model.PivotY;
        set { SetProperty(_model.PivotY, value, _model, (m, v) => m.PivotY = v); }
    }

    public double OrigX
    {
        get => _model.OrigX;
        set { SetProperty(_model.OrigX, value, _model, (m, v) => m.OrigX = v); }
    }
    public double OrigY
    {
        get => _model.OrigY;
        set { SetProperty(_model.OrigY, value, _model, (m, v) => m.OrigY = v); }
    }

    public double Width
    {
        get => _model.Width;
        set { SetProperty(_model.Width, value, _model, (m, v) => m.Width = v); }
    }
    public double Height
    {
        get => _model.Height;
        set { SetProperty(_model.Height, value, _model, (m, v) => m.Height = v); }
    }
    public double Radius
    {
        get => _model.Radius;
        set { SetProperty(_model.Radius, value, _model, (m, v) => m.Radius = v); }
    }

    public string FillHex
    {
        get => _model.FillHex;
        set { SetProperty(_model.FillHex, value, _model, (m, v) => m.FillHex = v); }
    }
    public string StrokeHex
    {
        get => _model.StrokeHex;
        set { SetProperty(_model.StrokeHex, value, _model, (m, v) => m.StrokeHex = v); }
    }
}
