namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Models.Dtos
{
    public class EyeMovementDto
    {
        public List<EyeVelocityDto> Samples { get; set; } = new();
        public string Timestamp { get; set; }
        public string EndTimestamp { get; set; }
        public string Duration { get; set; }
        public Point2Dto? Position { get; set; }
        public AverageSampleDto? AverageSample { get; set; }
        public string MovementType { get; set; }
    }

    public class EyeVelocityDto
    {
        public double Velocity { get; set; }
        public EyeSampleDto Eye { get; set; }
    }

    public class EyeSampleDto
    {
        public string Timestamp { get; set; }
        public string Validity { get; set; }
        public Point2Dto GazePoint2D { get; set; }
        public Point3Dto GazePoint3D { get; set; }
        public Point3Dto EyePosition3D { get; set; }
        public double PupilDiameter { get; set; }
    }

    public class Point2Dto
    {
        public double X { get; set; }
        public double Y { get; set; }
    }

    public class Point3Dto
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }

    public class AverageSampleDto
    {
        public Point2Dto GazePoint2D { get; set; }
        public Point3Dto GazePoint3D { get; set; }
        public Point3Dto EyePosition3D { get; set; }
        public double PupilDiameter { get; set; }
    }

}
