using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Comment: RootModelClass
    {
        public string CommentText { get; set; }
        public string  UserId { get; set; }
        public Guid ContentId { get; set; }
        [ForeignKey("ContentId")]
        public Content Content { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
