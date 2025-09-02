using System.ComponentModel.DataAnnotations;

namespace CognitiveLoadMeasurer.Domain.Models
{
    public enum MunznerRanking
    {
        PositionOnCommonScale,
        PositionOnUnallignedScale,
        Length1D,
        TitleOrAngle,
        Area2D,
        Depth3D,
        ColorLuminance, 
        ColorSaturation,
        Curvature,
        Volume,
        SpatialRegion,
        ColorHue,
        Motion,
        Shape
    }
}
