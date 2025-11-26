using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Categories :RootModelClass
    {
        public string Title { get; set; }
        public string? Description { get; set; }

        public Guid? CategoryId  { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public Categories? Category { get; set; }
        public DateTime DateCreated { get; set; }
        public string? UrlImage { get; set; }
        public string? Icon { get; set; }
        public string UserId { get; set; }

        // Children
        public ICollection<Categories> Children { get; set; }
    }
}
