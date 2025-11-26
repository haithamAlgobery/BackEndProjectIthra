using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class GlobalNotification :RootModelClass
    {
        
        public string Title { get; set; } = null!;

        public string Message { get; set; } = null!;

        public int ReplaysCount { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
    }
}
