using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoRole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IRoleServices
    {
        Task<IResultProcessing<IEnumerable<DtoUserRolesResult>>> ProcessingGetUserRolesAsync(string userId);
        Task<IEnumerable<DtoGetRole>> GetAllRoleAsync();
        Task<IResultProcessing<IEnumerable<DtoGetRole>>> GetRoleUserByUserId(string userId);
        Task<IResultProcessing<string>> ProcessingAddRoleNew(string userId, string roleName);
        Task<IResultProcessing<string>> ProcessingDeleteRole(string userId, string roleName);
    
    }
}
