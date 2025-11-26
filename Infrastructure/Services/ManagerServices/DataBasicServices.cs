using Domain.Models;
using Infrastructure.DtoModels.DtoDataBasic;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Helpers;
using Infrastructure.ManagmentFiles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class DataBasicServices :IDataBasicServices
    {
        private readonly IMemoryCache _cache;
        private readonly AppSettings _settings;


        public DataBasicServices(IUnitOfWork unitOf, IMemoryCache cache, IManagerFiles managerFiles, IOptions<AppSettings> options)
        {
            _unitOf = unitOf;
            _cache = cache;
            _managerFiles = managerFiles;
            _settings = options.Value;
        }

        private IUnitOfWork _unitOf { get; }
        private IManagerFiles _managerFiles { get; }

        public async Task<DtoGetDataBasic> GetDataBasicWeb()
        {
            TimeSpan _threshold = TimeSpan.FromMinutes(_settings.Cache.CacheDataBasicByMn);

            if (!_cache.TryGetValue("DataBasic", out DataInfo? Data))
            {

                Data = await GetDataBasicWebNotDTO();
            _cache.Set("DataBasic", Data, _threshold);

        }

            return MappingData.MapToDataBasic(Data!);
        }

        public async Task<IResultProcessing<DtoGetDataBasic>> UpdateDataBasic(DtoUpdateDataBasic model)
        {
            var result =new ResultProcessing<DtoGetDataBasic>();


            DtoProcessingIamgeAndLogo passfile = await ProcessingImageAndLogo(model);

            if (!passfile.result)
            {
                result.Message = passfile.Message!;
                return result;
            }


            DataInfo updateData = await GetDataBasicWebNotDTO();

            updateData.Title = model.Title;
            updateData.Description = model.Description;
            updateData.NameWeb= model.NameWeb;

           
            if(!string.IsNullOrEmpty(passfile.UrlImage))
            {
                if (!string.IsNullOrEmpty(updateData.UrlImage))
                    await _managerFiles.DeleteFile(updateData.UrlImage, model.PathRoot!);

                updateData.UrlImage = passfile.UrlImage;
                await _managerFiles.UploadFile(passfile.UrlImage, model.FileImage!, model.PathRoot!);
            }
               

            if (!string.IsNullOrEmpty(passfile.UrlLogo))
            {
                if(!string.IsNullOrEmpty(updateData.UrlLogo))
                await _managerFiles.DeleteFile(updateData.UrlLogo, model.PathRoot!);


                updateData.UrlLogo = passfile.UrlLogo;
                await _managerFiles.UploadFile(passfile.UrlLogo, model.FileLogo!, model.PathRoot!);
            }
               

            await _unitOf.DataBasic.UpdateAsync(updateData);

            _unitOf.Save();

            result.IsSccess= true;
            result.Data=MappingData.MapToDataBasic(updateData);

            return result;
        }


        private async Task<DtoProcessingIamgeAndLogo> ProcessingImageAndLogo(DtoUpdateDataBasic model)
        {

            var result=new DtoProcessingIamgeAndLogo();

            if (model.FileImage != null)
            {

                ////upload Image New
                result.UrlImage = DateTime.Now.ToString("yyyyMMddHHmmssff") + model.FileImage.FileName;
                


                if (!await _managerFiles.CheckFileIsImage(model.FileImage))
                {
                    result.Message= "File Iamge is not a valid image.";
                  return result;
                }


                if (!await _managerFiles.CheckFileMaxSizeMB(model.FileImage, _settings.Sizes.SizeImage))
                {
                    result.Message = $"File Iamge size exceeds {_settings.Sizes.SizeImage}MB.";
                    return result;

                }

            }

            if (model.FileLogo != null)
            {

                ////upload Logo New
                result.UrlLogo = DateTime.Now.ToString("yyyyMMddHHmmssff") + model.FileLogo.FileName;



                if (!await _managerFiles.CheckFileIsImage(model.FileLogo))
                {
                    result.Message = "File Logo is not a valid image.";
                    return result;
                }


                if (!await _managerFiles.CheckFileMaxSizeMB(model.FileLogo, _settings.Sizes.SizeImage))
                {
                    result.Message = $"File Logo size exceeds {_settings.Sizes.SizeImage}MB.";
                    return result;

                }

            }



            result.result = true;
            return result;
        }

        private async Task CreateNewData()
        {

            DataInfo DataNew = new DataInfo
            {
                NameWeb = "SoftCore",
                Title = "SoftCore Web",
                Description = "welcom for Soft Core",
                UrlImage = null,
                UrlLogo = null
            };

            await _unitOf.DataBasic.AddAsync(DataNew);
            _unitOf.Save();

        }

        private async Task<DataInfo> GetDataBasicWebNotDTO()
        {
            DataInfo Data = await _unitOf.DataBasic.GetRowDefault();
                if (Data == null)
                {
                    await CreateNewData();
                    Data = await _unitOf.DataBasic.GetRowDefault();

                }
              return Data;
        }

       
    }
    public class DtoProcessingIamgeAndLogo
    {
        public bool result { get; set; }
        public string? UrlLogo { get; set; }=string.Empty;
        public string? UrlImage { get; set; } = string.Empty;
        public string? Message { get; set; }


    }
}
