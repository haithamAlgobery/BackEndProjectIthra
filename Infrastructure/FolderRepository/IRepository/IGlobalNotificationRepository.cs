using Domain.Models;
using Infrastructure.DtoModels.DtoGlobalNotifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IGlobalNotificationRepository:IRepository<GlobalNotification>
    {
        Task<IEnumerable<GlobalNotificationDto>> GetAllDtoAsync();
    }
}
