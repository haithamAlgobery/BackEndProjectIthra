using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoFile;
using Infrastructure.DtoModels.DtoPublic;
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
    public class RepositoryFile : Repository<Files>, IRepositoryFile
    {
        public RepositoryFile(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }

        public async Task<Files> GetFileByIdWithContent(Guid id)
        {
            return await _myAppDB.Files.Include(c => c.Content).Where(r => r.Id == id).FirstAsync();
        }

        public async Task<IEnumerable<DtoGetFile>> GetFilesByIdContent(Guid ContentId)
        {
            return await _myAppDB.Files.Where(r => r.ContentId == ContentId).Select(r => MappingData.MapThtDataFile(r)).ToListAsync();
        }

    }
}
