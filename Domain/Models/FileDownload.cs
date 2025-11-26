using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class FileDownload :RootModelClass
    {
  
        public string UserId { get; set; }
        public Guid FileId { get; set; }
        [ForeignKey("FileId")]
        public Files? File { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
