using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoRegistry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IRegistryServices
    {
        Task<IResultProcessing<GetDataRegistryDto>> ProcessingCreateNewRegistrUser(CreateNewRegistryDto model);
        Task<IResultProcessing<IEnumerable<GetDataRegistryDto>>> ProcessingGetAllRegistrsByUserId(string userId, bool? isRead = null);
        Task<bool> MarkMessagesAsReadAsync(string userId);

        Task<string?> ProcessingMarkMessageAsReadByIdAsync(string id, string userId);
    }
}
