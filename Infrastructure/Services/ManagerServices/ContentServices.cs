using Domain.Models;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Helpers;
using Infrastructure.Limitations;
using Infrastructure.ManagmentFiles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class ContentServices : IContentServices
    {
        private readonly AppSettings _settings;
        private readonly IServiceLimitation _serviceLimitation;

        public ContentServices(IUnitOfWork unitOf, IManagerFiles managerFiles,ICategoryServices categoryServices,ITypeContentServices typeContent, UserManager<ModelUser> userManager,IOptions<AppSettings> options, IServiceLimitation serviceLimitation)
        {
            _unitOf = unitOf;
            _managerFiles = managerFiles;
            _categoryServices = categoryServices;
            _typeContent = typeContent;
            _userManager = userManager;
           _serviceLimitation = serviceLimitation;
            _settings =options.Value;
        }

        public IUnitOfWork _unitOf { get; }
        public IManagerFiles _managerFiles { get; }
        public ICategoryServices _categoryServices { get; }
        public ITypeContentServices _typeContent { get; }
        public UserManager<ModelUser> _userManager { get; }

        public async Task<IResultProcessing<DtoGetContent>> CreateNewContent(DtoCreateNewContent model, string userId, string path)
        {
            
          var  result=new ResultProcessing<DtoGetContent>();

            string? getLimitasTags = _serviceLimitation.TagsLimitation(model.Tags);

            if (!string.IsNullOrEmpty(getLimitasTags))
            {
                result.Message = getLimitasTags;
                return result;
            }


            var Category= await _categoryServices.GetCategoryById(model.CategoryId);
            if (Category == null)
            {
                result.Message = "Error: Id category not found.";
                return result;
            }


            if (await _typeContent.GetTypeContentByCode(model.TypeCode) == null) 
            {
                result.Message = "Error: Code Type not found.";
                return result;

            }


            var typeContent =await _unitOf.TypeConetnt.GetTypeContentFull(model.TypeCode);


            string IsResearch = await ProcessingContentIsResearch(typeContent.Code, model.Description);
            if (!string.IsNullOrEmpty(IsResearch))
            {
                result.Message = IsResearch;
                return result;
            }

            string? getLimitas =await _serviceLimitation.ContentLimitation(userId, typeContent);

            if (!string.IsNullOrEmpty(getLimitas))
            {
                result.Message = getLimitas;
                return result;
            }


            Content newContent = new Content
            {
                Title= model.Title,
                SecondaryTitle=model.Details,
                Description=model.Description,
                DateCreate=DateTime.UtcNow,
                DateUpdate=DateTime.UtcNow,
                UserId=userId,
                TypeId=typeContent.Id,
                CategoryId=Guid.Parse(model.CategoryId),
                IsActive=true

               
            };


            string NameFile = string.Empty;

            if (model.FileFromTypeImageOrVido != null)
            {

                ////upload Image New
                NameFile = DateTime.Now.ToString("yyyyMMddHHmmssff") + model.FileFromTypeImageOrVido.FileName;
                newContent.UrlImage = NameFile;


                if (!await _managerFiles.CheckFileIsImage(model.FileFromTypeImageOrVido) && !await _managerFiles.CheckFileIsVideo(model.FileFromTypeImageOrVido))
                {
                    result.Message = "File is not a valid image or video .";
                    return result;
                }


                if (await _managerFiles.CheckFileIsVideo(model.FileFromTypeImageOrVido))
                {
                    if (!await _managerFiles.CheckFileMaxSizeMB(model.FileFromTypeImageOrVido, _settings.Sizes.SizeVido))
                    {
                        result.Message = $"Vido size exceeds {_settings.Sizes.SizeVido}MB.";
                        return result;
                    }

                }
                else
                {
                    if (!await _managerFiles.CheckFileMaxSizeMB(model.FileFromTypeImageOrVido, _settings.Sizes.SizeImage))
                    {
                        result.Message = $"Image size exceeds {_settings.Sizes.SizeImage}MB.";
                        return result;
                    }
                }







            }


            await _unitOf.Content.AddAsync(newContent);
            _unitOf.Save();



            if (!string.IsNullOrEmpty(NameFile))
            {
                await _managerFiles.UploadFile(NameFile, model.FileFromTypeImageOrVido!, path);
            }

            if(model.Tags !=null)
            await _unitOf.Tags.AddNewTagsTheContent(model.Tags, newContent.Id);


            result.IsSccess = true;
            result.Message = "Sccess Create New Category";
           result.Data=MappingData.MapTheDataContent(newContent);

           return result;
        }

       

        public async Task<DtoGetContent> GetContentById(string Id,bool isAdmin)
        {
            if (!Guid.TryParse(Id, out var id))
            {

                return null;
            }

            try
            {
                var result= await _unitOf.Content.GetContentByIdAsync(id);
                if (result == null)
                    return null;

                if (result.IsActive)
                    return result.MapTheDataContent();

                if (isAdmin)
                  return  result.MapTheDataContent();

                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
           
        }


        public async Task<Content> GetContentNotDto(string IdContent)
        {
            if (!Guid.TryParse(IdContent, out var id))
            {

                return null;
            }

            try
            {

                return await _unitOf.Content.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        
        public async Task<IResultProcessing<DtoGetContent>> UpdateContent(DtoUpdateContent model, string userId, string path)
        {
            var result = new ResultProcessing<DtoGetContent>();


            var Content = await GetContentNotDto(model.IdContent);

            if (Content == null)
            {
                result.Message = "Error: Id Content not found.";
                return result;
            }




            var Category = await _categoryServices.GetCategoryById(model.CategoryId);
            if (Category == null)
            {
                result.Message = "Error: Id category not found.";
                return result;
            }

            if (userId != Content.UserId) { 
            result.Message= "Error: is not user Createion .";
                return result;
            }




            var typeContent = await _unitOf.TypeConetnt.GetByIdAsync(Content.TypeId);



            string IsResearch = await ProcessingContentIsResearch(typeContent.Code, model.Description);

            if (!string.IsNullOrEmpty(IsResearch))
            {
                result.Message = IsResearch;
                return result;
            }


            Content.Title= model.Title;
            Content.Description= model.Description;
            Content.DateUpdate= DateTime.UtcNow;
            Content.SecondaryTitle = model.Details;
            Content.CategoryId=Guid.Parse(model.CategoryId);


            string NameFile=string.Empty;
            string NameFileOld=string.Empty;

            if (model.FileFromTypeImageOrVido is not null)
            {

                ////upload Image New
                NameFile = DateTime.UtcNow.ToString("yyyyMMddHHmmssff") + model.FileFromTypeImageOrVido.FileName;
               

                if (!await _managerFiles.CheckFileIsImage(model.FileFromTypeImageOrVido) && !await _managerFiles.CheckFileIsVideo(model.FileFromTypeImageOrVido))
                {
                    result.Message = "File is not a valid image or video .";
                    return result;
                }


                if (await _managerFiles.CheckFileIsVideo(model.FileFromTypeImageOrVido))
                {
                    if (!await _managerFiles.CheckFileMaxSizeMB(model.FileFromTypeImageOrVido, _settings.Sizes.SizeVido))
                    {
                        result.Message = $"Vido size exceeds {_settings.Sizes.SizeVido}MB.";
                        return result;
                    }

                }
                else
                {
                    if (!await _managerFiles.CheckFileMaxSizeMB(model.FileFromTypeImageOrVido, _settings.Sizes.SizeImage))
                    {
                        result.Message = $"Image size exceeds {_settings.Sizes.SizeImage}MB.";
                        return result;
                    }
                }


                if (!string.IsNullOrEmpty(Content.UrlImage))
               NameFileOld=Content.UrlImage;

                Content.UrlImage = NameFile;

            }


           await _unitOf.Content.UpdateAsync(Content);
            _unitOf.Save();




            if (!string.IsNullOrEmpty(NameFile))
                await _managerFiles.UploadFile(NameFile, model.FileFromTypeImageOrVido!, path);
           

            if (!string.IsNullOrEmpty(NameFileOld))
                await _managerFiles.DeleteFile(NameFileOld, path);




            result.IsSccess = true;
            result.Message = "Sccess Create New Category";
            result.Data = MappingData.MapTheDataContent(Content);

            return result;

        }

        public async Task<string> DeleteContent(string IdContent, string userId, string path, string pathFile,bool isAdmin)
        {
            var content = await GetContentNotDto(IdContent);

            if (content == null) return "Error : Id Content NotFound";

            if(!isAdmin)
            if (content.UserId != userId) return "Error: is not user Createion .";


            //delete content

            if (!string.IsNullOrEmpty(content.UrlImage))
                await _managerFiles.DeleteFile(content.UrlImage, path);

            await _unitOf.Tags.DeleteTheTagsByIdContentAndNotDeleteTheTagsContent(content.Id);

            var type = await _unitOf.TypeConetnt.GetByIdAsync(content.TypeId);

            if (type.Code == _settings.Research)
                await DeleteTheFilesByIdContent(content.Id, pathFile);

            await _unitOf.Content.DeleteAsync(content.Id);
            _unitOf.Save();

            return string.Empty;
        }


        public async Task<string?> ProcessingSwitchActiveContent(string contentId, bool isActive)
        {
            var content = await GetContentNotDto(contentId);

            if (content == null) return "Error : Id Content NotFound";

            if (content.IsActive == isActive)
                return string.Empty;


            content.IsActive = isActive;
            await _unitOf.Content.UpdateAsync(content);
            _unitOf.Save();

            return string.Empty;
        }
       
        
        
        
        
        
        
        
        
        
        
        private async Task DeleteTheFilesByIdContent(Guid idContent,string path)
        {
            //delete the files 
            var files = await _unitOf.File.GetFilesByIdContent(idContent);

            if (files != null)
            {
                foreach (var file in files)
                {
                  await  _managerFiles.DeleteFile(file.Path, path);
                }
            }

        }


        private async Task<string> ProcessingContentIsResearch(string code,string description)
        {
            if (_settings.Research == code)
            {
                if (string.IsNullOrEmpty(description))
                    return "Error: Description is not found.";


            }
            else
            {
                if (!string.IsNullOrEmpty(description))
                    return "Error: not found Description.";
            }

            return string.Empty; 
        }

        public async Task<GetSEODto?> GetSEOById(string id)
        {
            if (!Guid.TryParse(id, out var contentId))
            {

                return null;
            }

            return await _unitOf.Content.GetSEO(contentId);

        }
    }
}
