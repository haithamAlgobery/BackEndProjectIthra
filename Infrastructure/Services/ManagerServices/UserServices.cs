using Azure.Core;
using Infrastructure.ConnectionManagmaint;
using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.Helpers;
using Infrastructure.ManagmentFiles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class UserServices : IUserServices
    {
        private readonly AppSettings _settings;

        public UserServices(UserManager<ModelUser> userManager, RoleManager<IdentityRole> roleManager, IManagerFiles managerFiles,IOptions<AppSettings> options, IRepositoryContent repositoryContent,IConnectionManager connectionManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _managerFiles = managerFiles;
            _repositoryContent = repositoryContent;
            _connectionManager = connectionManager;
            _settings = options.Value;
        }
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IRepositoryContent _repositoryContent;
        private readonly IConnectionManager _connectionManager;

        public UserManager<ModelUser> _userManager { get; }
        public IManagerFiles _managerFiles { get; }

        public async Task<DtoGetUser> ProcessingGetUserByEmail(string email)
        {
            var getuser=await _userManager.FindByEmailAsync(email);
            if (getuser is null)
                return null;

            return getuser.MapToDataUser();
        }

        public async Task<DtoGetUser> ProcessingGetUserById(string id)
        {
            var getuser = await _userManager.FindByIdAsync(id);
            if (getuser is null)
                return null;

            return getuser.MapToDataUser();
        }

        public async Task<DtoGetUser> ProcessingGetUserByUserName(string userName)
        {
            var getuser = await _userManager.FindByNameAsync(userName);
            if (getuser is null)
                return null;
            return getuser.MapToDataUser();
        }
        public async Task<IResultProcessing<IEnumerable<DtoGetUser>>> ProcessingGetBrowsingUsers(DtoModelBrowsingUser model)
        {
            var result= new ResultProcessing<IEnumerable<DtoGetUser>>();

           

            if (!string.IsNullOrWhiteSpace(model.Roles))
            {
                bool roleExists = await _roleManager.RoleExistsAsync(model.Roles);
                if (!roleExists)
                {
                    result.Message = "Role Is Invalid ";
                    return result;
                }
            }


            result.Data=await GetDataBrowsingUsers(model);
            result.IsSccess = true;
            return result;

          }


   
        public async Task<IResultProcessing<DtoGetUser>> ProcessingChangePassword(DtoChangePasswordByAdmin model)
        {
           var result= new ResultProcessing<DtoGetUser>();
            var getuser = await _userManager.FindByIdAsync(model.UserId);

            if (getuser is null)
            {
                result.Message = "User Id Not Found";
                return result;
            }

         var token = await _userManager.GeneratePasswordResetTokenAsync(getuser);


            var resultChangePassword = await _userManager.ResetPasswordAsync(getuser, token, model.NewPassword);
           
            if (!resultChangePassword.Succeeded)
            {
                // تجميع جميع رسائل الخطأ
                var errors = string.Join(", ", resultChangePassword.Errors.Select(e => e.Description));
                result.Message = $"Password change failed: {errors}";
                return result;
            }

            result.IsSccess = true;
            result.Data = getuser.MapToDataUser();
           
            return result;

        }



        public async Task<IResultProcessing<DtoGetUser>> ProcessingChangeActive(DtoChangeActiveUser model)
        {
            var result = new ResultProcessing<DtoGetUser>();
            var getuser = await _userManager.FindByIdAsync(model.UserId);

            if (getuser is null)
            {
                result.Message = "User Id Not Found";
                return result;
            }

            result.Data = getuser.MapToDataUser();
            result.IsSccess = true;

            if (getuser.MyIsActive == model.IsActive)
            {
                result.Message = " Is Already User Active Equle Input Actived";
                return result;
            }

            getuser.MyIsActive = !getuser.MyIsActive;

            await _userManager.UpdateAsync(getuser);

            return result;
            
        }

        public async Task<string> ProcessingDeletedUserByUserId(string userId,string path)
        {
            var getuser = await _userManager.FindByIdAsync(userId);

            if (getuser is null)
            {
                return  "User Id Not Found";
            
            }

            if (!string.IsNullOrEmpty(getuser.UrlImage))
            {
                // Deleted Image

              await _managerFiles.DeleteFile(getuser.UrlImage, path);  
            }

            await _userManager.DeleteAsync(getuser);
            return string.Empty;

        }

        private async Task<IEnumerable<DtoGetUser>> GetDataBrowsingUsers(DtoModelBrowsingUser model)
        {

            // نبدأ بجلب جميع المستخدمين كـ IQueryable لكي نتمكن من التصفية عليهم
            var query = _userManager.Users.AsQueryable();

            // 1) التصفية بالكلمة المفتاحية إذا كانت موجودة
            if (!string.IsNullOrWhiteSpace(model.SearchKey))
            {
                string keyword = model.SearchKey.ToLower();

                query = query.Where(u =>
                    u.UserName.ToLower().Contains(keyword) ||
                    u.FirstName.ToLower().Contains(keyword) ||
                    u.LastName.ToLower().Contains(keyword) ||
                    u.Email.ToLower().Contains(keyword) ||
                    u.PhoneNumber.Contains(keyword));

            }

            // 2) التصفية بالحالة (نشط/غير نشط) إذا كانت القيمة غير null
            if (model.IsActive.HasValue)
            {
                query = query.Where(u => u.MyIsActive == model.IsActive.Value);
            }

            // 3) التصفية بالصلاحية (Role) إذا تم تحديدها
            if (!string.IsNullOrWhiteSpace(model.Roles))
            {

                // نحدد المستخدمين الذين لديهم هذه الصلاحية
                var usersInRole = await _userManager.GetUsersInRoleAsync(model.Roles);
                var userIdsInRole = usersInRole.Select(u => u.Id).ToList();

                query = query.Where(u => userIdsInRole.Contains(u.Id));

            }

            // 4) تطبيق الـ Skip و Take (التقسيم)
            query = query.OrderByDescending(u => u.DateCreated).Skip(model.Spik * model.Take).Take(model.Take);


            // تنفيذ الاستعلام وإرجاع النتيجة
            return await query.Select(u => u.MapToDataUser()).ToListAsync();
        }




        public async Task<IResultProcessing<DtoGetUser>> UpdateDataUser(DtoUpdateDataUser model)
        {
            var result = new ResultProcessing<DtoGetUser>();
            ModelUser? user = await _userManager.FindByIdAsync(model.UserId!);
            if (user == null)
            {
                result.Message = $"User Id Not Found ";
                return result;
            }
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Details = model.Details;

            await _userManager.UpdateAsync(user);

            var rolesList = await _userManager.GetRolesAsync(user);
            result.Data = MappingData.MapToDataUser(user);

            result.Data.Roles = rolesList.ToList();
            result.IsSccess = true;

            return result;
        }
        public async Task<IResultProcessing<DtoGetUser>> ProcessingUpdateImage(DtoUpdateImage model)
        {
            var result = new ResultProcessing<DtoGetUser>();

            ModelUser? user = await _userManager.FindByIdAsync(model.UserId!);

            if (user == null)
            {
                result.Message = $"User Id Not Found ";
                return result;
            }



            if (!await _managerFiles.CheckFileIsImage(model.FileIamge))
            {
                result.Message = "File is not a valid image.";
                return result;
            }


            if (!await _managerFiles.CheckFileMaxSizeMB(model.FileIamge, _settings.Sizes.SizeImage))
            {
                result.Message = $"File size exceeds {_settings.Sizes.SizeImage}MB.";
                return result;
            }

            if (!string.IsNullOrEmpty(user.UrlImage))
            {
                //Delete Old Image
                await _managerFiles.DeleteFile(user.UrlImage, model.RootPath!);
            }

            ////upload Image New
            string NameFile = DateTime.Now.ToString("yyyyMMddHHmmssff") + model.FileIamge.FileName;


            user.UrlImage = NameFile;
            await _managerFiles.UploadFile(NameFile, model.FileIamge!, model.RootPath!);


            await _userManager.UpdateAsync(user);

            var rolesList = await _userManager.GetRolesAsync(user);
            result.Data = MappingData.MapToDataUser(user);

            result.Data.Roles = rolesList.ToList();
            result.IsSccess = true;

            return result;
        }

        public async Task<DtoGetUser> GetMeData(string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);


            var rolesList = await _userManager.GetRolesAsync(user!);

            var ModelDtoUser = MappingData.MapToDataUser(user!);
            ModelDtoUser.Roles = rolesList.ToList();
            return ModelDtoUser;

        }

        public async Task<string> ChangePasswordMe(DtoChangePassword model, string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            var passwordCheck = await _userManager.CheckPasswordAsync(user, model.CurrentPassword);

            if (!passwordCheck)
                return ("Current password is incorrect.");

            // محاولة تغيير كلمة المرور
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                // تجميع جميع رسائل الخطأ
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return ($"Password change failed: {errors}");
            }

            return string.Empty;
        }

        public async Task<IResultProcessing<ViewUserDto>> ViewUser(string userName)
        {
            var result = new ResultProcessing<ViewUserDto>();
            var getuser = await _userManager.FindByNameAsync(userName);
            if (getuser == null) 
            {
                result.Message = "user name not found";
                return result;
            }

            result.Data = new ViewUserDto
            {
                UserData = getuser.MapTheShortDetailsUser(),
                ContentCount = await _repositoryContent.GetContentCountByUserId(getuser.Id),
                IsConnected=_connectionManager.IsUserConnected(getuser.Id),
            };

            result.IsSccess = true;
           return result;
        }

     

    }
}
