using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Report : RootModelClass
    {
        public string? Details { get; set; }
        public bool  IsActive { get; set; }
        public string?  Title { get; set; }
        public string UserId { get; set; }

        public Guid ContentId { get; set; }
        public DateTime DateCreate { get; set; }

        [ForeignKey(nameof(ContentId))]
        public Content Content { get; set; }
        public Guid TypeReportId { get; set; }

        [ForeignKey(nameof(TypeReportId))]
        public TypeReport TypeReport { get; set; }

    }
}
