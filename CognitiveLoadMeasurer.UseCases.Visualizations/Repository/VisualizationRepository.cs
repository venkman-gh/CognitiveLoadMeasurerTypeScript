using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs;
using CognitiveLoadMeasurer.UseCases.Visualizations.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace CognitiveLoadMeasurer.UseCases.Visualizations.Repository
{
    public class VisualizationRepository : IVisualizationRepository
    {
        private readonly IRepository<Visualization> repository;
        private readonly IVisualizationFactory visualizationFactory;
        private readonly IVisualizationDtoFactory visualizationDtoFactory;

        public VisualizationRepository
            (
            IRepository<Visualization> repository,
            IVisualizationFactory visualizationFactory,
            IVisualizationDtoFactory visualizationDtoFactory
            )
        {
            this.repository = repository;
            this.visualizationFactory = visualizationFactory;
            this.visualizationDtoFactory = visualizationDtoFactory;
        }

        public async Task<List<Visualization>> GetAllAsync()
        {
            try
            {
                return await repository.GetAll().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving visualizations: " + ex.Message);
            }
        }

        public async Task<List<VisualizationDto>> GetAllVisualizationDtosAsync()
        {
            var selections = await GetAllAsync();
            return selections.Select(s =>
                visualizationDtoFactory.Create(
                    s.Id,
                    s.Name,
                    s.Description,
                    s.VisualizationType)).ToList();
        }


        public async Task<Visualization?> GetByIdAsync(Guid id, bool trackChanges = true)
        {
            try
            {
                return await repository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the visualization selection with ID {id}: " + ex.Message);
            }
        }

        public async Task<VisualizationDto> GetVisualizationDtoByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new KeyNotFoundException("Id cannot be empty");
            }

            var selection = await GetByIdAsync(id);

            if (selection == null)
            {
                throw new KeyNotFoundException($"Visualization selection with ID {id} not found.");
            }

            var test = visualizationDtoFactory.Create(
                selection.Id,
                selection.Name,
                selection.Description,
                selection.VisualizationType);
            return test;
        }

        public async Task<Visualization> SaveAsync(VisualizationDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "DTO cannot be null.");
            }
            Visualization visualization = await GetByIdAsync(dto.VisualizationDtoId);
            if (visualization == null)
            {
                throw new ArgumentNullException(nameof(dto), $"No VisualizationSelection found based on guid {dto.VisualizationDtoId}.");
            }
            var selection = visualizationFactory.Create(
                dto.VisualizationDtoId != Guid.Empty ? dto.VisualizationDtoId : Guid.NewGuid(),
                dto.Name,
                dto.Description,
                dto.VisualizationType
                );

            try
            {
                return await repository.CreateAsync(selection);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while saving the visualization selection: " + ex.Message);
            }
        }

        public async Task SaveAllAsync(List<VisualizationDto> dtos)
        {
            if (dtos == null || !dtos.Any())
            {
                throw new ArgumentException("The list of DTOs cannot be null or empty.", nameof(dtos));
            }
            var existingVisualizations = await GetAllAsync();
            var visualizations = dtos.Select(dto =>
            {
                var existingVisualization = existingVisualizations.FirstOrDefault(s => s.Id == dto.VisualizationDtoId);
                if (existingVisualization == null)
                {
                    throw new KeyNotFoundException($"Visualization with ID {dto.VisualizationDtoId} not found.");
                }

                // Use the factory to create the updated selection
                return visualizationFactory.Create(
                    dto.VisualizationDtoId != Guid.Empty ? dto.VisualizationDtoId : Guid.NewGuid(),
                    dto.Name,
                    dto.Description,
                    dto.VisualizationType
                );
            }).ToList();

            try
            {
                // Clear existing selections in the database
                await repository.DeleteRangeAsync(existingVisualizations);

                // Save all new selections in a batch
                await repository.CreateRangeAsync(visualizations);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while saving the visualization : " + ex.Message);
            }
        }


        public async Task<bool> UpdateAsync(VisualizationDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "DTO cannot be null.");
            }

            var existingVisualization = await repository.GetSingleAsync(dto.VisualizationDtoId);
            if (existingVisualization == null)
            {
                throw new KeyNotFoundException($"Visualization selection with ID {dto.VisualizationDtoId} was not found.");
            }

            existingVisualization.Name = dto.Name;
            existingVisualization.Description = dto.Description;

            try
            {
                return await repository.UpdateAsync(existingVisualization);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the visualization : " + ex.Message);
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var existingEntity = await repository.GetSingleAsync(id);
                if (existingEntity == null)
                {
                    return false;
                }
                return await repository.DeleteAsync(existingEntity);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while deleting the visualization with ID {id}: " + ex.Message);
            }
        }




    }
}

