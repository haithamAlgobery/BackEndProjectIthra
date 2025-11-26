using Domain.Models;
using Infrastructure.DtoModels.DtoFileDownload;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Services.IManagerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class FileDownloadServices :IFileDownloadServices
    {
        public FileDownloadServices(IUnitOfWork unitOf)
        {
            _unitOf = unitOf;
           
        }

        private IUnitOfWork _unitOf { get; }

        public async Task<IResultProcessing<DtoGetFileDownload>> CreateNewFileDownload(DtoCreateNewDownloadFile model)
        {
           var result =new ResultProcessing<DtoGetFileDownload>();


            FileDownload NewDownlaod = new FileDownload
            {
                UserId = model.UserId,
                DateCreated = DateTime.Now,
                FileId = Guid.Parse(model.FileId)
            };
            await _unitOf.FileDownload.AddAsync(NewDownlaod);
            _unitOf.Save();
            result.Data = NewDownlaod.MapDataFileDownload();

            return result;
        }
    }
}
