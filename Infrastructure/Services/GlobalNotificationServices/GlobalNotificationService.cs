using Domain.Models;
using Infrastructure.DtoModels.DtoGlobalNotifications;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.Hubs;
using Infrastructure.Services.NotificationServicesByHeb;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.GlobalNotificationServices
{
    public class GlobalNotificationService : IGlobalNotificationService
    {
        private readonly IGlobalNotificationRepository _globalNotificationRepository;
        private readonly INotificationServiceByHeb _notificationServiceByHeb;

        public GlobalNotificationService(IGlobalNotificationRepository globalNotificationRepository, INotificationServiceByHeb notificationServiceByHeb)
        {
            _globalNotificationRepository = globalNotificationRepository;
           _notificationServiceByHeb = notificationServiceByHeb;
        
          
        }
        public async Task<IResultProcessing<GlobalNotificationDto>> CreateAsync(CreateAndUpdateGlobalNotificationDto dto)
        {
          var result =new ResultProcessing<GlobalNotificationDto>();

            GlobalNotification newNotif = new()
            {
                Title=dto.Title,
                Message=dto.Message,
                ReplaysCount=1
            };
            
            await _notificationServiceByHeb.SendNotificationToAll(dto.Title, dto.Message);

            await _globalNotificationRepository.AddAsync(newNotif);
            await _globalNotificationRepository.commandAsync();

            result.IsSccess=true;
            result.Data=newNotif.MapDataGlobalNotfication();
            return result;
        }

        public async Task<IEnumerable<GlobalNotificationDto>> GetAllAsync()
        {
           return await _globalNotificationRepository.GetAllDtoAsync();
        }

        public async Task<GlobalNotificationDto?> GetByIdAsync(string id)
        {
            var getGlobaNotif= await ProcessingGetGlobalNotificationById(id);

            return getGlobaNotif is not null ? getGlobaNotif.MapDataGlobalNotfication() : null;
        }

        public async Task<IResultProcessing<GlobalNotificationDto>> UpdateAsync(string id, CreateAndUpdateGlobalNotificationDto dto)
        {
            var result = new ResultProcessing<GlobalNotificationDto>();

            GlobalNotification? oldData = await ProcessingGetGlobalNotificationById(id);
            if (oldData is null) 
            {
                result.Message = "Is Id Global Notification Not Found";
                return result;
            }

            oldData.Title=dto.Title;
            oldData.Message=dto.Message;

            await _globalNotificationRepository.UpdateAsync(oldData);
            await _globalNotificationRepository.commandAsync();

            result.Data=oldData.MapDataGlobalNotfication();
            result.IsSccess = true;
            return result;
        }


     
        public async Task<string?> DeleteAsync(string id)
        {
            GlobalNotification? oldData = await ProcessingGetGlobalNotificationById(id);
            if (oldData is null)
            {
               return "Is Id Global Notification Not Found";
            }
            
            await _globalNotificationRepository.DeleteAsync(oldData.Id);
            await _globalNotificationRepository.commandAsync();

            return string.Empty;
        }

        public async Task<int> ReplaysGlobalNotification(string id)
        {
            GlobalNotification? oldData = await ProcessingGetGlobalNotificationById(id);

            if (oldData is null)
               return -1;

            await _notificationServiceByHeb.SendNotificationToAll(oldData.Title, oldData.Message);

            oldData.ReplaysCount += 1;
            oldData.DateCreated= DateTime.Now;

            await _globalNotificationRepository.UpdateAsync(oldData);
            await _globalNotificationRepository.commandAsync();

            
            return oldData.ReplaysCount;
        }

        private async Task<GlobalNotification?> ProcessingGetGlobalNotificationById(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {

                return await _globalNotificationRepository.GetByIdAsync(Id);
            }
            catch (Exception ex)
            {
                return null;
            }

        }

    }
}
