using Domain.Models;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoTypeContent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface ITypeContentServices
    {
         Task<IResultProcessing<DtoGetTypeContent>> CreateNewTypeContent(DtoGetTypeContent model);
         Task<IEnumerable<DtoGetTypeContent>> GetAllTypesContentAsync();
         Task<DtoGetTypeContent> GetTypeContentByCode(string code);
         Task<bool> DeletedTypeContent(string code);
         Task<Types> GetTypesNotDtoAsync(string typeKey);




    }
}
