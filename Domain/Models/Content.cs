using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Content :RootModelClass
    {
        public string Title { get; set; }
        public string? SecondaryTitle { get; set; }
        public string? Description { get; set; }
        public DateTime DateCreate { get; set; }

        public string UserId { get; set; }
        public string? UrlImage { get; set; }
        public Guid CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public Categories Category { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateUpdate { get; set; }
        [ForeignKey(nameof(TypeId))]
        public Types Types { get; set; }
        public Guid TypeId { get; set; }

        public ICollection<Resource>? Resource { get; set; }
        public ICollection<Files>? Files { get; set; }
        public ICollection<ContentTag>? ContentTags { get; set; }

        public ICollection<Showing>? Showings { get; set; }
        public ICollection<Like>? Likes { get; set; }
        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Love>? Loves { get; set; }
        public ICollection<Report>? Reports { get; set; }



    }
}
