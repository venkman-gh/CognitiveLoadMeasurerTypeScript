using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CognitiveLoadMeasurer.Infrastructure.Repository
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _context;
        protected DbSet<T> DbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            DbSet = _context.Set<T>();
        }

        public async Task<T> CreateAsync(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            try
            {
                // Check if the entity is already tracked
                var trackedEntity = await DbSet.FindAsync(entity.Id);
                if (trackedEntity != null)
                {
                    return trackedEntity; // Return the tracked instance
                }

                // Otherwise, add the new entity
                DbSet.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (DbUpdateException dbEx)
            {
                var baseException = dbEx.GetBaseException();
                var message = baseException?.Message ?? dbEx.Message;

                Debug.WriteLine("❌ DbUpdateException occurred while saving entity:");
                Debug.WriteLine("→ Exception Message: " + dbEx.Message);
                Debug.WriteLine("→ Inner/Base Exception: " + message);
                Debug.WriteLine("→ Entity Type: " + typeof(T).Name);
                Debug.WriteLine("→ Entity ID: " + entity.Id);

                throw new InvalidOperationException(
                    $"Save failed for entity {typeof(T).Name} with ID {entity.Id}. Reason: {message}", dbEx);
            }
        }

        public async Task<bool> DeleteAsync(T entity)
        {
            try
            {
                DbSet.Remove(entity);
                var res = await _context.SaveChangesAsync();
                return res > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the entity: " + ex.Message);
            }
        }

        public IQueryable<T> GetAll()
        {
            return DbSet.AsQueryable();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<T?> GetSingleAsync(Guid id)
        {
            return await DbSet.FindAsync(id);
        }


        public async Task<bool> UpdateAsync(T entity)
        {
            try
            {
                var dbEntityEntry = _context.Entry(entity);
                dbEntityEntry.State = EntityState.Modified;
                var res = await _context.SaveChangesAsync();
                return res > 0;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task CreateRangeAsync(IEnumerable<T> entities)
        {
            if (entities == null || !entities.Any())
            {
                throw new ArgumentException("The collection of entities cannot be null or empty.", nameof(entities));
            }

            try
            {
                // Add entities in bulk
                await DbSet.AddRangeAsync(entities);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while saving multiple entities: " + ex.Message);
            }
        }



        public async Task DeleteRangeAsync(IEnumerable<T> entities)
        {
            if (entities == null || !entities.Any())
            {
                throw new ArgumentException("The collection of entities cannot be null or empty.", nameof(entities));
            }

            try
            {
                // Remove entities in bulk
                DbSet.RemoveRange(entities);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting multiple entities: " + ex.Message);
            }
        }


        public void Detach(T entity)
        {
            _context.Entry(entity).State = EntityState.Detached;
            foreach (var entry in _context.ChangeTracker.Entries().ToList())
            {
                entry.State = EntityState.Detached;
            }

        }



    }
}
