using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface ILimitationRepository
    {
        Task<int> GetContentCountByUserIdAndTypeIdBetweenDateTime(string userId,Guid typeId,int countHour);
        Task<int> GetCommentCountByContentId(Guid contentId);
        Task<int> GetCommentCountByContentIdAndUserIdBetweenDateTime(Guid contentId,string userId, int countHour);
        Task<int> GetFileCountByContentId(Guid contentId);
        Task<int> GetResuorceCountByContentId(Guid contentId);
    }
}
