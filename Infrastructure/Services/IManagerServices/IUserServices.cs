using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IUserServices
    {
        Task<DtoGetUser> ProcessingGetUserById(string id);
        Task<DtoGetUser> ProcessingGetUserByUserName(string userName);

        Task<DtoGetUser> ProcessingGetUserByEmail(string email);

        Task<IResultProcessing< IEnumerable<DtoGetUser>>> ProcessingGetBrowsingUsers(DtoModelBrowsingUser model);
        Task<IResultProcessing<DtoGetUser>> ProcessingChangePassword(DtoChangePasswordByAdmin model);

        Task<IResultProcessing<DtoGetUser>> ProcessingChangeActive(DtoChangeActiveUser model);

        Task<string> ProcessingDeletedUserByUserId(string userId,string path);


        Task<IResultProcessing<DtoGetUser>> UpdateDataUser(DtoUpdateDataUser model);

        Task<IResultProcessing<DtoGetUser>> ProcessingUpdateImage(DtoUpdateImage model);

        public Task<DtoGetUser> GetMeData(string Id);
        public Task<string> ChangePasswordMe(DtoChangePassword model, string Id);

        Task<IResultProcessing<ViewUserDto>> ViewUser(string userName);

    }
}
