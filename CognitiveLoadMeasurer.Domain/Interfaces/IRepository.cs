namespace CognitiveLoadMeasurer.Domain.Interfaces
{
    public interface IRepository<T>
    {
        IQueryable<T> GetAll();

        Task<List<T>> GetAllAsync(); // Change to List<T> for consistency
        Task<T?> GetSingleAsync(Guid id); // Removed includes for simplicity

        Task<T> CreateAsync(T entity);
        Task CreateRangeAsync(IEnumerable<T> entities);
        Task DeleteRangeAsync(IEnumerable<T> entities);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(T entity);

        void Detach(T entity);
      //  void UpdateContext<T,P>(T entity, P dto);
    }

}
