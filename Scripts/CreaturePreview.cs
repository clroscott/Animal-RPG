using AnimalRPG.Core;
using Godot;

namespace AnimalRPG;

// Replaceable procedural concept art. The model has no dependency on these shapes.
public partial class CreaturePreview : Control
{
    public Character Character { get; set; } = new();
    private static readonly Color Ink = new("101c21");

    public override void _Ready() { MouseFilter = MouseFilterEnum.Ignore; Resized += QueueRedraw; }

    public override void _Draw()
    {
        var c = Character;
        var scale = Math.Min(Size.X / 430, Size.Y / 440);
        DrawSetTransform(new Vector2(Size.X / 2, Size.Y / 2 + 8 * scale), 0, Vector2.One * scale);
        DrawCircle(new Vector2(0, -12), 170, new Color("182c30"));
        DrawArc(new Vector2(0, -12), 176, .2f, 5.5f, 80, new Color("36504b"), 1, true);
        Ellipse(new Vector2(0, 161), new Vector2(108, 15), new Color(0, 0, 0, .2f));
        var baseColor = Color.FromHsv(c.Hue, .36f, .77f);
        var light = baseColor.Lightened(.24f);
        var dark = baseColor.Darkened(.22f);
        var build = c.Get(Feature.Build) / 100;
        var flight = c.Get(Feature.Flight) / 100;
        var water = c.Get(Feature.Water) / 100;
        var avian = c.Get(Family.Avian) / 100;
        var reptile = c.Get(Family.Reptilian) / 100;
        var tusk = c.Get(Family.Tusker) / 100;
        var horn = c.Get(Family.Horned) / 100;
        var feline = c.Get(Family.Feline) / 100;
        var canine = c.Get(Family.Canine) / 100;
        var rodent = c.Get(Family.Rodent) / 100;
        var bear = c.Get(Family.Ursine) / 100;
        var aquatic = c.Get(Family.Aquatic) / 100;
        var width = 34 + build * 27;

        // Tail and legs use the whole phenotype, not rigid species templates.
        Poly(dark, new(20, 70), new(62, 104), new(106, 62), new(111 + water * 22, 18),
            new(132, 45), new(130, 95), new(90, 134), new(35, 117));
        if (water > .25f) Poly(light, new(114, 54), new(158, 25 + water * 8), new(139, 74), new(123, 98));
        for (var side = -1; side <= 1; side += 2)
        {
            Poly(dark, new(side * 8, 66), new(side * (width - 8), 66), new(side * 39, 129),
                new(side * 57, 151), new(side * 15, 153), new(side * 13, 119));
            for (var toe = 0; toe < 3; toe++)
                DrawLine(new Vector2(side * (20 + toe * 11), 143), new Vector2(side * (23 + toe * 11), 152), light, 3, true);
        }
        // Two forelimbs: wings grow along the arms; there is no extra pair.
        for (var side = -1; side <= 1; side += 2)
        {
            Vector2 P(float x, float y) => new(side * x, y);
            var outer = 92 + flight * 59;
            if (flight > .05f)
            {
                var membrane = c.AppearanceSeed % 3 != 0;
                var feathers = c.AppearanceSeed % 3 != 1;
                if (membrane)
                    Poly(dark.Lightened(.12f), P(width - 7, -25), P(outer, 13), P(outer + 15, 55 + flight * 41),
                        P(83, 48), P(66, 90 * flight), P(width - 7, 43));
                if (feathers)
                    for (var f = 0; f < 7; f++)
                    {
                        var t = f / 6f;
                        var x = Mathf.Lerp(width, outer, t);
                        var y = Mathf.Lerp(-12, 21, t);
                        Poly(f % 2 == 0 ? dark : baseColor, P(x - 10, y), P(x + 13, y + 5),
                            P(x + 15 + flight * 7, y + 35 + flight * (50 - t * 20)), P(x - 5, y + 27));
                    }
                if (membrane)
                    for (var rib = 0; rib < 3; rib++)
                        DrawLine(P(outer - 9, 19), P(55 + rib * 36, 45 + flight * 35), baseColor, 2, true);
            }
            Poly(baseColor, P(width - 7, -34), P(width + 12, -26), P(outer + 2, 16),
                P(outer - 9, 37), P(outer - 29, 24), P(width - 4, -6));
            Ellipse(P(outer - 7, 34), new Vector2(12, 15), light);
            DrawLine(P(outer - 13, 33), P(outer + 1, 38), dark, 2, true);
        }
        // Torso, travelling clothes and protection markings.
        Poly(baseColor, new(-width + 8, -44), new(width - 8, -44), new(width + 3, 36),
            new(width - 12, 84), new(-width + 12, 84), new(-width - 3, 36));
        Poly(new Color("324c50"), new(-width, 7), new(width, 7), new(width - 4, 56), new(0, 77), new(-width + 4, 56));
        DrawLine(new Vector2(-width + 5, 46), new Vector2(width - 5, 46), new Color("c6a36a"), 8, true);
        DrawCircle(new Vector2(9, 46), 6, new Color("ead5a0"));
        var protection = (c.Get(Feature.Protection) + reptile * 40) / 140;
        for (var row = 0; row < 3; row++)
            for (var col = 0; col < 3; col++)
                if (protection > (row * 3 + col) / 12f)
                    Poly(light, new(-20 + col * 18, -20 + row * 9), new(-12 + col * 18, -17 + row * 9), new(-19 + col * 18, -11 + row * 9));

        var headWidth = 32 + build * 8 + bear * 8;
        var ear = Math.Clamp(canine + feline + rodent - avian * .4f, 0, 1);
        for (var side = -1; side <= 1; side += 2)
        {
            if (ear > .15f)
            {
                Poly(baseColor, new(side * 13, -116), new(side * (headWidth + 6), -147 - ear * 21), new(side * (headWidth + 9), -99));
                Poly(dark, new(side * 22, -117), new(side * (headWidth + 2), -140 - ear * 16), new(side * (headWidth + 3), -111));
            }
            if (bear + rodent > .5f) DrawCircle(new Vector2(side * headWidth, -119), 11 + rodent * 5, dark);
            if (horn > .25f)
                Poly(new Color("decfa8"), new(side * 21, -113), new(side * (35 + horn * 17), -154), new(side * 33, -110));
            if (aquatic > .25f)
                Poly(dark, new(side * 31, -100), new(side * (49 + aquatic * 17), -110), new(side * 41, -82), new(side * 30, -77));
        }
        Ellipse(new Vector2(0, -91), new Vector2(headWidth, 43), baseColor);
        Ellipse(new Vector2(0, -70), new Vector2(23 + canine * 8 + tusk * 7, 19), light);
        if (avian > .35f)
            Poly(new Color("d3b77c"), new(-17, -81), new(17, -81), new(8, -60), new(0, -54), new(-8, -60));
        else
            Poly(Ink, new(-8, -77), new(8, -77), new(0, -69));
        if (tusk > .25f)
            for (var side = -1; side <= 1; side += 2)
                Poly(new Color("f0ddb0"), new(side * 13, -64), new(side * (22 + tusk * 8), -82), new(side * 23, -57));
        for (var side = -1; side <= 1; side += 2)
        {
            Ellipse(new Vector2(side * 16, -94), new Vector2(9, 6), Ink);
            DrawCircle(new Vector2(side * 15, -95), 3, new Color("e7d697"));
            if (feline > .3f)
                for (var n = 0; n < 2; n++) DrawLine(new Vector2(side * 20, -74 + n * 6), new Vector2(side * 45, -77 + n * 11), light, 1.5f, true);
        }
        var marks = new Random(c.AppearanceSeed);
        for (var n = 0; n < 6; n++) DrawCircle(new Vector2(marks.Next(-24, 25), marks.Next(-116, -97)), 2, dark);
        // A simple held weapon makes grip/wing compatibility visible.
        var hand = 92 + flight * 59 - 7;
        DrawLine(new Vector2(hand, -12), new Vector2(hand, 142), new Color("a0835a"), 6, true);
        Poly(new Color("becbcc"), new(hand - 12, -12), new(hand, -48), new(hand + 12, -12), new(hand, 1));
        DrawCircle(new Vector2(hand, 35), 8, light);
        DrawSetTransform(Vector2.Zero);
    }

    private void Poly(Color color, params Vector2[] points)
    {
        DrawColoredPolygon(points, color);
        DrawPolyline([.. points, points[0]], new Color(Ink, .55f), 1.4f, true);
    }

    private void Ellipse(Vector2 center, Vector2 radius, Color color)
    {
        var points = new Vector2[40];
        for (var i = 0; i < points.Length; i++)
        {
            var a = i * Mathf.Tau / points.Length;
            points[i] = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
        }
        DrawColoredPolygon(points, color);
    }
}
