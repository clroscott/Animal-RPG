using Godot;

namespace AnimalRPG;

public partial class BlendPad : Control
{
    public event Action<float, float>? Changed;
    public Vector2 Selection { get; set; } = new(.5f, .5f);
    private bool _dragging;
    private readonly Color _accent = new("c1d69b");

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(0, 200);
        FocusMode = FocusModeEnum.All;
        MouseDefaultCursorShape = CursorShape.Cross;
        TooltipText = "Right increases the horizontal ancestry. Up increases the vertical ancestry. Arrow keys also work.";
        Resized += QueueRedraw;
    }

    public override void _GuiInput(InputEvent e)
    {
        if (e is InputEventMouseButton b && b.ButtonIndex == MouseButton.Left)
        {
            _dragging = b.Pressed;
            if (b.Pressed) { GrabFocus(); Pick(b.Position); }
            AcceptEvent();
        }
        if (e is InputEventMouseMotion m && _dragging)
        {
            if ((m.ButtonMask & MouseButtonMask.Left) == 0) _dragging = false;
            else { Pick(m.Position); AcceptEvent(); }
        }
        if (e is InputEventKey k && k.Pressed)
        {
            var delta = k.Keycode switch
            {
                Key.Left => new Vector2(-.02f, 0), Key.Right => new Vector2(.02f, 0),
                Key.Up => new Vector2(0, -.02f), Key.Down => new Vector2(0, .02f), _ => Vector2.Zero
            };
            if (delta != Vector2.Zero)
            {
                var s = (Selection + delta).Clamp(Vector2.Zero, Vector2.One);
                Changed?.Invoke(s.X, s.Y); QueueRedraw(); AcceptEvent();
            }
        }
    }

    private void Pick(Vector2 p)
    {
        var inner = new Rect2(12, 12, Size.X - 24, Size.Y - 24);
        if (inner.Size.X <= 0 || inner.Size.Y <= 0) return;
        var s = ((p - inner.Position) / inner.Size).Clamp(Vector2.Zero, Vector2.One);
        Changed?.Invoke(s.X, s.Y);
        QueueRedraw();
    }

    public override void _Draw()
    {
        var rect = new Rect2(12, 12, Size.X - 24, Size.Y - 24);
        DrawStyleBox(new StyleBoxFlat { BgColor = new Color("1c3038"), CornerRadiusTopLeft = 10, CornerRadiusTopRight = 10,
            CornerRadiusBottomLeft = 10, CornerRadiusBottomRight = 10 }, rect);
        for (var x = 0; x < 8; x++)
            for (var y = 0; y < 5; y++)
                DrawCircle(rect.Position + new Vector2((x + .5f) * rect.Size.X / 8, (y + .5f) * rect.Size.Y / 5), 2,
                    new Color(.45f + x * .025f, .57f, .5f + y * .03f, .45f));
        var p = rect.Position + Selection * rect.Size;
        DrawLine(new Vector2(rect.Position.X, p.Y), new Vector2(rect.End.X, p.Y), new Color(_accent, .25f), 1);
        DrawLine(new Vector2(p.X, rect.Position.Y), new Vector2(p.X, rect.End.Y), new Color(_accent, .25f), 1);
        DrawCircle(p, 11, new Color("0e1a1e"));
        DrawCircle(p, 7, _accent);
        if (HasFocus()) DrawRect(rect.Grow(3), _accent, false, 2);
    }
}
