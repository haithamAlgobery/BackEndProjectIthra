using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoFileDownload
{
    public class DtoGetFileDownload
    {
        public string Id { get; set; }
        public string FileId { get; set; }
        public DateTime DownloadDate { get; set; }
        public string UserId { get; set; }

    }
}
