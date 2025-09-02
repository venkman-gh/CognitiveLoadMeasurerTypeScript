namespace CognitiveLoadMeasurer.Infrastructure.Services
{
    using CognitiveLoadMeasurer.Domain.Models;
    using CognitiveLoadMeasurer.Domain.Visualizations.Models;
    using CognitiveLoadMeasurer.Infrastructure.Factories.Interfaces;
    using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Models.Dtos;
    using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
    using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
    using System.Text.Json;

    public class EyeMovementVisualizationDataProvider : IEyeMovementVisualizationDataProvider
    {
        private readonly string _jsonFilePath;
        private readonly IEyeMovementVisualizationFactory _factory;
        private readonly IAppLogger appLogger;

        public EyeMovementVisualizationDataProvider(string jsonFilePath, IEyeMovementVisualizationFactory factory, IAppLogger appLogger)
        {
            _jsonFilePath = jsonFilePath;
            _factory = factory;
            this.appLogger=appLogger;
        }

        public async Task<OperationResult<IEnumerable<EyeMovementVisualizationData>>> GetVisualizationDataAsync(double imgWidth, double imgHeight)
        {
            try
            {
                var json = await File.ReadAllTextAsync(_jsonFilePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
                }; var eyeMovements = JsonSerializer.Deserialize<List<EyeMovementDto>>(json, options);

                if (eyeMovements == null)
                {
                    appLogger.LogError("No eye movements found in the JSON file.");
                    return OperationResult<IEnumerable<EyeMovementVisualizationData>>.FailureResult("No eye movements found in the JSON file.");
                }
                var visualizationData = eyeMovements.Select((movement, index) =>
                    _factory.Create(movement, index + 1));
                appLogger.LogInfo($"Successfully created EyeMovementVisualizationData collection with {visualizationData.Count()} samples.");
                return OperationResult<IEnumerable<EyeMovementVisualizationData>>.SuccessResult(visualizationData);
            }
            catch (JsonException ex)
            {
                appLogger.LogFatal($"JSON deserialization error in EyeMovementVisualizationDataProvider: {ex.Message}");
                return OperationResult<IEnumerable<EyeMovementVisualizationData>>.FailureResult($"JSON deserialization error in EyeMovementVisualizationDataProvider: {ex.Message}");
            }
            catch (Exception ex)
            {
                appLogger.LogFatal($"Unexpected error: {ex.Message}");

                return OperationResult<IEnumerable<EyeMovementVisualizationData>>.FailureResult($"Unexpected error: {ex.Message}");
            }
        }

    }

}


