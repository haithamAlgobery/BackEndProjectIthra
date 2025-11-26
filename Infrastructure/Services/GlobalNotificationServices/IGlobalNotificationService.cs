using Infrastructure.DtoModels.DtoGlobalNotifications;
using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.GlobalNotificationServices
{
    public interface IGlobalNotificationService
    {
        Task<IEnumerable<GlobalNotificationDto>> GetAllAsync();
        Task<GlobalNotificationDto?> GetByIdAsync(string id);
        Task<IResultProcessing<GlobalNotificationDto>> CreateAsync(CreateAndUpdateGlobalNotificationDto dto);
        Task<IResultProcessing<GlobalNotificationDto>> UpdateAsync(string id, CreateAndUpdateGlobalNotificationDto dto);
        Task<string?> DeleteAsync(string id);
        Task<int> ReplaysGlobalNotification(string id);



    }
}
