using Infrastructure.DtoModels.DtoFile;
using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IFileServices
    {


        Task<IResultProcessing<DtoGetFile>> CreateNewFile(DtoOperationsFile model, string userId, string path);
        Task<IResultProcessing<DtoGetFile>> UpdateDataFile(DtoUpdateFile model, string userId, string path);
        Task<IResultProcessing<IEnumerable<DtoGetFile>>> GetFilesByIdContent(string idContetn);
        Task<DtoGetFile> GetFileById(string id);
        Task<string> DeleteFile(string id,string idUser,string path);
    }
}
