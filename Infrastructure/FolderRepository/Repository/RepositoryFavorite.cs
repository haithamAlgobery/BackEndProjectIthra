using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoFavorite;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryFavorite : Repository<Love>, IRepositoryFavorite
    {
        public RepositoryFavorite(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;

        }

        public MyAppDBContext _myAppDB { get; }

    

        public async Task<Love?> GetFavoriteByContentIdAndUserId(Guid contentId, string userId)
        {
            return await _myAppDB.Loves.Where(f => f.ContentId == contentId && f.UserId == userId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<DtoGetDataContentBrowsing>> GetDataFavoriteLazy(DtoRequsetGetDataFavorite model, UserManager<ModelUser> _userManager)
        {
            var query = await _myAppDB.Loves.OrderByDescending(f=>f.DateCreated).Where(u => u.UserId == model.UserId).Include(c=>c.Content.Types)
                .Select(f=> new DtoGetDataContentBrowsing
                {
                    Content=MappingData.MapTheDataShortContent(f.Content),
                    Category=MappingData.MapTheCategory(f.Content.Category),
                    InteractiveCounts = new DtoGetInteractiveCount
                    {
                          CommentCount = f.Content.Comments.Count,
                        LikeCount = f.Content.Likes.Count,
                        ShowCount = f.Content.Showings.Count
                    }
                    ,
                    MyInterActive = new DtoGetMyInteractiveToContent
                    {
                        IsLike = f.Content.Likes.Any(l => l.UserId == model.UserId),
                        IsLove = true,

                    }
                })
                .Skip(model.Spik).Take(model.Take).ToListAsync();

            
            var userIds = query.Select(c => c.Content.UserId).Distinct().ToList();

            var users = await GetUserDetailsAsync(userIds, _userManager);

            query = MergeUsersWithQuery(query, users);

            return query;


              
        }

        private async Task<Dictionary<string, DtoGetShortDetailsUser>> GetUserDetailsAsync(List<string> userIds, UserManager<ModelUser> _userManager)
        {
            var users = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new DtoGetShortDetailsUser
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    UrlImage = u.UrlImage,
                    Details = u.Details,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                })
                .ToListAsync();

            return users.ToDictionary(u => u.Id, u => u);
        }

        private List<DtoGetDataContentBrowsing> MergeUsersWithQuery(List<DtoGetDataContentBrowsing> query,Dictionary<string, DtoGetShortDetailsUser> users)
        {
            foreach (var item in query)
            {
                if (item.Content?.UserId != null && users.TryGetValue(item.Content.UserId, out var userDetails))
                {
                    item.ShortDetailsUser = userDetails;
                }
            }

            return  query;
        }


    }
}
