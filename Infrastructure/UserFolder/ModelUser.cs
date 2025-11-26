using Domain.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.UserFolder
{
    public class ModelUser :IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UrlImage { get; set; }
        public string? Details { get; set; }
        public bool MyIsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public List<RefreshToken>? RefreshTokens { get; set; }
        public List<Content>? Contents { get; set; }
        public ICollection<Showing>? Showings { get; set; }
        public ICollection<Like>? Likes { get; set; }
        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Love>? Loves { get; set; }
        public ICollection<Report>? Reports { get; set; }

    }
}
