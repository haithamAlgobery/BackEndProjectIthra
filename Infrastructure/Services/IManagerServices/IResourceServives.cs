using Domain.Models;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoResouce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IResourceServives
    {
        Task<IResultProcessing<DtoGetResource>> CreateNewResource(DtoOperationsResource model,string userId);
   
        Task<IResultProcessing<DtoGetResource>> UpdateResource(string idResource,DtoOperationsResource model,string userId);
   
        Task<DtoGetResource> GetResourceById(string id);
        Task<IResultProcessing<IEnumerable<DtoGetResource>>> GetResourceToContent(string idContetn);
    
        Task<string> DeleteResource(string id,string userId);
    
    }
}
