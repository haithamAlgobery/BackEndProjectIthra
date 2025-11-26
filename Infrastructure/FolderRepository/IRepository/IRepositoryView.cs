using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryView :IRepository<Showing>
    {
        Task BulkInsertAsync(IEnumerable<Showing> showings, CancellationToken ct = default);
    }
}
