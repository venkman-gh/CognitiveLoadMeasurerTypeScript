using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage
{
    public class SaveNewExperimentUseCase: ISaveNewExperimentUseCase
    {
        private readonly IExperimentRepository experimentRepository;
        private readonly IDataTransferService dataTransferService;
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly ILocalAppSettings localAppSettings;

        public SaveNewExperimentUseCase(
            IExperimentRepository experimentRepository, 
            IDataTransferService dataTransferService, 
            IFileDirectoryManager fileDirectoryManager,
            ILocalAppSettings localAppSettings
            )
        {
            this.experimentRepository=experimentRepository;
            this.dataTransferService=dataTransferService;
            this.fileDirectoryManager=fileDirectoryManager;
            this.localAppSettings=localAppSettings;
        }


        public async Task<OperationResult> ExecuteAsync(ExperimentDto expDto)
        {
            if (!StringValidator.IsValidString(expDto.Title))
            {
                return OperationResult.FailureResult("Please enter a valid title.");
            }
            var existingExperiments = await experimentRepository.GetAllBasicAsync(expDto.CreatedBy);
            if (existingExperiments.Data.Any(p => p.Title.Equals(expDto.Title, StringComparison.OrdinalIgnoreCase)))
            {
                return OperationResult.FailureResult($"Title {expDto.Title} already exists.");
            }

            var expResult = await experimentRepository.SaveAsync(expDto);
            if (!expResult.Success)
                return OperationResult.FailureResult(expResult.Message);

            var createFolderResult = CreateFolderOnDisk(expDto.Title);
            if (!createFolderResult.Success)
                return OperationResult.FailureResult(createFolderResult.Message);

            return OperationResult.SuccessResult();

        }
        private OperationResult CreateFolderOnDisk(string title)
        {
            dataTransferService.DirExp = title;
            var folder = dataTransferService.GetExperimentFolderPath(localAppSettings.GetOutputFolder());
            var dirResult = fileDirectoryManager.EnsureDirectoryCreated(folder);
            if (!dirResult.Success)
            {
                return OperationResult.FailureResult(dirResult.Message);
            }

            return OperationResult.SuccessResult();
        }

    }
}

