using Domain.Models;
using Infrastructure.Data;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryReaction : Repository<Like> ,IRepositoryReaction
    {
        public RepositoryReaction(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }

        public async Task<Like?> GetReactionByUserIdAndContentId(string userId, Guid contentId)
        {
            return await _myAppDB.Likes.Where(r => r.UserId == userId && r.ContentId == contentId).FirstOrDefaultAsync();
        }
    }
}
