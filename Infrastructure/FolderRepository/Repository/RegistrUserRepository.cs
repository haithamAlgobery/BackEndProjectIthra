using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoRegistry;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RegistrUserRepository : Repository<Registry>, IRegistrUserRepository
    {
        public RegistrUserRepository(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;

        }

        public MyAppDBContext _myAppDB { get; }

        public async Task<IEnumerable<GetDataRegistryDto>> GetAllDataByUserId(string userId)
        {
          return await _myAppDB.Registries.Where(r=>r.UserId==userId).OrderByDescending(r => r.DateCreated).Select(r => r.MapDataRegistr()).ToListAsync();
        }

        public async Task<IEnumerable<GetDataRegistryDto>> GetAllDataByUserIdIsRead(string userId,bool isRead)
        {
            return await _myAppDB.Registries.Where(r => r.UserId == userId && r.IsRead==isRead).Select(r => r.MapDataRegistr()).ToListAsync();
        }


      
        public async Task MarkMessagesAsReadAsync(string userId)
        {
              await _myAppDB.Registries
                .Where(r => r.UserId == userId && !r.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.IsRead, true));
        }

        public async Task MarkMessageAsReadByIdAsync(Guid id, string userId)
        {
            var message = await _myAppDB.Registries
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (message != null && !message.IsRead)
            {
                message.IsRead = true;
                await _myAppDB.SaveChangesAsync();
            }
        }

    }
}
