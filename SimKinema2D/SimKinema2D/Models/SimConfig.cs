using System.Collections.Generic;

namespace SimKinema2D.Models;

public class SimConfig
{
    public int Version { get; set; } = 1;
    public string SavedAt { get; set; } = string.Empty;
    public List<SimObject> Objects { get; set; } = new();
}
