using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoComment;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryComment : Repository<Comment>, IRepositoryComment
    {
        public RepositoryComment(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }

        public async Task<IEnumerable<DtoGetComment>> GetAllCommentsDto()
        {
            return await _myAppDB.Comments.Select(c => MappingData.MapTheComment(c)).ToListAsync();
        }


        public async Task<IEnumerable<DtoGetComment>> GetCommentsByIdContent(Guid contentId)
        {
            var commentList = await _myAppDB.Comments.OrderByDescending(c => c.DateCreated)
                .Where(c => c.ContentId == contentId)
                .ToListAsync();

          
            var userIds = commentList
                .Select(c => c.UserId)
                .Distinct()
                .ToList();

            var users = await GetUserDetailsAsync(userIds);

            var result = commentList
                .Select(comment => ProjectToDto(comment, users))
                .ToList();

            return result;
        }

        public async Task<DtoGetComment> GetCommentsByIdContentAsyncDto(Guid id)
        {
           var val= await _myAppDB.Comments.Where(c => c.Id == id).OrderByDescending(c => c.DateCreated).Select(c=>MappingData.MapTheComment(c)).FirstOrDefaultAsync();

            if (val != null)
                return val;
            else
                return null;
        }

        public async Task<Comment> GetCommentByIdWhitContent(Guid id)
        {
            var val = await _myAppDB.Comments.Include(c => c.Content).Where(c => c.Id == id).FirstOrDefaultAsync();

            if (val != null)
                return val;
            else
                return null;
        }
      
        
        
        public async Task<DtoGetShortDetailsUser?> GetUserDetailsByUserIdAsync(string userId)
        {
            return await _myAppDB.Users
                .Where(u => userId == (u.Id))
                .Select(u => u.MapTheShortDetailsUser())
                .FirstOrDefaultAsync();

        }

        private async Task<Dictionary<string, DtoGetShortDetailsUser>> GetUserDetailsAsync(List<string> userIds)
        {
            var users = await _myAppDB.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => u.MapTheShortDetailsUser())
                .ToListAsync();

            return users.ToDictionary(u => u.Id, u => u);
        }



   


        private DtoGetComment ProjectToDto(Comment comment, Dictionary<string, DtoGetShortDetailsUser> users)
        {
           
            users.TryGetValue(comment.UserId, out var authorDetails);

            return new DtoGetComment
            {
               CommmentText=comment.CommentText,
               ContentId=comment.ContentId.ToString(),
               DateCreated=comment.DateCreated,

                ShortDetailsUser = authorDetails,
                Id=comment.Id.ToString(),
                UserId=comment.UserId

            };
        }


    }
}
