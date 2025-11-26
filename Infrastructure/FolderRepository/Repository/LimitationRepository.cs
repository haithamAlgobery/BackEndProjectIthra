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
    public class LimitationRepository : ILimitationRepository
    {
        protected MyAppDBContext _dbContext;
        public LimitationRepository(MyAppDBContext myAppDB)
        {
            _dbContext = myAppDB;
        }
        public async Task<int> GetContentCountByUserIdAndTypeIdBetweenDateTime(string userId, Guid typeId, int countHour)
        {
            var tiem = DateTime.Now.AddHours(-countHour);

            return await _dbContext.Contents.Where(c => (c.UserId == userId) && (c.TypeId == typeId) && (c.DateCreate >= tiem)).CountAsync();
        }


        public async Task<int> GetCommentCountByContentIdAndUserIdBetweenDateTime(Guid contentId, string userId, int countHour)
        {
            var tiem = DateTime.Now.AddHours(-countHour);

            return await _dbContext.Comments.Where(c => (c.UserId == userId) && (c.ContentId == contentId) && (c.DateCreated >= tiem)).CountAsync();
        }

        public async Task<int> GetCommentCountByContentId(Guid contentId)
        {
           

            return await _dbContext.Comments.Where(c => (c.ContentId == contentId)).CountAsync();
        }

        public async Task<int> GetFileCountByContentId(Guid contentId)
        {
            return await _dbContext.Files.Where(c => (c.ContentId == contentId)).CountAsync();
        }

        public async Task<int> GetResuorceCountByContentId(Guid contentId)
        {
            return await _dbContext.Resources.Where(c => (c.ContentId == contentId)).CountAsync();
        }
    }
}
