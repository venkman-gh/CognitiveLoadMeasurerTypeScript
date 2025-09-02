using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CognitiveLoadMeasurer.Presentation.Helpers;

public static class AnimationExtensions
{
    public static void ColorTo(this VisualElement element, Color fromColor, Color toColor,
        Action<Color> callback, uint length = 250, Easing? easing = null)
    {
        easing ??= Easing.Linear;

        var animation = new Animation(v =>
        {
            var r = fromColor.Red + (toColor.Red - fromColor.Red) * v;
            var g = fromColor.Green + (toColor.Green - fromColor.Green) * v;
            var b = fromColor.Blue + (toColor.Blue - fromColor.Blue) * v;
            var a = fromColor.Alpha + (toColor.Alpha - fromColor.Alpha) * v;

            var color = new Color((float)r, (float)g, (float)b, (float)a);
            callback(color);
        });

        element.Animate("ColorTo", animation, 16, length, easing);
    }
}
