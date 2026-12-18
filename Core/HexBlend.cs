using System.Numerics;

namespace AnimalRPG.Core;

public static class HexBlend
{
    public static Vector2 Corner(int index)
    {
        var angle = -MathF.PI / 2 + index * MathF.PI / 3;
        return new Vector2(MathF.Cos(angle), MathF.Sin(angle));
    }

    public static Vector2 Project(Vector2 point)
    {
        if (!float.IsFinite(point.X) || !float.IsFinite(point.Y)) throw new ArgumentException("Invalid blend point.");
        var inside = true;
        var best = Vector2.Zero;
        var distance = float.PositiveInfinity;
        for (var i = 0; i < 6; i++)
        {
            var a = Corner(i); var b = Corner((i + 1) % 6); var edge = b - a;
            if (Cross(edge, point - a) < -.000001f) inside = false;
            var nearest = a + edge * Math.Clamp(Vector2.Dot(point - a, edge) / edge.LengthSquared(), 0, 1);
            var d = Vector2.DistanceSquared(point, nearest);
            if (d < distance) { distance = d; best = nearest; }
        }
        return inside ? point : best;
    }

    // Continuous non-negative mean-value coordinates. Corners and edges are exact.
    public static float[] Weights(Vector2 point)
    {
        point = Project(point);
        var rays = Enumerable.Range(0, 6).Select(i => Corner(i) - point).ToArray();
        var lengths = rays.Select(v => (double)v.Length()).ToArray();
        var result = new float[6];
        for (var i = 0; i < 6; i++)
        {
            if (lengths[i] < .00001) { result[i] = 1; return result; }
            var next = (i + 1) % 6;
            if (Math.Abs(Cross(rays[i], rays[next])) < .00001 && Vector2.Dot(rays[i], rays[next]) < 0)
            {
                result[i] = (float)(lengths[next] / (lengths[i] + lengths[next]));
                result[next] = 1 - result[i]; return result;
            }
        }
        var halfAngles = new double[6];
        for (var i = 0; i < 6; i++)
        {
            var next = (i + 1) % 6;
            halfAngles[i] = Math.Max(0, Cross(rays[i], rays[next])) /
                Math.Max(1e-12, lengths[i] * lengths[next] + Vector2.Dot(rays[i], rays[next]));
        }
        var values = Enumerable.Range(0, 6).Select(i => (halfAngles[(i + 5) % 6] + halfAngles[i]) / lengths[i]).ToArray();
        var sum = values.Sum();
        for (var i = 0; i < 6; i++) result[i] = (float)(values[i] / sum);
        return result;
    }

    public static int[] Percentages(Vector2 point)
    {
        var weights = Weights(point);
        var values = weights.Select(w => (int)MathF.Floor(w * 100)).ToArray();
        foreach (var i in Enumerable.Range(0, 6).OrderByDescending(i => weights[i] * 100 - values[i]).Take(100 - values.Sum())) values[i]++;
        return values;
    }

    private static float Cross(Vector2 a, Vector2 b) => a.X * b.Y - a.Y * b.X;
}
