using Godot;

namespace AnimalRPG;

public static class CreatorTheme
{
    public static readonly Color Text = new("e8e8df"), Muted = new("a3b4ae"), Gold = new("d5bd88");
    public static Theme Make()
    {
        var theme = new Theme { DefaultFontSize = 17 };
        static StyleBoxFlat Box(string color, int padding = 12) => new()
        {
            BgColor = new Color(color), CornerRadiusTopLeft = 8, CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8, CornerRadiusBottomRight = 8,
            ContentMarginLeft = padding, ContentMarginRight = padding, ContentMarginTop = padding, ContentMarginBottom = padding
        };
        theme.SetStylebox("panel", "PanelContainer", Box("14262c", 20));
        foreach (var type in new[] { "Button", "OptionButton" })
        {
            theme.SetStylebox("normal", type, Box("253b40"));
            theme.SetStylebox("hover", type, Box("344f51"));
            theme.SetStylebox("pressed", type, Box("4a5f4e"));
            theme.SetStylebox("disabled", type, Box("1e3035"));
            theme.SetColor("font_color", type, Text);
            var focus = Box("00000000"); focus.SetBorderWidthAll(2); focus.BorderColor = Gold;
            theme.SetStylebox("focus", type, focus);
        }
        theme.SetStylebox("normal", "LineEdit", Box("20363d"));
        theme.SetColor("font_color", "LineEdit", Text);
        theme.SetColor("font_color", "Label", Text);
        theme.SetStylebox("slider", "HSlider", Box("344b4c", 3));
        theme.SetStylebox("grabber_area", "HSlider", Box("ccb781", 3));
        theme.SetStylebox("grabber_area_highlight", "HSlider", Box("ead4a0", 3));
        return theme;
    }
}
