using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryResource : Repository<Resource>, IRepositoryResource
    {
        public RepositoryResource(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }

        public async Task<IEnumerable<DtoGetResource>> GetResourceByIdContent(Guid ContentId)
        {
         return await _myAppDB.Resources.Where(r=>r.ContentId==ContentId).Select(r=> new DtoGetResource {
             Title=r.Title,
             ContentId=r.ContentId.ToString(),
              Url=r.Url,
              Id=r.Id.ToString(),
              Details=r.Details
           
         }).ToListAsync();

        }

        public async Task<Resource> GetResourceByIdWithContent(Guid id)
        {
            return await _myAppDB.Resources.Include(c=>c.Content).Where(r=>r.Id==id).FirstAsync();
        }
    }
}
