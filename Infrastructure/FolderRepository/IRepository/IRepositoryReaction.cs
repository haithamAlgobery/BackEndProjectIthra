using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryReaction : IRepository<Like>
    {
        Task<Like?> GetReactionByUserIdAndContentId(string  userId, Guid contentId);
    }
}
