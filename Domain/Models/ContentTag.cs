using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class ContentTag :RootModelClass
    {
        public Guid TagId { get; set; }
        [ForeignKey(nameof(TagId))]
        public Tag Tag { get; set; }
        public Guid ContentId { get; set; }

        [ForeignKey(nameof(ContentId))]
        public Content Content { get; set; }

    }
}
