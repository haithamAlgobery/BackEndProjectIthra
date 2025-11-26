using Domain.Models;
using Infrastructure.DtoModels.DtoDataBasic;
using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IDataBasicServices
    {
        Task<DtoGetDataBasic> GetDataBasicWeb();
        Task<IResultProcessing<DtoGetDataBasic>> UpdateDataBasic(DtoUpdateDataBasic model);
    }
}
