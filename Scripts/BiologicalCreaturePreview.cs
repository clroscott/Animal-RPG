using AnimalRPG.Core;
using Godot;

namespace AnimalRPG;

// Original procedural concept rendering. Biology remains independent of this
// replaceable drawing implementation. Regional placement is a prototype rule.
public partial class BiologicalCreaturePreview : Control
{
    public Character Character { get; set; } = new();
    private static readonly Color Ink = new("152229");
    private float[] _cover = [];
    private Color _base;

    public override void _Ready() { MouseFilter = MouseFilterEnum.Ignore; Resized += QueueRedraw; }

    public override void _Draw()
    {
        var biology = Character.Biology ?? BiologyProfile.FromLegacy(Character);
        _cover = biology.Mix("covering");
        var frame = biology.Mix("frame"); var face = biology.Mix("face"); var ears = biology.Mix("ears");
        var arms = biology.Mix("forelimbs"); var feet = biology.Mix("feet"); var tail = biology.Mix("tail");
        var senses = biology.Mix("senses"); var defenses = biology.Mix("defenses");
        _base = Color.FromHsv(Character.Hue, .30f, .67f).Lerp(new Color("d3c7a8"), _cover[1] * .45f);
        var light = _base.Lightened(.28f); var shadow = _base.Darkened(.25f);
        var scale = Math.Min(Size.X / 390, Size.Y / 500);
        DrawSetTransform(new Vector2(Size.X / 2 - 5 * scale, Size.Y / 2 + 12 * scale), 0, Vector2.One * scale);
        Ellipse(new Vector2(0, -17), new Vector2(170, 205), new Color("1a3037"));
        DrawArc(new Vector2(0, -16), 174, -.5f, 3.9f, 90, new Color("415456", .5f), 1, true);
        Ellipse(new Vector2(0, 190), new Vector2(110, 16), new Color("0d1b21", .65f));
        Ellipse(new Vector2(0, 190), new Vector2(75, 9), new Color("0a151b", .6f));

        var broad = frame[2] + frame[3] * 1.7f;
        var width = 39 + broad * 28 - frame[0] * 9 + defenses[3] * 7;
        var bodyLength = frame[4] * 22;
        var legLength = 72 + frame[5] * 24 - frame[1] * 10 + feet[5] * 18;
        var hips = 65 + bodyLength;
        var ground = hips + legLength + 20;
        DrawSetTransform(new Vector2(Size.X / 2 - 5 * scale, Size.Y / 2 + (202 - ground) * scale), 0, Vector2.One * scale);

        // Tail is a separate masked surface; no covering is permanently assigned
        // to one body region. Anatomy modifies silhouette, the covering mix patterns it.
        var tailLength = 1 - tail[5] * .8f;
        // Keep both contour sides ordered around the bend for every frame length.
        // Absolute-height control points could cross on long-bodied creatures.
        var tip = new Vector2(133 + tail[1] * 22, hips - 69 - tail[4] * 24);
        var tailShape = Path(new(25, hips - 15),
            (new(77, hips + 5), new(tip.X - 18, hips - 9), tip),
            (tip + new Vector2(24 + tail[0] * 12, 12), new(tip.X + 14, hips + 39), new(60, hips + 32)),
            (new(37, hips + 26), new(24, hips + 5), new(25, hips - 15)));
        var tailRoot = new Vector2(25, hips - 15);
        tailShape = tailShape.Select(p => tailRoot + (p - tailRoot) * tailLength).ToArray();
        Surface(tailShape, shadow, 1);
        if (tail[2] > .2f || tail[3] > .2f)
        {
            var colour = tail[2] > tail[3] ? light : _base.Darkened(.15f);
            for (var i = 0; i < 4; i++)
                Shape(colour, new(114, 34), new(133 + i * 8, -8 + i * 10), new(144, 48 + i * 6));
        }

        for (var side = -1; side <= 1; side += 2)
        {
            Vector2 P(float x, float y) => new(side * x, y);
            var leg = Path(P(7, hips - 20),
                (P(width - 3, hips - 26), P(40, hips + 24), P(33, hips + legLength - 7)),
                (P(45, ground - 6), P(48, ground + 3), P(23, ground + 2)),
                (P(11, hips + legLength + 1), P(13, hips + 22), P(7, hips - 20)));
            Surface(leg, side == -1 ? shadow : _base, 2 + side);
            var footWidth = 18 + feet[3] * 15 + feet[4] * 11;
            if (feet[2] > .3f)
            {
                Shape(new Color("3e4341"), P(12, ground - 13), P(42, ground - 13), P(47, ground + 3), P(9, ground + 3));
                DrawLine(P(28, ground - 10), P(27, ground + 3), Ink, 2, true);
            }
            else
            {
                Surface(EllipsePoints(P(28, ground - 4), new Vector2(footWidth, 11)), light, 4 + side);
                for (var toe = 0; toe < 3; toe++)
                {
                    var x = 17 + toe * (footWidth / 2);
                    DrawLine(P(x, ground - 1), P(x + 2, ground + 5 + feet[1] * 7), new Color("ded8bd"), 3, true);
                }
            }
        }

        var wing = Math.Clamp(arms[1] + arms[2], 0, 1);
        var handX = Math.Max(72, width + 28) + arms[5] * 17 + arms[2] * 10;
        for (var side = -1; side <= 1; side += 2)
        {
            Vector2 P(float x, float y) => new(side * x, y);
            if (wing > .06f)
            {
                var feathering = _cover[1] + _cover[4] * .3f;
                var wingShape = Path(P(width - 5, -42),
                    (P(width + 45 + arms[1] * 12, -6), P(width + 52, 40), P(width + 35, 74 + wing * 30 + arms[2] * 35)),
                    (P(75, 61), P(48, 64 + wing * 21), P(width - 9, 21)),
                    (P(width - 16, -8), P(width - 13, -24), P(width - 5, -42)));
                Surface(wingShape, shadow.Lightened(.12f), 10 + side);
                if (feathering > .15f)
                {
                    for (var i = 0; i < 6; i++)
                    {
                        var x = width + i * 8;
                        var y = -21 + i * 9;
                        var end = new Vector2(side * (x + 5), y + 25 + wing * 48 + arms[2] * 25);
                        var feather = Path(P(x - 8, y), (P(x + 13, y + 9), end + P(8, -8), end), (end + P(-10, -5), P(x - 14, y + 9), P(x - 8, y)));
                        Shape(i % 2 == 0 ? light.Darkened(.1f) : _base, feather);
                    }
                }
                else
                    for (var rib = 0; rib < 3; rib++) DrawLine(P(handX - 3, 25), P(width + rib * 22, 60 + wing * 31), light.Darkened(.18f), 1.5f, true);
            }
            if (arms[3] > .15f)
                Surface(Path(P(width + 4, -21), (P(handX + 18, -3), P(handX + 31, 33), P(handX + 14, 56)),
                    (P(handX - 4, 30), P(width + 8, 7), P(width + 4, -21))), shadow, 14 + side);
            var arm = Path(P(width - 3, -47),
                (P(width + 25, -43), P(handX + 9, 5), P(handX + 7, 40)),
                (P(handX - 6, 52), P(handX - 17, 36), P(handX - 18, 20)),
                (P(width - 3, -4), P(width - 18, -24), P(width - 3, -47)));
            Surface(arm, side == -1 ? shadow : _base, 15 + side);
            Surface(EllipsePoints(P(handX - 2, 44), new Vector2(11 + arms[4] * 5, 14)), light, 18 + side);
            for (var finger = 0; finger < 2; finger++)
            {
                DrawLine(P(handX - 8, 41 + finger * 5), P(handX + 4, 45 + finger * 5), shadow, 1, true);
                if (defenses[0] > .25f) DrawLine(P(handX + 3, 44 + finger * 5), P(handX + 4, 49 + finger * 5), new Color("dfd7b7"), 2, true);
            }
        }

        var torso = Path(new(-width + 5, -52),
            (new(-width - 10, -14), new(-width - 4, hips + 4), new(-width + 12, hips + 13)),
            (new(-14, hips + 22), new(26, hips + 20), new(width - 10, hips + 12)),
            (new(width + 8, 26), new(width + 4, -23), new(width - 5, -52)),
            (new(15, -65), new(-17, -66), new(-width + 5, -52)));
        Surface(torso, _base, 21);
        // A simple open travelling vest keeps the covering and anatomy visible.
        Shape(new Color("344c50"), Path(new(-width + 7, -49), (new(-18, -54), new(-18, -12), new(-15, 38)),
            (new(-16, 50), new(-30, 60), new(-width + 3, 52)), (new(-width - 4, 15), new(-width - 1, -26), new(-width + 7, -49))));
        Shape(new Color("3f5959"), Path(new(width - 7, -49), (new(20, -54), new(17, -12), new(17, 38)),
            (new(19, 49), new(32, 61), new(width - 3, 52)), (new(width + 3, 14), new(width, -25), new(width - 7, -49))));
        DrawLine(new Vector2(-width + 5, 46), new Vector2(width - 5, 46), new Color("8f6e4d"), 8, true);
        Ellipse(new Vector2(7, 46), new Vector2(8, 6), new Color("d8bd79"));
        DrawLine(new Vector2(-22, -43), new Vector2(-18, 27), new Color("82918a", .6f), 1.2f, true);

        var headWidth = 32 + face[3] * 12 + frame[2] * 5 + face[5] * 7;
        for (var side = -1; side <= 1; side += 2)
        {
            Vector2 P(float x, float y) => new(side * x, y);
            if (ears[0] + ears[2] > .17f)
            {
                var length = 30 + ears[2] * 42 + senses[1] * 10;
                var ear = Path(P(16, -117), (P(23, -143), P(37, -147 - length), P(42, -135 - length)), (P(51, -133), P(46, -116), P(30, -104)));
                Surface(ear, _base, 24 + side);
                Shape(shadow, P(25, -121), P(39, -141 - length * .6f), P(39, -115));
            }
            if (ears[1] > .17f) { Surface(EllipsePoints(P(headWidth, -121), new Vector2(16, 18)), _base, 27 + side); Ellipse(P(headWidth + 1, -121), new Vector2(9, 10), shadow); }
            if (ears[4] > .17f) Shape(shadow, P(26, -114), P(58, -140), P(48, -108), P(60, -94), P(32, -87));
        }
        if (ears[3] > .15f)
            for (var i = 0; i < 5; i++) Shape(light, new(-23 + i * 10, -125), new(-28 + i * 12, -161 - i % 2 * 14), new(-6 + i * 10, -127));
        Surface(EllipsePoints(new Vector2(0, -97), new Vector2(headWidth, 44)), _base, 30);
        var muzzleWidth = 23 + face[0] * 5 + face[4] * 15 - face[1] * 7 - face[5] * 10;
        Surface(EllipsePoints(new Vector2(6 + face[4] * 9, -76), new Vector2(muzzleWidth, 19)), light, 31);
        if (face[2] > .25f)
            Shape(new Color("c7aa72"), Path(new(-8, -84), (new(14, -94), new(43, -84), new(40, -76)), (new(30, -62), new(9, -62), new(-8, -76))));
        else { Ellipse(new Vector2(13 + face[4] * 11, -80), new Vector2(8 + senses[2] * 5, 5 + senses[2] * 2), Ink); DrawLine(new Vector2(13, -75), new Vector2(10, -68), shadow, 1.5f, true); }
        var eyeSize = 5 + senses[0] * 1.4f + senses[3] * 2;
        for (var side = -1; side <= 1; side += 2)
        {
            Ellipse(new Vector2(side * 17, -101), new Vector2(10, 7), Ink);
            Ellipse(new Vector2(side * 16 + 1, -101), new Vector2(eyeSize, 5.5f), new Color("cfbf7a").Lerp(new Color("9fcdb4"), senses[3]));
            DrawLine(new Vector2(side * 17 + 1, -105), new Vector2(side * 17 + 1, -98), Ink, 2, true);
            DrawCircle(new Vector2(side * 17 + 3, -104), 1.6f, new Color("f5edcd"));
            DrawLine(new Vector2(side * 25, -113), new Vector2(side * 10, -115), shadow, 3, true);
            if (defenses[1] > .15f)
                Shape(new Color("d9d0ad"), Path(new(side * 21, -128), (new(side * 38, -135), new(side * 45, -154), new(side * 35, -176)), (new(side * 33, -153), new(side * 26, -144), new(side * 19, -141))));
            if (defenses[2] > .2f) Shape(new Color("e3d9b7"), new(side * 19, -64), new(side * 31, -88), new(side * 28, -60));
            if (defenses[4] > .3f) Shape(new Color("e3d9b7"), new(side * 13, -63), new(side * 11, -54), new(side * 17, -64));
            if (senses[4] > .25f)
                for (var whisker = 0; whisker < 3; whisker++) DrawLine(new Vector2(side * 23, -72 + whisker * 3), new Vector2(side * 49, -81 + whisker * 9), light, 1, true);
            if (senses[5] > .25f)
                for (var fold = 0; fold < 3; fold++) DrawArc(new Vector2(side * 26, -108), 10 + fold * 3, -.5f, 1.2f, 10, shadow, 1, true);
        }
        // Every forelimb shape retains a grip. This weapon is a presentation prop.
        DrawLine(new Vector2(handX, 18), new Vector2(handX + 5, ground + 11), new Color("947450"), 5, true);
        DrawLine(new Vector2(handX - 7, 12), new Vector2(handX + 7, 12), new Color("d0b27a"), 3, true);
        Shape(new Color("9db3b3"), new(handX - 8, 11), new(handX, -27), new(handX + 9, 11), new(handX, 20));
        Ellipse(new Vector2(handX - 2, 44), new Vector2(8, 10), light);
        DrawSetTransform(Vector2.Zero);
    }

    private void Surface(Vector2[] shape, Color color, int region)
    {
        Shape(color, shape);
        var random = new Random(unchecked(Character.AppearanceSeed + region * 397));
        var min = new Vector2(shape.Min(p => p.X), shape.Min(p => p.Y)); var max = new Vector2(shape.Max(p => p.X), shape.Max(p => p.Y));
        for (var y = min.Y + 7; y < max.Y - 3; y += 13)
            for (var x = min.X + 6; x < max.X - 3; x += 13)
            {
                var p = new Vector2(x + random.NextSingle() * 4, y + random.NextSingle() * 4);
                if (!Geometry2D.IsPointInPolygon(p, shape)) continue;
                var sample = random.NextSingle(); var material = 0;
                while (material < 5 && sample > _cover[material]) { sample -= _cover[material]; material++; }
                var mark = color.Lightened(.23f); mark.A = .5f;
                switch (material)
                {
                    case 0: DrawLine(p - new Vector2(2, 3), p + new Vector2(1, 3), mark, 1, true); break;
                    case 1: DrawColoredPolygon([p - new Vector2(3, 4), p + new Vector2(3, -2), p + new Vector2(0, 5)], new Color(mark, .35f)); break;
                    case 2: DrawArc(p, 3.5f, 0, MathF.PI, 9, mark, 1, true); break;
                    case 3: DrawCircle(p, 1.5f, new Color(mark, .15f)); break;
                    case 4: DrawLine(p, p + new Vector2(-3, -6), mark, 1.5f, true); break;
                    case 5: DrawPolyline([p + new Vector2(-4, -2), p + new Vector2(0, -5), p + new Vector2(4, -2), p + new Vector2(3, 3)], mark, 1.2f, true); break;
                }
            }
    }

    private void Shape(Color color, params Vector2[] points) { DrawColoredPolygon(points, color); DrawPolyline([.. points, points[0]], Ink, 2, true); }
    private void Ellipse(Vector2 centre, Vector2 radius, Color color) => DrawColoredPolygon(EllipsePoints(centre, radius), color);
    private static Vector2[] EllipsePoints(Vector2 centre, Vector2 radius) => Enumerable.Range(0, 48).Select(i => centre + new Vector2(Mathf.Cos(i * Mathf.Tau / 48), Mathf.Sin(i * Mathf.Tau / 48)) * radius).ToArray();
    private static Vector2[] Path(Vector2 start, params (Vector2 A, Vector2 B, Vector2 End)[] curves)
    {
        var points = new List<Vector2> { start };
        foreach (var curve in curves)
        {
            for (var i = 1; i <= 10; i++)
            {
                var t = i / 10f; var s = 1 - t;
                points.Add(s * s * s * start + 3 * s * s * t * curve.A + 3 * s * t * t * curve.B + t * t * t * curve.End);
            }
            start = curve.End;
        }
        if (points.Count > 1 && points[0].DistanceSquaredTo(points[^1]) < .0001f) points.RemoveAt(points.Count - 1);
        return points.ToArray();
    }
}
