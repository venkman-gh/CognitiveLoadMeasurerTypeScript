using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage
{
    public class DeleteExperimentUseCase: IDeleteExperimentUseCase
    {
        private readonly IExperimentRepository experimentRepository;
        private readonly IDataTransferService dataTransferService;
        private readonly IFileDirectoryManager fileDirectoryManager;
        private readonly ILocalAppSettings localAppSettings;

        public DeleteExperimentUseCase(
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

        public async Task<OperationResult> DeleteExperimentAsync(ExperimentDto expDto)
        {
            dataTransferService.DirExp = expDto.Title;

            var delExp = await experimentRepository.DeleteAsync(expDto.ExperimentId);
            if (!delExp.Success)
                return OperationResult.FailureResult($"{delExp.Message}");
            var delFolder = await DeleteFolderOnDiskAsync();
            if (!delFolder.Success)
                return OperationResult.FailureResult($"{delFolder.Message}");
            return OperationResult.SuccessResult();
        }

        private async Task<OperationResult> DeleteFolderOnDiskAsync()
        {
            var folder = dataTransferService.GetExperimentFolderPath(localAppSettings.GetOutputFolder());
            var dirResult = await fileDirectoryManager.DeleteFolderAsync(folder);
            if (!dirResult.Success)
            {
                return OperationResult.FailureResult(dirResult.Message);
            }
            dataTransferService.DirExp = string.Empty;

            return OperationResult.SuccessResult();
        }


    }
}
