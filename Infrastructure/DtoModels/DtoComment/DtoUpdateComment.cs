using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoComment
{
    public class DtoUpdateComment
    {
        public string CommentText { get; set; }
        [JsonIgnore]
        public string? CommentId { get; set; }

        [JsonIgnore]
        public string? UserId { get; set; }
    }
}
