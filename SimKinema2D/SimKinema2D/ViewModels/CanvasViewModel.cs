using CommunityToolkit.Mvvm.ComponentModel;
using SimKinema2D.Models;
using System.Collections.ObjectModel;
using System.Windows.Media;

namespace SimKinema2D.ViewModels;

public partial class CanvasViewModel : ObservableObject
{
    // Items representing shapes in Edit Mode on the WPF Canvas
    [ObservableProperty]
    private ObservableCollection<SimObjectViewModel> _objects = new();

    // OxyPlot PlotModel for Simulation mode (annotations only)
    [ObservableProperty]
    private OxyPlot.PlotModel _simPlotModel = new OxyPlot.PlotModel { Title = "Simulation" };
}
