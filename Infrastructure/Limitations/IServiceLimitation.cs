using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Limitations
{
    public interface IServiceLimitation
    {
        Task<string?> ContentLimitation(string userId, Types typeContent);
        Task<string?> CommentByUserLimitation(string userId, string contentId);
        Task<string?> CommentLimitation( string contentId);
        string? TagsLimitation(List<string> tags);
        Task<string?> FileLimitationByContentiId(string contentId);
        Task<string?> ResuorceLimitationByContentiId(string contentId);

    }
}
