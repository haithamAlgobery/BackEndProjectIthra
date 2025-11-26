using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Like :RootModelClass
    {
        public string UserId { get; set; }
        public DateTime DateCreated { get; set; }

        public bool TypeLike { get; set; }
        public Guid ContentId { get; set; }

        [ForeignKey(nameof(ContentId))]
        public Content Content { get; set; }
    }
}
