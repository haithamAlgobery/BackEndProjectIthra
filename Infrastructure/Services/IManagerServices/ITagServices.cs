using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoTag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
   public interface ITagServices
    {
        Task<IResultProcessing<DtoGetTags>> UpdateTagsTheContent(TagsUpdateDto model,string idUser);

        Task<IResultProcessing<DtoGetTags>> GetTagsByIdContent(string idContent);

    }
}
