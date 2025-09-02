// Namespace: CognitiveLoadMeasurer.UseCases.Visualizations.Services

using CognitiveLoadMeasurer.Domain;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Converters;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Services;
using System.Text.Json;

namespace CognitiveLoadMeasurer.UseCases.Services
{
    /// <summary>
    /// Creates the 
    /// </summary>
    public class VisualizationCoordinator: IVisualizationCoordinator
    {
        private readonly IGazeDataProviderFactory _gazeDataProviderFactory;
        private readonly VisualizationCreator _visualizationCreator;
        private readonly IFileDirectoryManager _fileDirectoryManager;

        public VisualizationCoordinator(
            IGazeDataProviderFactory gazeDataProviderFactory,
            VisualizationCreator visualizationCreator,
            IFileDirectoryManager fileDirectoryManager
            )
        {
            _gazeDataProviderFactory = gazeDataProviderFactory;
            _visualizationCreator = visualizationCreator;
            _fileDirectoryManager = fileDirectoryManager;
        }

        public async Task<OperationResult> CreateVisualizationAsync(
         string inputFolder,
         string imagePath,
         string outputFolder,
         Visualization visualization)
        {
            var imgFileName = _fileDirectoryManager.GetFileName(imagePath);
            var imgExtension = ImageFormatTypeConverter.ConvertImageFormatType(CoreConstants.ImageExtension);
            var (imgWidth, imgHeight) = ImageUtilitiesService.GetImageResolution(imagePath);

            if (imgWidth == 0 || imgHeight == 0)
                return OperationResult.FailureResult("Image dimensions cannot be 0.");
                
            if (visualization == null)
                return OperationResult.FailureResult("Visualization selection not found.");

            GazeVisualizationContext context = new GazeVisualizationContext
            {
                Visualization = visualization,
                ScreenshotPath = imagePath,
                Width = imgWidth,
                Height = imgHeight
            };

            if (visualization.VisualizationType == VisualizationType.Scanpath)
            {
                var fixationFile = _fileDirectoryManager.GetJsonFilePath(inputFolder, root =>
                {
                    if (root.ValueKind != JsonValueKind.Array)
                        return false;

                    return root.EnumerateArray().Any(element =>
                        element.ValueKind == JsonValueKind.Object &&
                        element.TryGetProperty("MovementType", out _)
                    );
                });

                if (fixationFile == null)
                    return OperationResult.FailureResult($"EyeMovements file not found found or contains invalid content: {inputFolder}.");

                var scanpathProvider = _gazeDataProviderFactory.CreateEyeMovementProvider(fixationFile);
                var scanpathResult = await scanpathProvider.GetVisualizationDataAsync(imgWidth, imgHeight);

                if (!scanpathResult.Success)
                    return OperationResult.FailureResult(scanpathResult.Message);

                await _visualizationCreator.CreateVisualizationAsync(
                    context,
                    scanpathResult.Data,
                    outputFolder,
                    imgFileName,
                    imgExtension);
            }
            else
            {
                var gazeDataJson = _fileDirectoryManager.GetJsonFilePath(inputFolder, root =>
                {
                    if (root.ValueKind != JsonValueKind.Array)
                        return false;

                    return root.EnumerateArray()
                        .Any(item =>
                            item.ValueKind == JsonValueKind.Object &&
                            item.TryGetProperty("LeftEye", out _) &&
                            item.TryGetProperty("RightEye", out _));
                });




                if (gazeDataJson == null)
                    return OperationResult.FailureResult($"Gaze data JSON file not found or contains invalid content: {inputFolder}.");

                var jsonProvider = _gazeDataProviderFactory.CreateJsonProvider(gazeDataJson);
                var rawGazeDataResult = await jsonProvider.GetGazeDataAsync(imgWidth, imgHeight);

                if (!rawGazeDataResult.Success)
                    return OperationResult.FailureResult(rawGazeDataResult.Message);

                await _visualizationCreator.CreateVisualizationAsync(
                    context,
                    rawGazeDataResult.Data,
                    outputFolder,
                    imgFileName,
                    imgExtension);
            }

            return OperationResult.SuccessResult($"Visualizations successfully created in folder {outputFolder}");
        }


        public async Task<OperationResult> CreateAggregatedVisualizationAsync( List<string> gazeDataPaths, string screenshotPath, string outputFolder, Visualization visualization)
        {
            var operationResults = new List<OperationResult>();
            var imgFileName = _fileDirectoryManager.GetFileName(screenshotPath);
            var imgExtension = ImageFormatTypeConverter.ConvertImageFormatType(CoreConstants.ImageExtension);
            var (imgWidth, imgHeight) = ImageUtilitiesService.GetImageResolution(screenshotPath);

            if (imgWidth == 0 || imgHeight == 0)
                return OperationResult.FailureResult("Image dimensions cannot be 0.");

            if (visualization == null)
                return OperationResult.FailureResult("Visualization selection not found.");

            AggregatedGazeVisualizationContext context = new AggregatedGazeVisualizationContext
            {
                Visualization = visualization,
                ScreenshotPath = screenshotPath,
                Width = imgWidth,
                Height = imgHeight
            };

            var jsonProvider = _gazeDataProviderFactory.CreateJsonProvider(gazeDataPaths);
            var rawGazeDataResult = await jsonProvider.GetCombinedGazeDataAsync(imgWidth, imgHeight);

            if (!rawGazeDataResult.Success)
                return OperationResult.FailureResult(rawGazeDataResult.Message);

            await _visualizationCreator.CreateVisualizationAsync(
                context,
                rawGazeDataResult.Data,
                outputFolder,
                imgFileName,
                imgExtension);

            return OperationResult.SuccessResult($"Visualizations successfully created in folder {outputFolder}");
        }

   
    }
}
