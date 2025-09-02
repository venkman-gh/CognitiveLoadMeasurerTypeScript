using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Models.Dtos;
using UXI.GazeToolkit;

public static class EyeMovementMapper
{
    public static EyeMovementDto MapToDto(EyeMovement movement)
    {
        return new EyeMovementDto
        {
            Samples = movement.Samples.Select(MapEyeVelocity).ToList(),
            Timestamp = movement.Timestamp.ToUnixTimeMilliseconds().ToString(),
            EndTimestamp = movement.EndTimestamp.ToUnixTimeMilliseconds().ToString(),
            Duration = movement.Duration.ToString("c"),
            Position = movement.Position.HasValue ? new Point2Dto
            {
                X = movement.Position.Value.X,
                Y = movement.Position.Value.Y
            } : null,
            AverageSample = movement.AverageSample != null ? MapAverageSample(movement.AverageSample) : null,
            MovementType = movement.MovementType.ToString()
        };
    }

    private static EyeVelocityDto MapEyeVelocity(EyeVelocity velocity)
    {
        return new EyeVelocityDto
        {
            Velocity = velocity.Velocity,
            Eye = MapSingleEyeGazeData(velocity.Eye)
        };
    }

    private static EyeSampleDto MapSingleEyeGazeData(SingleEyeGazeData data)
    {
        return new EyeSampleDto
        {
            Timestamp = data.Timestamp.ToUnixTimeMilliseconds().ToString(),
            Validity = data.Validity.ToString(),
            GazePoint2D = new Point2Dto
            {
                X = data.GazePoint2D.X,
                Y = data.GazePoint2D.Y
            },
            GazePoint3D = new Point3Dto
            {
                X = data.GazePoint3D.X,
                Y = data.GazePoint3D.Y,
                Z = data.GazePoint3D.Z
            },
            EyePosition3D = new Point3Dto
            {
                X = data.EyePosition3D.X,
                Y = data.EyePosition3D.Y,
                Z = data.EyePosition3D.Z
            },
            PupilDiameter = data.PupilDiameter
        };
    }

    private static AverageSampleDto MapAverageSample(EyeSample data)
    {
        return new AverageSampleDto
        {
            GazePoint2D = new Point2Dto
            {
                X = data.GazePoint2D.X,
                Y = data.GazePoint2D.Y
            },
            GazePoint3D = new Point3Dto
            {
                X = data.GazePoint3D.X,
                Y = data.GazePoint3D.Y,
                Z = data.GazePoint3D.Z
            },
            EyePosition3D = new Point3Dto
            {
                X = data.EyePosition3D.X,
                Y = data.EyePosition3D.Y,
                Z = data.EyePosition3D.Z
            },
            PupilDiameter = data.PupilDiameter
        };
    }
}


