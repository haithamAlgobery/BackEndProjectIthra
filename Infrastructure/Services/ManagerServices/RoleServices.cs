using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoRole;
using Infrastructure.Helpers;
using Infrastructure.Services.IManagerServices;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class RoleServices :IRoleServices
    {

        public RoleServices(UserManager<ModelUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        private readonly RoleManager<IdentityRole> _roleManager;
        

        public UserManager<ModelUser> _userManager { get; }


        
        public async Task<IResultProcessing<IEnumerable<DtoUserRolesResult>>> ProcessingGetUserRolesAsync(string userId)
        {
            var result=new ResultProcessing<IEnumerable<DtoUserRolesResult>>();
            // جلب المستخدم من UserManager
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                result.Message = "User Id Not Found";
                return result;
            }

            // جلب جميع الصلاحيات المتوفرة في النظام
            var allRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

            // جلب الصلاحيات الخاصة بالمستخدم
            var userRoles = await _userManager.GetRolesAsync(user);

            // بناء النتيجة بحيث لكل صلاحية نحدد إذا كانت موجودة عند المستخدم أم لا
            var getRolsUser = allRoles.Select(role => new DtoUserRolesResult
            {
                RoleName = role!,
                HasRole = userRoles.Contains(role!)
            });


            result.Data = getRolsUser;
            result.IsSccess = true;
            return result;
        }

        public async Task<IEnumerable<DtoGetRole>> GetAllRoleAsync()
        {
           return await _roleManager.Roles.Select(r => r.MapDataRole()).ToListAsync();
        }


        public async Task<IResultProcessing<IEnumerable<DtoGetRole>>> GetRoleUserByUserId(string userId)
        {

            var result = new ResultProcessing<IEnumerable<DtoGetRole>>();
            // جلب المستخدم من UserManager
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                result.Message = "User Id Not Found";
                return result;
            }
            // 1- جلب أسماء الصلاحيات للمستخدم
            var roleNames = await _userManager.GetRolesAsync(user);

            // 2- تحويلها إلى IdentityRole باستخدام RoleManager
            var roles = new List<DtoGetRole>();

            foreach (var roleName in roleNames)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role != null)
                    roles.Add(role.MapDataRole());
            }

            result.Data = roles;
            result.IsSccess = true;

            return result;
        }

        public async Task<IResultProcessing<string>> ProcessingAddRoleNew(string userId, string roleName)
        {
            var result = new ResultProcessing<string>();
            // جلب المستخدم من UserManager
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null || !await _roleManager.RoleExistsAsync(roleName))
            {
                result.Message = "Invalid User Or Role";
                return result;
            }

            if (await _userManager.IsInRoleAsync(user, roleName)) {

                result.Message = "User Already Assigned To This Role";
                return result;
            }
            var resultAddRole= await _userManager.AddToRoleAsync(user, roleName);

            if (!resultAddRole.Succeeded) {

                result.Message = "Sonething Went Wrong";
                return result;
            }
            
            result.IsSccess = true;
            result.Data = roleName;
            return result;

        }

        public async Task<IResultProcessing<string>> ProcessingDeleteRole(string userId, string roleName)
        {
            var result = new ResultProcessing<string>();
            // جلب المستخدم من UserManager
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null || !await _roleManager.RoleExistsAsync(roleName))
            {
                result.Message = "Invalid User Or Role";
                return result;
            }

            if (!await _userManager.IsInRoleAsync(user, roleName))
            {

                result.Message = "User Already  Not Assigned To This Role";
                return result;
            }
            var resultAddRole = await _userManager.RemoveFromRoleAsync(user, roleName);

            if (!resultAddRole.Succeeded)
            {

                result.Message = "Sonething Went Wrong";
                return result;
            }

            result.IsSccess = true;
            result.Data = roleName;
            return result;

        }
    }
}
