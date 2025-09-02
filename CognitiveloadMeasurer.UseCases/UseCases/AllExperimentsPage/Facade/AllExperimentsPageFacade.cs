using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;

namespace CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Facade
{
    public class AllExperimentsPageFacade: IAllExperimentsPageFacade
    {
        private readonly IExperimentDtoFactory experimentDtoFactory;
        private readonly IGetExperimentsForResearcherUseCase getExperimentsForResearcherUseCase;
        private readonly ISaveNewExperimentUseCase saveNewExperimentUseCase;
        private readonly IDeleteExperimentUseCase deleteExperimentUseCase;
        private readonly IGetResearcherUseCase getResearcherUseCase;
        private readonly IDataTransferService dataTransferService;

        public AllExperimentsPageFacade(
            IExperimentDtoFactory experimentDtoFactory,
            IGetExperimentsForResearcherUseCase getExperimentsForResearcherUseCase,
            ISaveNewExperimentUseCase saveNewExperimentUseCase,
            IDeleteExperimentUseCase deleteExperimentUseCase,
            IGetResearcherUseCase getResearcherUseCase,
            IDataTransferService dataTransferService
            )
        {
            this.experimentDtoFactory=experimentDtoFactory;
            this.getExperimentsForResearcherUseCase=getExperimentsForResearcherUseCase;
            this.saveNewExperimentUseCase=saveNewExperimentUseCase;
            this.deleteExperimentUseCase=deleteExperimentUseCase;
            this.getResearcherUseCase=getResearcherUseCase;
            this.dataTransferService=dataTransferService;
        }

        public ExperimentDto CreateEmptyExperiment(Guid createdBy)
        {
            return experimentDtoFactory.CreateEmpty(createdBy);
        }

        public async Task<OperationResult> DeleteExperimentAsync(ExperimentDto expDto)
        {
            return await deleteExperimentUseCase.DeleteExperimentAsync(expDto);
        }

        public async Task<OperationResult<List<ExperimentDto>>> GetExperimentsForResearcherAsync(Guid resId)
        {
            return await getExperimentsForResearcherUseCase.ExecuteAsync(resId);
        }

        public async Task<OperationResult<ResearcherDto>> GetResearcherAsync(Guid resId)
        {
            var resDto = await getResearcherUseCase.ExecuteAsync(resId);
            if (!resDto.Success)
                return OperationResult<ResearcherDto>.FailureResult(resDto.Message);
            dataTransferService.DirResearcher = resDto.Data.FullName;
            return resDto;
        }

        public async Task<OperationResult> SaveExperimentAsync(ExperimentDto expDto)
        {
            return await saveNewExperimentUseCase.ExecuteAsync(expDto);
        }


    }
}
