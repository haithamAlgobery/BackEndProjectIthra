using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Registry :RootModelClass
    {
        public string UserId { get; set; }
        public string? Title { get; set; }
        public string?  Details { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsRead { get; set; }
    }
}
