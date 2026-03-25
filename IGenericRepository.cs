using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PersonasCRUD
{
    public interface IGenericRepository<T> where T : class
    {
        // CRUD básico
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);

        // Utilidades
        Task<bool> ExistsAsync(int id);
        Task<int> CountAsync();
        Task<IEnumerable<T>> FindAsync(Func<T, bool> predicate);
    }
}
