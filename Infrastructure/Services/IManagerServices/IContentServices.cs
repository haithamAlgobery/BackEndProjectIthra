using Domain.Models;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IContentServices
    {
        Task<IResultProcessing<DtoGetContent>> CreateNewContent(DtoCreateNewContent model,string userId,string path);

        Task<DtoGetContent> GetContentById(string IdContent,bool isAdmin);

        Task<IResultProcessing<DtoGetContent>> UpdateContent(DtoUpdateContent model, string userId, string path);

        Task<string> DeleteContent(string IdContent, string userId,string path,string pathFile, bool isAdmin);

      
        Task<Content> GetContentNotDto(string IdContent);
      
        Task<string?> ProcessingSwitchActiveContent(string contentId,bool isActive);
        Task<GetSEODto?> GetSEOById(string id);

    }
}
