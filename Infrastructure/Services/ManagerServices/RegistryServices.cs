using Domain.Models;
using Infrastructure.ConnectionManagmaint;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoRegistry;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.Services.IManagerServices;
using Infrastructure.Services.NotificationServicesByHeb;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class RegistryServices : IRegistryServices
    {
        private readonly IRegistrUserRepository _registrUserRepository;
        private readonly UserManager<ModelUser> _userManager;
        private readonly IConnectionManager _connectionManager;
        private readonly INotificationServiceByHeb _notificationServiceByHeb;

        public RegistryServices(IRegistrUserRepository registrUserRepository, UserManager<ModelUser> userManager,IConnectionManager connectionManager , INotificationServiceByHeb notificationServiceByHeb)
        {
            _registrUserRepository = registrUserRepository;
            _userManager = userManager;
            _connectionManager = connectionManager;
         _notificationServiceByHeb = notificationServiceByHeb;
        }

      
        public async Task<IResultProcessing<GetDataRegistryDto>> ProcessingCreateNewRegistrUser(CreateNewRegistryDto model)
        {
            var result = new ResultProcessing<GetDataRegistryDto>();

            var user= await _userManager.FindByIdAsync(model.UserId);
            if (user is null)
            {
                result.Message = $" User Id Is Not Found";
                return result;
            }

            // عمل ارسل في مكتبات saginlR
            bool isRead = false;

           if( _connectionManager.IsUserConnected(model.UserId))
            {
                isRead = true;

               await _notificationServiceByHeb.SendNotificationToUserByUserId(model.UserId, model.Title, model.Details);
            }



            Registry newRegistr = new()
            {
                Title=model.Title,
                Details=model.Details,
                UserId=user.Id,
                DateCreated=DateTime.Now,
                IsRead=isRead
            };

           await _registrUserRepository.AddAsync(newRegistr);
            await _registrUserRepository.commandAsync();

         
            result.IsSccess=true;
            result.Data = newRegistr.MapDataRegistr();

            return result;
        }

       
        public async Task<IResultProcessing<IEnumerable<GetDataRegistryDto>>> ProcessingGetAllRegistrsByUserId(string userId, bool? isRead = null)
        {
            var result = new ResultProcessing<IEnumerable<GetDataRegistryDto>>();

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                result.Message = $" User Id Is Not Found";
                return result;
            }


            try
            { 
            if(isRead is null )
                    result.Data=await _registrUserRepository.GetAllDataByUserId(userId);
            else
                    result.Data=await _registrUserRepository.GetAllDataByUserIdIsRead(userId,isRead.Value);
            }
            catch (Exception ex) { 
            
                result.Message = ex.Message;
                return result;
            }
            
            result.IsSccess=true;
            return result ;
        }
       
        public async Task<bool> MarkMessagesAsReadAsync(string userId)
        {
          await _registrUserRepository.MarkMessagesAsReadAsync(userId);

            return true;
        }

        public async Task<string?> ProcessingMarkMessageAsReadByIdAsync(string id, string userId)
        {
            var message = await ProcessingGetMessageById(id);

            if (message is null)
                return " Id Message Is Not Found";

             await  _registrUserRepository.MarkMessageAsReadByIdAsync(message.Id, userId);


            return string.Empty;
        }

        private async Task<Registry> ProcessingGetMessageById(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {

                return await _registrUserRepository.GetByIdAsync(Id);
            }
            catch (Exception ex)
            {
                return null;
            }

        }

    }
}
