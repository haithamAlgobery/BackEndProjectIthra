using Domain.Models;
using Infrastructure.DtoModels.DtoRegistry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public  interface IRegistrUserRepository :IRepository<Registry>
    {
        Task<IEnumerable<GetDataRegistryDto>> GetAllDataByUserId(string userId);
        Task<IEnumerable<GetDataRegistryDto>> GetAllDataByUserIdIsRead(string userId,bool isRead);

        Task MarkMessagesAsReadAsync(string userId);

        Task MarkMessageAsReadByIdAsync(Guid id, string userId);
        
        
    }
}
