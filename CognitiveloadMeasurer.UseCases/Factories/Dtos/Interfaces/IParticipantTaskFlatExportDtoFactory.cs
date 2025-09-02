using CognitiveloadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;

namespace CognitiveloadMeasurer.UseCases.Factories.Dtos.Interfaces
{
    public interface IParticipantTaskFlatExportDtoFactory
    {
        ParticipantTaskFlatExportDto Create(
             Guid participantId,
             string participantName,
             ParticipantTaskDto task,
             TaskConfigurationDto taskConfigDto,
             ExperimentDto expDto);
    }
}
