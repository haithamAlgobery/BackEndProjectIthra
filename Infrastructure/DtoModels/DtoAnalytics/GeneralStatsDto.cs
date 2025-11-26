using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoAnalytics
{
    public class GeneralStatsDto
    {
        public int Users { get; set; }
        public int Contents { get; set; }
        public int Views { get; set; }
        public int Comments { get; set; }
        public int Downloads { get; set; }
    }

    public class ContentTopDto
    {
        public Guid ContentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Views { get; set; }
        public int Likes { get; set; }
        public int Comments { get; set; }
    }

    public class UserTopDto
    {
        public string UserId { get; set; } = string.Empty;
        public int Posts { get; set; }
        public int Views { get; set; }
        public int Likes { get; set; }
        public int Comments { get; set; }
    }

    public class DailyUsageDto
    {
        public DateTime Date { get; set; }
        public int Posts { get; set; }
        public int Views { get; set; }
    }

    public class UserActivityDto
    {
        public string UserId { get; set; } = string.Empty;
        public int Posts { get; set; }
        public int Views { get; set; }
        public int Comments { get; set; }
        public int Likes { get; set; }
        public int Downloads { get; set; }
    }
}
