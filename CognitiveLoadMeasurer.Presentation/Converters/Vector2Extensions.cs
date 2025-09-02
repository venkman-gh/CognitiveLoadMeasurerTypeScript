using Microsoft.Maui.Graphics;
using System.Numerics;

namespace CognitiveLoadMeasurer.UseCases.Converters
{
    public static class Vector2Extensions
    {
        public static Point ToMauiPoint(this Vector2 vector)
        {
            return new Point(vector.X, vector.Y);
        }
    }
}
