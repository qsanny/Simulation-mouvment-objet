using SimKinema2D.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SimKinema2D.Services;

public class DeltaTransform
{
    public double Dx { get; set; }
    public double Dy { get; set; }
    public double Angle { get; set; }
    public double PivotX { get; set; }
    public double PivotY { get; set; }
}

public interface IKinematicTransformer
{
    Point2D TransformPointThrough(double x, double y, SimObject desc, double t, IEnumerable<SimObject> allObjects);
    double GetTotalRotation(SimObject desc, double t, IEnumerable<SimObject> allObjects);
    Point2D GetPivotAbs(SimObject desc);
}

public class KinematicTransformer : IKinematicTransformer
{
    private readonly IFunctionEvaluator _evaluator;

    public KinematicTransformer(IFunctionEvaluator evaluator)
    {
        _evaluator = evaluator;
    }

    public Point2D GetPivotAbs(SimObject desc)
    {
        if (desc.PivotX.HasValue && desc.PivotY.HasValue)
            return new Point2D(desc.PivotX.Value, desc.PivotY.Value);

        if (desc.Type == ObjectType.Rectangle)
            return new Point2D(desc.OrigX + desc.Width / 2, desc.OrigY + desc.Height / 2);

        if (desc.Type == ObjectType.Circle)
            return new Point2D(desc.OrigX, desc.OrigY);

        // Polygon centroid
        if (desc.OrigPoints == null || desc.OrigPoints.Count < 2)
            return new Point2D(0, 0);

        double sx = 0, sy = 0;
        int n = desc.OrigPoints.Count / 2;
        if (n == 0) return new Point2D(0, 0);

        for (int i = 0; i < desc.OrigPoints.Count; i += 2)
        {
            sx += desc.OrigPoints[i];
            sy += desc.OrigPoints[i + 1];
        }
        return new Point2D(sx / n, sy / n);
    }

    private DeltaTransform GetOwnDelta(SimObject desc, double t)
    {
        double val = _evaluator.Evaluate(desc.Function, t);
        var pivot = GetPivotAbs(desc);

        return desc.AxisType switch
        {
            AxisType.LinearX => new DeltaTransform { Dx = val, Dy = 0, Angle = 0, PivotX = pivot.X, PivotY = pivot.Y },
            AxisType.LinearY => new DeltaTransform { Dx = 0, Dy = val, Angle = 0, PivotX = pivot.X, PivotY = pivot.Y },
            AxisType.Rotation => new DeltaTransform { Dx = 0, Dy = 0, Angle = val, PivotX = pivot.X, PivotY = pivot.Y },
            _ => new DeltaTransform { Dx = 0, Dy = 0, Angle = 0, PivotX = pivot.X, PivotY = pivot.Y }
        };
    }

    private Point2D ApplyDeltaToPoint(double x, double y, DeltaTransform d)
    {
        double rx = x, ry = y;
        if (d.Angle != 0)
        {
            double c = Math.Cos(d.Angle);
            double s = Math.Sin(d.Angle);
            double ex = rx - d.PivotX;
            double ey = ry - d.PivotY;
            rx = d.PivotX + ex * c - ey * s;
            ry = d.PivotY + ex * s + ey * c;
        }
        return new Point2D(rx + d.Dx, ry + d.Dy);
    }

    public Point2D TransformPointThrough(double x, double y, SimObject desc, double t, IEnumerable<SimObject> allObjects)
    {
        var p = new Point2D(x, y);
        var cur = desc;

        while (cur != null)
        {
            p = ApplyDeltaToPoint(p.X, p.Y, GetOwnDelta(cur, t));
            cur = cur.ParentId != null ? allObjects.FirstOrDefault(o => o.Id == cur.ParentId) : null;
        }

        return p;
    }

    public double GetTotalRotation(SimObject desc, double t, IEnumerable<SimObject> allObjects)
    {
        double angle = 0;
        var cur = desc;

        while (cur != null)
        {
            if (cur.AxisType == AxisType.Rotation)
                angle += _evaluator.Evaluate(cur.Function, t);
            cur = cur.ParentId != null ? allObjects.FirstOrDefault(o => o.Id == cur.ParentId) : null;
        }

        return angle;
    }
}
