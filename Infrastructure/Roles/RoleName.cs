using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Roles
{
    public class RoleName
    {
        public const string Admin = "Admin";
        public const string Moderator = "Moderator";
        public const string Editor = "Editor";
        public const string User = "User";

        public static readonly string AdminId = "1";
        public static readonly string ModeratorId = "2";
        public static readonly string EditorId = "3";
        public static readonly string UserId = "4";
    }
}
