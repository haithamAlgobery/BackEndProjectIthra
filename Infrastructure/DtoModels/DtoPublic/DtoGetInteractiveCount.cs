using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoPublic
{
    public class DtoGetInteractiveCount
    {
        public int ShowCount { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public int NotLikeCount { get; set; }
    }
}
