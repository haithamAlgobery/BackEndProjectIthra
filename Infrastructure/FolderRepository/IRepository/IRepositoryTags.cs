using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryTags : IRepository<Tag>
    {
        Task<bool> AddNewTagsTheContent(List<string> tags,Guid IdContent);

        public  Task UpdateTagsAsync(List<string> newTagNames, Content content);

        public Task<List<string>> GetTagsForContentAsync(Guid contentId);

        Task<bool> DeleteTheTagsByIdContentAndNotDeleteTheTagsContent(Guid contentId);

    }
}
