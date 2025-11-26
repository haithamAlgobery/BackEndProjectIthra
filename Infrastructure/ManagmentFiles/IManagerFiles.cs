using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ManagmentFiles
{
    public interface IManagerFiles
    {
        Task<bool> UploadFile(string fileName, IFormFile file, string path);
        Task DeleteFile(string Nameurl, string FullPath);
        Task<bool> CheckFileIsImage(IFormFile file);
        Task<bool> CheckFileIsVideo(IFormFile file);
        Task<bool> CheckFileMaxSizeMB(IFormFile file, int MunmmSize);
        string ReadextensionFile(IFormFile file);
        double GetFileSizeInMB(IFormFile file);
    }
}
