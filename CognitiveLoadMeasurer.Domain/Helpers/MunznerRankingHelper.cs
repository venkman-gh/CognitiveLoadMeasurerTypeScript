using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.Domain.Helpers
{
    public static class MunznerRankingHelper
    {
        private static readonly List<MunznerRankingMetadata> _all = new()
        {
            new MunznerRankingMetadata(
                value: MunznerRanking.PositionOnCommonScale,
                name: "Position on common scale",
                rank: 1,
                displayOrder: 1),

            new MunznerRankingMetadata(
                value: MunznerRanking.PositionOnUnallignedScale,
                name: "Position on unaligned scale",
                rank: 2,
                displayOrder: 2),

            new MunznerRankingMetadata(
                value: MunznerRanking.Length1D,
                name: "Length (1D)",
                rank: 3,
                displayOrder: 3),

            new MunznerRankingMetadata(
                value: MunznerRanking.TitleOrAngle,
                name: "Tilt / Angle",
                rank: 4,
                displayOrder: 4),

            new MunznerRankingMetadata(
                value: MunznerRanking.Area2D,
                name: "Area (2D size)",
                rank: 5,
                displayOrder: 5),

            new MunznerRankingMetadata(
                value: MunznerRanking.Depth3D,
                name: "Depth (3D position)",
                rank: 6,
                displayOrder: 6),

            new MunznerRankingMetadata(
                value: MunznerRanking.ColorLuminance,
                name: "Color luminance",
                rank: 7,
                displayOrder: 7),

            new MunznerRankingMetadata(
                value: MunznerRanking.ColorSaturation,
                name: "Color saturation",
                rank: 8,
                displayOrder: 8),

            new MunznerRankingMetadata(
                value: MunznerRanking.Curvature,
                name: "Curvature",
                rank: 9,
                displayOrder: 9),

            new MunznerRankingMetadata(
                value: MunznerRanking.Volume,
                name: "Volume (3D Size)",
                rank: 10,
                displayOrder: 10),

            new MunznerRankingMetadata(
                value: MunznerRanking.SpatialRegion,
                name: "Spatial Region",
                rank: 1,
                displayOrder: 11),

            new MunznerRankingMetadata(
                value: MunznerRanking.ColorHue,
                name: "Color Hue",
                rank: 2,
                displayOrder: 12),

            new MunznerRankingMetadata(
                value: MunznerRanking.Motion,
                name: "Motion",
                rank: 3,
                displayOrder: 13), // Lower display order for UI

            new MunznerRankingMetadata(
                value: MunznerRanking.Shape,
                name: "Shape",
                rank: 4,
                displayOrder: 14)  // Lowest display order for UI
        };

        public static IReadOnlyList<MunznerRankingMetadata> All => _all;

        public static MunznerRankingMetadata GetMetadata(MunznerRanking ranking)
            => _all.First(r => r.Value == ranking);

        private static readonly List<MunznerRankingMetadata> _allWithPlaceholder =
            new List<MunznerRankingMetadata>
            {
                new MunznerRankingMetadata(
                    value: (MunznerRanking)(-1),
                    name: "Pick Munzner Ranking",
                    rank: 0,
                    displayOrder: 0)
            }
            .Concat(_all)
            .OrderBy(m => m.DisplayOrder)
            .ToList();

        public static IReadOnlyList<MunznerRankingMetadata> AllWithPlaceholder => _allWithPlaceholder;
    }
}
