using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Mappers.Interfaces;
using System.Drawing;
using Tobii.Research;

namespace CognitiveLoadMeasurer.Infrastructure.Mappers
{
    public class TobiiGazeDataMapper : ITobiiGazeDataMapper
    {
        public IEnumerable<GazeVisualizationData> Map(
            IEnumerable<GazeDataEventArgs> rawData,
            double screenWidth,
            double screenHeight)
        {
            foreach (var gaze in rawData)
            {
                var point = CombineGazePoints(gaze.LeftEye, gaze.RightEye, screenWidth, screenHeight);
                if (point != null)
                {
                    yield return new GazeVisualizationData
                    {
                        Timestamp = gaze.DeviceTimeStamp,
                        X = point.Value.X / screenWidth,  // normalized to [0–1]
                        Y = point.Value.Y / screenHeight
                    };
                }
            }
        }

        private static PointF? CombineGazePoints(EyeData leftEye, EyeData rightEye, double width, double height)
        {
            double positionX;
            double positionY;

            if (leftEye.GazePoint.Validity == Validity.Valid && rightEye.GazePoint.Validity == Validity.Valid)
            {
                positionX = (leftEye.GazePoint.PositionOnDisplayArea.X + rightEye.GazePoint.PositionOnDisplayArea.X) / 2;
                positionY = (leftEye.GazePoint.PositionOnDisplayArea.Y + rightEye.GazePoint.PositionOnDisplayArea.Y) / 2;
            }
            else if (leftEye.GazePoint.Validity == Validity.Valid)
            {
                positionX = leftEye.GazePoint.PositionOnDisplayArea.X;
                positionY = leftEye.GazePoint.PositionOnDisplayArea.Y;
            }
            else if (rightEye.GazePoint.Validity == Validity.Valid)
            {
                positionX = rightEye.GazePoint.PositionOnDisplayArea.X;
                positionY = rightEye.GazePoint.PositionOnDisplayArea.Y;
            }
            else
            {
                return null;
            }

            var x = (float)(positionX * width);
            var y = (float)(positionY * height);

            return new PointF(x, y);
        }
    }
}
