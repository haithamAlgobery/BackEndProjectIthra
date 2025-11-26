using Domain.Models;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Helpers;
using Infrastructure.Limitations;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class ResourceService : IResourceServives
    {
        private readonly AppSettings _settings;
        private readonly IServiceLimitation _serviceLimitation;

        public ResourceService(IUnitOfWork unitOf,IContentServices contentServices,IOptions<AppSettings> options, IServiceLimitation serviceLimitation)
        {
            _unitOf = unitOf;
            _contentServices = contentServices;
            _serviceLimitation = serviceLimitation;
            _settings = options.Value;
        }

        private IUnitOfWork _unitOf { get; }
        public IContentServices _contentServices { get; }

        public async Task<IResultProcessing<DtoGetResource>> CreateNewResource(DtoOperationsResource model,string userId)
        {
            var result= new ResultProcessing<DtoGetResource>();

           string PassUserAndContent= await ProcessingDataContentAndUser(model, userId);

            if (!string.IsNullOrEmpty(PassUserAndContent)) {

                result.Message = PassUserAndContent;
                return result;
            }



            if (!ManagerUrl.IsValidUrl(model.Url))
            {
                result.Message = "Error: Not Url Sccess";
                return result;
            }


            string? getlimitas = await _serviceLimitation.ResuorceLimitationByContentiId(model.ContentId);
            if (!string.IsNullOrEmpty(getlimitas))
            {
                result.Message = getlimitas;
                return result;
            }


            var resource = new Resource
            {
                Title = model.Title,
                Url=model.Url,
                ContentId=Guid.Parse(model.ContentId),
                Details=model.Details,
            };

           await _unitOf.Resource.AddAsync(resource);
            _unitOf.Save();


            result.Message = "Create Is Sccess New Resource";
            result.IsSccess=true;
           result.Data= MappingData.MapThtDataResource(resource);
            return result;
        }


       

        public async Task<IResultProcessing<DtoGetResource>> UpdateResource(string idResource, DtoOperationsResource model, string userId)
        {
            var result = new ResultProcessing<DtoGetResource>();

              var GetResource=await GetResourceByIdWithContent(idResource);
            if (GetResource == null) {
                result.Message = "Error: Not Id Resource";
                return result;

            }


            if (userId != GetResource.Content.UserId)
            {

               result.Message= "Error: is not user Creation .";
                return result;
            }



            if (!ManagerUrl.IsValidUrl(model.Url))
            {
                result.Message = "Error: Not Url Success";
                return result;
            }


         
            GetResource.Url = model.Url;
            GetResource.Title=model.Title;
            GetResource.Details=model.Details;
            
            await _unitOf.Resource.UpdateAsync(GetResource);
            _unitOf.Save();


            result.Message = "Success Update Data Resource";
            result.IsSccess = true;
            result.Data = MappingData.MapThtDataResource(GetResource);

            return result;
        }


        public async Task<string> DeleteResource(string id, string userId)
        {
          
            var GetResource = await GetResourceByIdWithContent(id);

            if (GetResource == null)
            {
                return "Error: Not Id Resource";
                
            }

            if (userId != GetResource.Content.UserId) {

                return "Error: is not user Creation .";
            }

            await _unitOf.Resource.DeleteAsync(GetResource.Id);
             _unitOf.Save();

            return string.Empty;
 
        }



        public async Task<DtoGetResource> GetResourceById(string id)
        {

            var result=await GetResourceByIdNotDto(id);

            if (result != null)
            return MappingData.MapThtDataResource(result);
            
            return null;

        }

        public async Task<IResultProcessing<IEnumerable<DtoGetResource>>> GetResourceToContent(string idContetn)
        {
            var result = new ResultProcessing<IEnumerable<DtoGetResource>>();

            var content = await _contentServices.GetContentById(idContetn, false);

            if (content == null)
            {
                result.Message= "Error: Id Content not found.";
                return result;
            }

            result.Data= await _unitOf.Resource.GetResourceByIdContent(Guid.Parse(idContetn));
            result.IsSccess = true;
            return result;

        }

        private async Task<string> ProcessingDataContentAndUser(DtoOperationsResource model, string userId)
        {
            var content = await _contentServices.GetContentById(model.ContentId, false);

            if (content == null)
            {
                return "Error: Id Content not found.";


            }

            if (content.UserId != userId)
            {
                return "Error: is not user Creation .";


            }

            if (content.Code != _settings.Research)
            {
                return "Error: Content not Research.";


            }


            return string.Empty;

        }
      
        
        private async Task<Resource> GetResourceByIdNotDto(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {
                var result = await _unitOf.Resource.GetByIdAsync(Id);

                if (result == null)
                    return null;

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private async Task<Resource> GetResourceByIdWithContent(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {
                var result = await _unitOf.Resource.GetResourceByIdWithContent(Id);

                if (result == null)
                    return null;

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }
}
