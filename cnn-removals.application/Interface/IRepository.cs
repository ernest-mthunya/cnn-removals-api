using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace cnn_removals.application.Interface
{
    public interface IRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task SaveChangesAsync();
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(object id);
    }
}

