using Domain.Models;
using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.DtoModels.DtoComment;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoDataBasic;
using Infrastructure.DtoModels.DtoFile;
using Infrastructure.DtoModels.DtoFileDownload;
using Infrastructure.DtoModels.DtoGlobalNotifications;
using Infrastructure.DtoModels.DtoReaction;
using Infrastructure.DtoModels.DtoRegistry;
using Infrastructure.DtoModels.DtoReport;
using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.DtoModels.DtoRole;
using Infrastructure.DtoModels.DtoTypeContent;
using Infrastructure.DtoModels.DtoTypeReport;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoPublic
{
    public static class MappingData
    {

        public static DtoGetContent MapTheDataContent(this Content model)
        {

            return new DtoGetContent
            {
                Id=model.Id.ToString(),
                DateCreate = model.DateCreate,
                Title = model.Title,
                Description= model.Description,
                Types = new DtoGetTypeContent { Title = model.Types.Title, Code = model.Types.Code },
                CategoryId = model.CategoryId.ToString(),
                UrlImage=model.UrlImage,
              Code=model.Types.Code,
                UserId=model.UserId,
                DateUpdate=model.DateUpdate,
                Details =model.SecondaryTitle,
              
            };
        }
 
        public static GetShortDetailsContentDto MapTheDataShortContent(this Content model)
        {

            return new GetShortDetailsContentDto
            {
                Id = model.Id.ToString(),
                DateCreate = model.DateCreate,
                Title = model.Title,
                CategoryId = model.CategoryId.ToString(),
                UrlImage = model.UrlImage,
                Code = model.Types.Code,
                UserId = model.UserId,
                DateUpdate = model.DateUpdate,
                Details = model.SecondaryTitle,

            };
        }


        public static DtoGetResource MapThtDataResource(Resource model)
        {

            return new DtoGetResource
            {
                ContentId=model.ContentId.ToString(),
                Title=model.Title,
                Url=model.Url,
                Details=model.Details,
                Id=model.Id.ToString(),

            };
        }
        public static DtoGetFile MapThtDataFile(Files model)
        {

            return new DtoGetFile
            {
                
                ContentId = model.ContentId.ToString(),
                Title = model.Name,
                Details = model.Details,
                Id = model.Id.ToString(),
                Size=model.Size,
                Path=model.Path,
                DateCreated=model.DateCreated,
                Type=model.Type,
                
                 

            };
        }
        public static DtoGetShortDetailsUser MapTheShortDetailsUser(this ModelUser model)
        {
            return new DtoGetShortDetailsUser
            {
                Id = model.Id,
                UserName = model.UserName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Details = model.Details,
                DateCreated = model.DateCreated,
                UrlImage = model.UrlImage 
            };
        }
        public static DtoGetCategory MapTheCategory(Categories model)
        {

            return new DtoGetCategory
            {
                Title=model.Title,
                DateCreated= model.DateCreated,
                Description=model.Description,
                CategoryMainId=model.CategoryId.ToString(),
                UserCreated=model.UserId,
                Icon=model.Icon,
                Id=model.Id.ToString(),
                 UrlImage=model.UrlImage
            };
        }
        public static DtoGetComment MapTheComment(Comment entity)
        {
            return new DtoGetComment {
                Id=entity.Id.ToString() ,
            CommmentText=entity.CommentText,
            UserId=entity.UserId,
            ContentId=entity.ContentId.ToString(),
            DateCreated=entity.DateCreated,
            
            };
        }

        public static DtoGetReaction MapToReaction(Like entity)
        {
            return new DtoGetReaction
            {
                Id = entity.Id.ToString(),
                ReactionType = entity.TypeLike,
                UserId = entity.UserId,
                ContentId = entity.ContentId.ToString(),
                ReactionDate = entity.DateCreated,

            };
        }
        public static DtoGetDataBasic MapToDataBasic(DataInfo entity)
        {
            return new DtoGetDataBasic
            {
                NameWeb=entity.NameWeb,
                Title=entity.Title,
                Description=entity.Description,
                UrlImage=entity.UrlImage,
                UrlLogo=entity.UrlLogo,
                
            };
        }
        public  static DtoGetUser MapToDataUser(this ModelUser user)
        {
            
            return new DtoGetUser {


                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.MyIsActive,
                UrlImage = user.UrlImage,
                DateCreated = user.DateCreated,
                Details = user.Details,
                
            };
        }
        public static DtoGetFileDownload MapDataFileDownload(this FileDownload entity)
        {
            return new DtoGetFileDownload
            {
                Id = entity.Id.ToString(),
                DownloadDate = entity.DateCreated,
                FileId = entity.FileId.ToString(),
                UserId = entity.UserId,

            };
        }

        public static DtoGetReportType MapDataReportType(this TypeReport entity)
        {
                return new DtoGetReportType
                {
                    Id = entity.Id.ToString(),
                   Title=entity.Title,

                };
            
        }

        public static DtoGetReport MapDataReport(this Report entity)
        {
            return new DtoGetReport
            {
                Id = entity.Id.ToString(),
                Title = entity.Title,
                Details=entity.Details,
                DateCreate=entity.DateCreate,
                ContentId=entity.ContentId.ToString(),
                IsActive=entity.IsActive,
                TypeReportId=entity.TypeReportId.ToString(),
                UserId=entity.UserId,

            };

        }
        public static DtoGetReport MapDataReportIncludeType(this Report entity)
        {
            var result = MapDataReport(entity);

            result.TypeReport=entity.TypeReport;
            return result;

        }
        public static DtoGetRole MapDataRole(this IdentityRole entity)
        {
            return new DtoGetRole
            {
                Role=entity.Name,
                NameRole=entity.ConcurrencyStamp
            };
        }
        public static GetDataRegistryDto MapDataRegistr(this Registry entity)
        {
            return new GetDataRegistryDto
            {
                Id=entity.Id.ToString(),
                DateCreated=entity.DateCreated,
                UserId=entity.UserId,
                Details=entity.Details,
                Title=entity.Title,
                IsRead=entity.IsRead

            };
        }

        public static GlobalNotificationDto MapDataGlobalNotfication(this GlobalNotification entity)
        {
            return new GlobalNotificationDto
            {
                Id = entity.Id.ToString(),
                DateCreated = entity.DateCreated,
                Title= entity.Title,
                Message=entity.Message,
                ReplaysCount=entity.ReplaysCount,
               

            };
        }

    }
}
