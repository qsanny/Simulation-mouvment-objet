namespace SimKinema2D.Models;

/// <summary>Type of kinematic axis / motion applied by the object's f(t) function.</summary>
public enum AxisType
{
    /// <summary>Horizontal translation.</summary>
    LinearX,

    /// <summary>Vertical translation.</summary>
    LinearY,

    /// <summary>Rotation around the pivot point (radians).</summary>
    Rotation
}
