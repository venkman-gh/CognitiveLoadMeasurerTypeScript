using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.Domain;

namespace CognitiveLoadMeasurer.UseCases.Factories.Dtos
{

    public class ExperimentDtoFactory : IExperimentDtoFactory
    {
        private readonly IExperimentTaskDtoFactory experimentTaskDtoFactory;
        private readonly IParticipantExperimentDtoFactory participantExperimentDtoFactory;
        private readonly IShapeImageDtoFactory shapeImageDtoFactory;
        private readonly IResearcherDtoFactory researcherDtoFactory;

        public ExperimentDtoFactory(
            IExperimentTaskDtoFactory experimentTaskDtoFactory,
            IParticipantExperimentDtoFactory participantExperimentDtoFactory,
            IShapeImageDtoFactory shapeImageDtoFactory,
            IResearcherDtoFactory researcherDtoFactory
            )
        {
            this.experimentTaskDtoFactory = experimentTaskDtoFactory;
            this.participantExperimentDtoFactory = participantExperimentDtoFactory;
            this.shapeImageDtoFactory = shapeImageDtoFactory;
            this.researcherDtoFactory=researcherDtoFactory;
        }

        //BLANK
        public ExperimentDto CreateEmpty(Guid createdBy)
        {
            return new ExperimentDto
            {
                ExperimentId = Guid.NewGuid(),
                Title = string.Empty,
                Description = string.Empty,
                DebriefingDescription = string.Empty,
                GridComplexityBaselineSize = CoreConstants.GridComplexityBaselineSize,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false,
                RandomizeTasks = false,
                ExperimentTasksDto = new List<ExperimentTaskDto>(),
                ParticipantsInExperimentDto = new List<ParticipantExperimentDto>()
            };
        }


        // BASIC
        public ExperimentDto CreateBasic(Experiment experiment)
        {
            return new ExperimentDto
            {
                ExperimentId = experiment.Id,
                Title = experiment.Title,
                Description = experiment.Description,
                DebriefingDescription = experiment.DebriefingDescription,
                GridComplexityBaselineSize = experiment.GridComplexityBaselineSize,
                CreatedBy = experiment.CreatedBy,
                CreatedAt = experiment.CreatedAt,
                IsCompleted = experiment.IsCompleted,
                RandomizeTasks = experiment.RandomizeTasks,
                ExperimentTasksDto = new(),
                ParticipantsInExperimentDto = new()
            };
        }

        // CORE
        public ExperimentDto CreateCore(Experiment experiment)
        {
            return new ExperimentDto
            {
                ExperimentId = experiment.Id,
                Title = experiment.Title,
                Description = experiment.Description,
                DebriefingDescription = experiment.DebriefingDescription,
                GridComplexityBaselineSize = experiment.GridComplexityBaselineSize,
                CreatedBy = experiment.CreatedBy,
                CreatedAt = experiment.CreatedAt,
                CreatorDto = researcherDtoFactory.Create(experiment.Creator.Id, experiment.Creator.FirstName, experiment.Creator.LastName),               
                IsCompleted = experiment.IsCompleted,
                RandomizeTasks = experiment.RandomizeTasks,
                ExperimentTasksDto = experiment.ExperimentTasks?
                    .Select(et => experimentTaskDtoFactory.CreateBasic(et.Id, et.ExperimentId, et.TaskConfigurationId)).ToList(),
                ParticipantsInExperimentDto = experiment.ParticipantsInExperiment?
                    .Select(pe => participantExperimentDtoFactory.Create(pe.Id, pe.ParticipantId, pe.ExperimentId, pe.ParticipantTasks)).ToList()
            };
        }


        // FULL
        public ExperimentDto CreateFull(Experiment experiment)
        {
            if (experiment == null)
                throw new ArgumentNullException(nameof(experiment));

            return CreateFull(
                experiment.Id,
                experiment.Title,
                experiment.Description,
                experiment.DebriefingDescription,
                experiment.GridComplexityBaselineSize,
                experiment.CreatedBy,
                experiment.CreatedAt,
                experiment.RandomizeTasks,
                experiment.ExperimentTasks,
                experiment.ParticipantsInExperiment
            );
        }

        private ExperimentDto CreateFull(Guid id, string title, string description, string debriefingDescription, int maxGridSize, Guid createdBy, DateTime createdAt, bool randomizeTasks,
                                    List<ExperimentTask> experimentTasks,
                                    List<ParticipantExperiment> participantsInExperiment)
        {
            var shapeImageDtos = experimentTasks
                .Where(et => et.TaskConfiguration?.TaskConfigurationShapeImages != null)
                .SelectMany(et => et.TaskConfiguration.TaskConfigurationShapeImages)
                .Where(tcs => tcs.ShapeImage != null)
                .Select(tcs => new
                {
                    tcs.ShapeImage.Id,
                    Dto = shapeImageDtoFactory.Create(
                        tcs.ShapeImage.Id,
                        tcs.ShapeImage.FileName,
                        tcs.ShapeImage.Data,
                        tcs.ShapeImage.FileExtension
                    )
                })
                .ToDictionary(x => x.Id, x => x.Dto);

            return new ExperimentDto
            {
                ExperimentId = id,
                Title = title,
                Description = description,
                DebriefingDescription = debriefingDescription,
                GridComplexityBaselineSize = maxGridSize,
                CreatedBy = createdBy,
                CreatedAt = createdAt,
                IsCompleted = false,
                RandomizeTasks = randomizeTasks,
                ExperimentTasksDto = experimentTasks.Select(et =>
                    experimentTaskDtoFactory.CreateWithTaskConfiguration(
                        et.Id,
                        et.ExperimentId,
                        et.TaskConfigurationId,
                        et.TaskConfiguration
                    )
     ).ToList(),

                ParticipantsInExperimentDto = participantsInExperiment
         .Select(pe => participantExperimentDtoFactory.Create(
             pe.Id,
             pe.ParticipantId,
             pe.ExperimentId,
             pe.ParticipantTasks
         ))
         .ToList()
            };

        }


    }
}

