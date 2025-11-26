using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoFile;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.Helpers;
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
    public class RepositoryContent : Repository<Content>, IRepositoryContent
    {
        public RepositoryContent(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
            
        }

        public MyAppDBContext _myAppDB { get; }

       
        public async Task<IEnumerable<DtoGetContent>> GetAllContentDto()
        {
            return await _myAppDB.Contents.Include(t=>t.Types).Select(c=> c.MapTheDataContent()).ToListAsync();
           
        }

        public async Task<Content> GetContentByIdAsync(Guid Id)
        {
             var result= await _myAppDB.Contents.Where(c => c.Id == Id).Include(c => c.Types).FirstOrDefaultAsync();
            
            if(result != null)
           return result;

            return null;
        }

        public async Task<int> GetContentCountByUserId(string userId)
        {
           return await _myAppDB.Contents.CountAsync(c => c.UserId == userId);
        }

        public async Task<List<Guid>> GetExistingContentIdsAsync(IEnumerable<Guid> ids)
        {
            var idList = ids.ToList();
            if (!idList.Any()) return new List<Guid>();

            return await _myAppDB.Contents
                .Where(c => idList.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _myAppDB.Contents.AnyAsync(c => c.Id == id);
        }

        public async Task<GetSEODto?> GetSEO(Guid id)
        {
           return await _myAppDB.Contents.Where(c=>c.Id==id).Select(c =>new GetSEODto {Id=c.Id.ToString(),Title=c.Title,Details=c.SecondaryTitle,UrlMate=c.UrlImage }).FirstOrDefaultAsync();

        }
    }




}
