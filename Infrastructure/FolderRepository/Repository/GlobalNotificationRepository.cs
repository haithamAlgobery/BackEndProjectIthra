using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoGlobalNotifications;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class GlobalNotificationRepository: Repository<GlobalNotification>, IGlobalNotificationRepository
    {
        protected  MyAppDBContext _myAppDB;

        public GlobalNotificationRepository(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public async Task<IEnumerable<GlobalNotificationDto>> GetAllDtoAsync()
        {
            return await _myAppDB.GlobalNotifications
                                 .OrderByDescending(n => n.DateCreated)
                                 .Select(n => n.MapDataGlobalNotfication()).ToListAsync();
        }


    }
}
