using System.Collections.Generic;
using System.Threading.Tasks;

namespace ImageEditor.Core.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        // Додаємо ?, бо об'єкт може не існувати в БД
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}