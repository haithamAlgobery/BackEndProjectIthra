using Domain.Models;
using Infrastructure.DtoModels.DtoFile;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Helpers;
using Infrastructure.Limitations;
using Infrastructure.ManagmentFiles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Infrastructure.Services.ManagerServices
{
    public class FileServices : IFileServices
    {

        private readonly AppSettings _settings;
        private readonly IServiceLimitation _serviceLimitation;

        public FileServices(IUnitOfWork unitOf, IManagerFiles managerFiles, IContentServices contentServices,IOptions<AppSettings> options, IServiceLimitation serviceLimitation)
        { 
            _unitOf = unitOf;
            _managerFiles = managerFiles;
            _contentServices = contentServices;
            _serviceLimitation = serviceLimitation;
            _settings = options.Value;
           
        }

        public IUnitOfWork _unitOf { get; }
        public IManagerFiles _managerFiles { get; }
        public IContentServices _contentServices { get; }

        public async Task<IResultProcessing<DtoGetFile>> CreateNewFile(DtoOperationsFile model, string userId, string path)
        {
            var result=new ResultProcessing<DtoGetFile>();

            string PassUserAndContent = await ProcessingDataContentAndUser(model, userId);


            if (!string.IsNullOrEmpty(PassUserAndContent))
            {

                result.Message = PassUserAndContent;
                return result;
            }


            if(!await _managerFiles.CheckFileMaxSizeMB(model.file, _settings.Sizes.SizeFileDawnilod))
            {
                result.Message= $"File size exceeds {_settings.Sizes.SizeFileDawnilod}MB.";
                return result;
            }

            string extension = _managerFiles.ReadextensionFile(model.file);

            string fileName = DateTime.Now.ToString("yyyyMMddHHmmssff") + model.file.FileName;
            double size=_managerFiles.GetFileSizeInMB(model.file);

            string? getLimitas =await _serviceLimitation.FileLimitationByContentiId(model.ContentId);
            if (!string.IsNullOrEmpty(getLimitas))
            {
                result.Message = getLimitas;
                return result;
            }
            

            Files NewFile = new Files
            {
                Name = model.Title,
                Details = model.Details,
                Path = fileName,
                Size=size,
                Type=extension,
                DateCreated= DateTime.Now,
                ContentId=Guid.Parse(model.ContentId)
            };

             
            await _unitOf.File.AddAsync(NewFile);
            _unitOf.Save();

            await _managerFiles.UploadFile(fileName, model.file, path);



            result.Data = MappingData.MapThtDataFile(NewFile);
            result.IsSccess = true;
            result.Message = "Sccess Createion New File";

            return result;
        }

        public async Task<IResultProcessing<IEnumerable<DtoGetFile>>> GetFilesByIdContent(string idContetn)
        {
            var result = new ResultProcessing<IEnumerable<DtoGetFile>>();

            var content = await _contentServices.GetContentById(idContetn, false);

            if (content == null)
            {
                result.Message = "Error: Id Content not found.";
                return result;
            }

            result.Data = await _unitOf.File.GetFilesByIdContent(Guid.Parse(idContetn));
           
            result.IsSccess = true;
            return result;

        }

        public async Task<IResultProcessing<DtoGetFile>> UpdateDataFile(DtoUpdateFile model, string userId, string path)
        {
            var result = new ResultProcessing<DtoGetFile>();


            var getFile=await GetFileByIdWithContent(model.Id);

            if (getFile == null) {
                result.Message = "Error: Id Content not found.";

                return result;
            }




            if ( getFile.Content.UserId !=  userId) {

                result.Message = "Error: is not user Creation .";
                return result;
            }
            
   

            if (model.file != null) {

                if (!await _managerFiles.CheckFileMaxSizeMB(model.file, _settings.Sizes.SizeFileDawnilod))
                {
                    result.Message = $"File size exceeds {_settings.Sizes.SizeFileDawnilod}MB.";
                    return result;
                }

                string extension = _managerFiles.ReadextensionFile(model.file);

                string fileName = DateTime.Now.ToString("yyyyMMddHHmmssff") + model.file.FileName;

                double size = _managerFiles.GetFileSizeInMB(model.file);

                getFile.Size = size;
                getFile.Type = extension;
                await _managerFiles.DeleteFile(getFile.Path!,path);
                await _managerFiles.UploadFile(fileName,model.file,path);


                getFile.Path= fileName;

            }

          

            getFile.Name = model.Title;
            getFile.Details = model.Details;
            getFile.DateCreated = DateTime.Now;

            await _unitOf.File.UpdateAsync(getFile);
            _unitOf.Save();

            result.IsSccess= true;
            result.Data = MappingData.MapThtDataFile(getFile);
            return result;

        }

        public async Task<DtoGetFile> GetFileById(string id)
        {
           var result=await GetFileByIdNotDto(id);
            if (result == null)
                return null;
            else
                return MappingData.MapThtDataFile(result);
        }


        public async Task<string> DeleteFile(string id, string idUser, string path)
        {
            var getFile = await GetFileByIdWithContent(id);

            if (getFile == null)
            {
               return"Error: Id Content not found.";

               
            }


            if (getFile.Content.UserId != idUser)
            {

                return "Error: is not user Creation .";
              
            }

           await _managerFiles.DeleteFile(getFile.Path!, path);

            await _unitOf.File.DeleteAsync(getFile.Id);
            _unitOf.Save();

            return string.Empty;

        }

        private async Task<string> ProcessingDataContentAndUser(DtoOperationsFile model, string userId)
        {
            var content = await _contentServices.GetContentById(model.ContentId, false);

            if (content == null)
            {
                return "Error: Id Content not found.";


            }

            if (content.UserId != userId)
            {
                return "Error: is not user Createion .";


            }

            if (content.Code != _settings.Research)
            {
                return "Error: Content not Research.";


            }


            return string.Empty;

        }

        private async Task<Files> GetFileByIdWithContent(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {
                var result = await _unitOf.File.GetFileByIdWithContent(Id);

                if (result == null)
                    return null;

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private async Task<Files> GetFileByIdNotDto(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {
                var result = await _unitOf.File.GetByIdAsync(Id);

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
