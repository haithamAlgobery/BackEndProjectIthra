using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Files :RootModelClass
    {
        public string? Type { get; set; }
        public string? Path { get; set; }
        public string? Name { get; set; }
        public  string? Details { get; set; }
        public double Size { get; set; }
        public Guid ContentId { get; set; }

        [ForeignKey(nameof(ContentId))]
        public Content Content { get; set; }
        public DateTime DateCreated { get; set; }

    }
}
