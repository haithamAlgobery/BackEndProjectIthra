using Domain.Models;
using Infrastructure.Data;
using Infrastructure.FolderRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    internal class RepositoryView : Repository<Showing>, IRepositoryView
    {
        public RepositoryView(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }
        public async Task BulkInsertAsync(IEnumerable<Showing> showings, CancellationToken ct = default)
        {
            var list = showings.ToList();
            if (!list.Any()) return;

            await _myAppDB.showings.AddRangeAsync(list, ct);
            await _myAppDB.SaveChangesAsync(ct);

            // لاحقًا: يمكن استبدال هذا ب EFCore.BulkExtensions إذا احتجت أداء أعلى
        }
    }
}
