using Domain.Models;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoTag;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.Services.IManagerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class TagServices : ITagServices
    {
        public TagServices(IContentServices contentServices,IRepositoryTags repositoryTags)
        {
            _contentServices = contentServices;
            _repositoryTags = repositoryTags;
        }

        public IContentServices _contentServices { get; }
        public IRepositoryTags _repositoryTags { get; }

        public async Task<IResultProcessing<DtoGetTags>> GetTagsByIdContent(string idContent)
        {
            var result = new ResultProcessing<DtoGetTags>();


            var content = await _contentServices.GetContentNotDto(idContent);

            if (content == null)
            {
                result.Message = "Error: is not Id Content";
                return result;

            }

      result.Data = new DtoGetTags {
          Tags = await _repositoryTags.GetTagsForContentAsync(content.Id),
          IdContent=idContent
      };
            result.Message = "sccess";
            result.IsSccess=true;

            return result;

        }

        public async Task<IResultProcessing<DtoGetTags>> UpdateTagsTheContent(TagsUpdateDto model, string idUser)
        {
           var result = new ResultProcessing<DtoGetTags>();   


            var content=await _contentServices.GetContentNotDto(model.ContentId);

            if (content == null)
            {
                result.Message = "Error: is not Id Content";
                return result;

            }
            if (idUser != content.UserId)
            {
                result.Message = "Error: is not user Createion .";
                return result;
            }



            await _repositoryTags.UpdateTagsAsync(model.Tags, content);

            result.IsSccess=true;
            result.Data = new DtoGetTags
            {
                IdContent = content.Id.ToString(),
                Tags = model.Tags
            };



            return result;


            
        }
    }
}
