using Infrastructure.DtoModels.DtoComment;
using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface ICommentServices
    {
        Task<IResultProcessing<DtoGetComment>> ProcessingCreateNewComment(DtoOperationsComment model);

        Task<DtoGetComment> ProcessingGetCommentByIdDto(string id);

        Task <IResultProcessing<IEnumerable<DtoGetComment>>> ProcessingDataCommentsByIdContent(string idContent);

        Task<IResultProcessing<DtoGetComment>> ProcessingUpdateDateComment(DtoUpdateComment model);
        Task<string> ProcessingDeletedCommentById(string id,string currentUserId);
    }
}
