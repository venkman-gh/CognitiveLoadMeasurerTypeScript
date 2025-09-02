using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services
{
    public class GazeDataService : IGazeDataService
    {
        private readonly JsonConverter<double> nanConverter;
        private readonly JsonConverter<NormalizedPoint2D> normalizedPoint2DConverter;
        private readonly JsonConverter<Point3D> point3DConverter;
        private readonly JsonConverter<PupilData> pupilDataConverter;

        public GazeDataService
            (
            JsonConverter<double> nanConverter,
            JsonConverter<NormalizedPoint2D> normalizedPoint2DConverter,
            JsonConverter<Point3D> point3DConverter,
            JsonConverter<PupilData> pupilDataConverter
            )
        {
            // In json NaN is read as a string and needs to be converted to double.NaN. 
            // The converter inherits from JsonConverter and requires an instance for polymorphic behavior because the methods (Read and Write) are not static. 
            this.nanConverter = nanConverter;
            this.normalizedPoint2DConverter=normalizedPoint2DConverter;
            this.point3DConverter=point3DConverter;
            this.pupilDataConverter=pupilDataConverter;
        }

        public async Task<List<GazeDataEventArgs>> LoadGazeDataFromJsonAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                options.Converters.Add(nanConverter);
                options.Converters.Add(normalizedPoint2DConverter);
                options.Converters.Add(point3DConverter);
                options.Converters.Add(pupilDataConverter);


                using FileStream fs = File.OpenRead(filePath);
                var gazeDataList = await JsonSerializer.DeserializeAsync<List<GazeDataEventArgs>>(fs, options);

                return gazeDataList ?? new List<GazeDataEventArgs>();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Failed to deserialize JSON file '{filePath}'. Error: {ex.Message}", ex);
            }
        }

        public async Task<OperationResult> SaveGazeDataToFileAsync(List<GazeDataEventArgs> gazeData, string filePath)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
                };

                var jsonData = JsonSerializer.Serialize(gazeData, options);
                await File.WriteAllTextAsync(filePath, jsonData);

                return OperationResult.SuccessResult("Gaze data saved successfully.");
            }
            catch (JsonException ex)
            {
                return OperationResult.FailureResult($"JSON serialization error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}
