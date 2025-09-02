using Tobii.Research;
using UXI.GazeToolkit;
using EyeData = UXI.GazeToolkit.EyeData;

namespace CognitiveLoadMeasurer.Infrastructure.Factories
{
    public class GazeDataFactory : IGazeDataFactory
    {
        /// <summary>
        /// Converts Tobii.Research.GazeDataEventArgs to UXI.GazeToolkit.GazeData
        /// </summary>
        /// <param name="gazeData"></param>
        /// <returns>GazeData: compatible with UXI pipeline</returns>
        public GazeData CreateFrom(GazeDataEventArgs gazeData)
        {
            return new GazeData(
                ConvertEyeData(gazeData.LeftEye),
                ConvertEyeData(gazeData.RightEye),
                DateTimeOffset.FromUnixTimeMilliseconds(gazeData.SystemTimeStamp / 1000)
            );
        }

        private EyeData ConvertEyeData(Tobii.Research.EyeData eye)
        {
            var validity = eye.GazePoint.Validity == Tobii.Research.Validity.Valid
                ? UXI.GazeToolkit.EyeValidity.Valid
                : UXI.GazeToolkit.EyeValidity.Invalid;

            return new EyeData(
                validity,
                new Point2(
                    eye.GazePoint.PositionOnDisplayArea.X,
                    eye.GazePoint.PositionOnDisplayArea.Y
                ),
                new Point3(
                    eye.GazePoint.PositionInUserCoordinates.X,
                    eye.GazePoint.PositionInUserCoordinates.Y,
                    eye.GazePoint.PositionInUserCoordinates.Z
                ),
                new Point3(
                    eye.GazeOrigin.PositionInUserCoordinates.X,
                    eye.GazeOrigin.PositionInUserCoordinates.Y,
                    eye.GazeOrigin.PositionInUserCoordinates.Z
                ),
                eye.Pupil.PupilDiameter
            );
        }

    }
}
