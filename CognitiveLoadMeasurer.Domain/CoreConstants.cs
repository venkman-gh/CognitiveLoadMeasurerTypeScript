
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.Domain
{
    public static class CoreConstants
    {
        public const string AppName = "CognitiveLoadMeasurer";
        public const string DatabaseFilename = $"{AppName}.db3";
        public const string DefaultAppOutputFolderName = "CognitiveLoadMeasurer";
        public const double AppWidth = 1280;
        public const double AppHeight = 720;
        public const ImageFormatType ImageExtension = ImageFormatType.Png;
        public const string DefaultHexBackgroundColor = "#D3D3D3";
        public static string AppClientId = "FSJ6sasdPbK5XZHQ2iQBhG9TSkzwKryKIP8Ijp3s"; //
        public static string AppClientSecret = "mYTvoPMLLOWDGlrqzVYs3J82WnVPZbeGzhRxW4SeDgACirDDs7I5fR9qxKaQn2AKaZpxcf3MEo8ASVQqUfqHiGHpRaPHj5E5vkUjEJEtB6JfohbRSPwCCSrP8je7JFIG";

        public const int GridComplexityBaselineSize = 100; //This value is used to calculate "how complex" a grid is considered. This value is the considered "High Complexity". For instance, a 5x5 = 25 grid is easier to so solve a task in then in 10x10.

    }

}
