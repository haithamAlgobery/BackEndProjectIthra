using Domain.Models;
using Infrastructure.DtoModels.DtoComment;
using Infrastructure.DtoModels.DtoUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryComment :IRepository<Comment>
    {
        Task<IEnumerable<DtoGetComment>> GetAllCommentsDto();

        Task<IEnumerable<DtoGetComment>> GetCommentsByIdContent(Guid contentId);
  
        Task<DtoGetComment> GetCommentsByIdContentAsyncDto(Guid id);
        
        Task<Comment> GetCommentByIdWhitContent(Guid id);
        Task<DtoGetShortDetailsUser?> GetUserDetailsByUserIdAsync(string userId);

    }
}
