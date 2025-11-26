using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoTypeContent;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryTypeContent : Repository<Types>, IRepositoryTypeConetnt
    {
        public RepositoryTypeContent(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }


        public async Task<IEnumerable<DtoGetTypeContent>> GetAllContentTypes()
        {
         
            return await _myAppDB.Types.Select(t=> new DtoGetTypeContent { Code=t.Code,Title=t.Title}).ToListAsync();
        }

        public async Task<DtoGetTypeContent> GetTypeContentByCode(string code)
        {
       
        var result = await _myAppDB.Types.Where(t => t.Code == code).Select(t => new DtoGetTypeContent { Code = t.Code, Title = t.Title }).FirstOrDefaultAsync();
           
            
            return result;

        }

        public async Task<bool> DeletedContentTypeByCode(string code)
        {

            try
            {
                Types entity= await _myAppDB.Types.Where(t=>t.Code == code).FirstOrDefaultAsync();

                 _myAppDB.Types.Remove(entity);
                return true;    
            }
            catch (Exception ex) { return false; }
        }
  
        public async Task<Types> GetTypeContentFull(string code)
        {
            return await _myAppDB.Types.Where(t => t.Code == code).FirstOrDefaultAsync();

        }
    }
}
