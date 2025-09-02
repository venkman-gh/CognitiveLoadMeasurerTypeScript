using CognitiveLoadMeasurer.Domain.Models;
using Microsoft.Maui.Graphics;

public static class ColorConverter
{
    public static Color ConvertColor(DefaultColors color)
    {
        return color switch
        {
            DefaultColors.Red => Color.FromRgba(255, 0, 0, 255),    // Red
            DefaultColors.Green => Color.FromRgba(0, 255, 0, 255),    // Green
            DefaultColors.Blue => Color.FromRgba(0, 0, 255, 255),    // Blue
            DefaultColors.Yellow => Color.FromRgba(255, 255, 0, 255),  // Yellow
            // Add other colors as needed
            _ => Color.FromRgba(0, 0, 0, 0),          // Transparent
        };
    }

    /// <summary>
    /// Converts a DefaultColors value to its corresponding hex string.
    /// </summary>
    public static string ConvertColorToHex(DefaultColors color)
    {
        return color switch
        {
            DefaultColors.Red => "#FF0000",
            DefaultColors.Green => "#00FF00",
            DefaultColors.Blue => "#0000FF",
            DefaultColors.Yellow => "#FFFF00",
            // Add other colors as needed
            _ => "#00000000", // Transparent or default value
        };
    }
}
