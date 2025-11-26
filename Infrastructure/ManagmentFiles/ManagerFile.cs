using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ManagmentFiles
{
    public class ManagerFile :IManagerFiles
    {
        public async Task<bool> UploadFile(string fileName, IFormFile file, string path)
        {

            if (file != null)
            {

                string fullPath = Path.Combine(path, fileName);
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                return true;
            }
            else
            {
                return false;
            }


        }

        public async Task DeleteFile(string Nameurl, string FullPath)
        {
            //delete file old

            try
            {
                string oldFullName = Path.Combine(FullPath, Nameurl);


                if (System.IO.File.Exists(oldFullName))
                {
                    System.IO.File.Delete(oldFullName);

                }
            }
            catch (Exception ex) { }


        }

        public async Task<bool> CheckFileIsImage(IFormFile file)
        {
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp" };
            if (allowedTypes.Contains(file.ContentType.ToLower()))
                return true;

            return false;
        }
        public async Task<bool> CheckFileMaxSizeMB(IFormFile file, int MunmmSize)
        {
            if (file.Length > MunmmSize * 1024 * 1024)
                return false;
            return true;
        }

        public async Task<bool> CheckFileIsVideo(IFormFile file)
        {
            // أنواع الفيديو المقبولة
            var allowedVideoTypes = new[]
            {
        "video/mp4",
        "video/quicktime",     // .mov
        "video/x-msvideo",     // .avi
        "video/x-ms-wmv",      // .wmv
        "video/webm",
        "video/mpeg",          // .mpeg
        "video/3gpp",          // .3gp
        "video/ogg"            // .ogv
    };

            // الامتدادات المقبولة
            var allowedExtensions = new[]
            {
        ".mp4", ".mov", ".avi", ".wmv", ".webm", ".mpeg", ".3gp", ".ogv"
    };

            // التأكد من ContentType
            var isTypeValid = allowedVideoTypes.Contains(file.ContentType.ToLower());

            // التأكد من امتداد الملف
            var extension = Path.GetExtension(file.FileName).ToLower();
            var isExtensionValid = allowedExtensions.Contains(extension);

            return isTypeValid && isExtensionValid;
        }

        public  string ReadextensionFile(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            return extension;

        }
        public double GetFileSizeInMB(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return 0;

            // حجم الملف بالبايت ÷ 1024 ÷ 1024 = الحجم بالميجابايت
            double sizeInMB = file.Length / (1024.0 * 1024.0);
            return Math.Round(sizeInMB, 2); // التقريب لرقمين بعد الفاصلة
        }

    }
}
