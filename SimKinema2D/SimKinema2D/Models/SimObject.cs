using System.Collections.Generic;

namespace SimKinema2D.Models;

public class SimObject
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ObjectType Type { get; set; } = ObjectType.Rectangle;
    public string? ParentId { get; set; }
    
    public AxisType AxisType { get; set; } = AxisType.LinearX;
    public string Function { get; set; } = "50 * sin(t)";
    
    public string FillHex { get; set; } = "#1a4e8c";
    public string StrokeHex { get; set; } = "#58a6ff";
    public double StrokeWidth { get; set; } = 2.0;

    public double? PivotX { get; set; }
    public double? PivotY { get; set; }

    // Position & dimensions at t=0
    public double OrigX { get; set; }
    public double OrigY { get; set; }
    public double Width { get; set; } = 100;
    public double Height { get; set; } = 40;
    public double Radius { get; set; } = 40;
    
    public List<double> OrigPoints { get; set; } = new();
}
