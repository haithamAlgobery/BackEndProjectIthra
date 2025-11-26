using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoReaction
{
    public class DtoGetReaction
    {
        public string Id { get; set; }
        public string IdReaction { get; set; }
        public string UserId { get; set; }
        public string ContentId { get; set; }
        public DateTime ReactionDate { get; set; }
        public bool ReactionType { get; set; }
    }
}
