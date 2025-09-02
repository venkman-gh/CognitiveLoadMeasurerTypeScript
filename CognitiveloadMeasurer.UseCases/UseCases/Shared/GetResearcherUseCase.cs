using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;

namespace CognitiveLoadMeasurer.UseCases.UseCases.Shared
{
    public class GetResearcherUseCase : IGetResearcherUseCase

    {
        private readonly IResearcherRepository researcherRepository;
        private readonly IResearcherDtoFactory researcherDtoFactory;

        public GetResearcherUseCase(IResearcherRepository researcherRepository, IResearcherDtoFactory researcherDtoFactory)
        {
            this.researcherRepository=researcherRepository;
            this.researcherDtoFactory=researcherDtoFactory;
        }

        public async Task<OperationResult<ResearcherDto>> ExecuteAsync(Guid id)
        {
            var r = await researcherRepository.GetByIdAsync(id);
            if (!r.Success)
                return OperationResult<ResearcherDto>.FailureResult(r.Message);
            var result = researcherDtoFactory.Create(r.Data.Id, r.Data.FirstName, r.Data.LastName);
            return OperationResult<ResearcherDto>.SuccessResult(result);
        }

    }
}
