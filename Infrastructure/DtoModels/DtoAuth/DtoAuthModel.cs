using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoAuth
{
    public class DtoAuthModel
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public bool IsAuth { get; set; }
        public string UrlImage { get; set; }
        public DateTime ExpireOn { get; set; }

        public DateTime RefreshTokenExpireOn { get; set; }
        public string RefreshToken { get; set; }

        public List<string> Roles { get; set; }
    }
}
