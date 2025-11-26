using Infrastructure.DtoModels.DtoFileDownload;
using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IFileDownloadServices
    {
        Task<IResultProcessing<DtoGetFileDownload>> CreateNewFileDownload(DtoCreateNewDownloadFile model);
    }
}
