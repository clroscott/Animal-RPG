using AnimalRPG.Core;
using Godot;

namespace AnimalRPG;

public partial class HexTraitControl : Control
{
    public event Action<System.Numerics.Vector2>? Changed;
    public System.Numerics.Vector2 Point { get; set; }
    public string[] Labels { get; set; } = new string[6];
    private bool _dragging;
    private static readonly Color[] Palette = [new("c9a56e"), new("d9dfcc"), new("6faba0"), new("c49d9f"), new("8491af"), new("91a6a0")];
    private Vector2 Centre => Size / 2;
    private float Radius => Math.Max(1, Math.Min((Size.X - 140) / 2, (Size.Y - 70) / 2));

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(340, 270);
        FocusMode = FocusModeEnum.All;
        MouseDefaultCursorShape = CursorShape.Cross;
        TooltipText = "Drag to mix features. Arrow keys move the point; Home gives an even mix. The buttons below select a pure trait.";
        Resized += QueueRedraw; FocusEntered += QueueRedraw; FocusExited += QueueRedraw;
    }

    public override void _GuiInput(InputEvent e)
    {
        if (e is InputEventMouseButton b && b.ButtonIndex == MouseButton.Left)
        {
            _dragging = b.Pressed;
            if (b.Pressed) { GrabFocus(); Pick(b.Position); }
            AcceptEvent();
        }
        if (e is InputEventMouseMotion motion && _dragging)
        {
            if ((motion.ButtonMask & MouseButtonMask.Left) == 0) _dragging = false;
            else { Pick(motion.Position); AcceptEvent(); }
        }
        if (e is InputEventKey key && key.Pressed)
        {
            var delta = key.Keycode switch
            {
                Key.Left => new System.Numerics.Vector2(-.025f, 0), Key.Right => new System.Numerics.Vector2(.025f, 0),
                Key.Up => new System.Numerics.Vector2(0, -.025f), Key.Down => new System.Numerics.Vector2(0, .025f), _ => System.Numerics.Vector2.Zero
            };
            if (delta != System.Numerics.Vector2.Zero || key.Keycode == Key.Home)
            {
                Changed?.Invoke(HexBlend.Project(key.Keycode == Key.Home ? System.Numerics.Vector2.Zero : Point + delta));
                AcceptEvent();
            }
        }
    }

    private void Pick(Vector2 position)
    {
        var p = (position - Centre) / Radius;
        Changed?.Invoke(HexBlend.Project(new System.Numerics.Vector2(p.X, p.Y)));
    }

    public override void _Draw()
    {
        var font = GetThemeDefaultFont();
        var corners = Enumerable.Range(0, 6).Select(i => { var p = HexBlend.Corner(i); return Centre + new Vector2(p.X, p.Y) * Radius; }).ToArray();
        var centreColor = new Color("a8b29f");
        for (var i = 0; i < 6; i++)
        {
            var next = (i + 1) % 6;
            DrawPolygon([Centre, corners[i], corners[next]], [centreColor, Palette[i], Palette[next]]);
            DrawLine(Centre, corners[i], new Color("24383d", .2f), 1, true);
            var direction = (corners[i] - Centre).Normalized();
            var labelPosition = Centre + direction * (Radius + 29);
            var label = Labels[i] ?? "";
            var size = font.GetStringSize(label, fontSize: 14);
            DrawString(font, labelPosition - new Vector2(size.X / 2, -5), label, fontSize: 14, modulate: new Color("d4ddd5"));
        }
        DrawPolyline([.. corners, corners[0]], new Color("e0c893", .85f), HasFocus() ? 3 : 1.5f, true);
        var pointer = Centre + new Vector2(Point.X, Point.Y) * Radius;
        DrawCircle(pointer, 11, new Color("112126"));
        DrawCircle(pointer, 6.5f, new Color("fff1c7"));
        DrawCircle(pointer, 2, new Color("614d30"));
    }
}
