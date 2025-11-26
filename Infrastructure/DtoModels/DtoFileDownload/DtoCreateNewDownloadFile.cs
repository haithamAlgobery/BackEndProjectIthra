using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoFileDownload
{
    public class DtoCreateNewDownloadFile
    {
        public string UserId { get; set; }
        public string FileId { get; set; }
    }
}
