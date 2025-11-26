using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepository<T> where T : class
    {
        T GetById(object id);

        List<T> GetAll();

        T Add(T entity);
        bool Update(T entity);
        bool Delete(object id);

        Task<T> GetRowDefault();
        Task<T> GetByIdAsync(object id);

        Task<List<T>> GetAllAsync();

        Task<T> AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(object id);
        Task commandAsync();
    }
}
