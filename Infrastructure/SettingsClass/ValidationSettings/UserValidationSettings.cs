using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.SettingsClass.ValidationSettings
{
    public class UserValidationSettings
    {

            public int FirstNameMinLength { get; set; }
            public int FirstNameMaxLength { get; set; }
            public int LastNameMinLength { get; set; }
            public int LastNameMaxLength { get; set; }
            public int UserNameMinLength { get; set; }
            public int UserNameMaxLength { get; set; }
            public int EmailMinLength { get; set; }
            public int EmailMaxLength { get; set; }
            public int PasswordMinLength { get; set; }
            public int PasswordMaxLength { get; set; }
            public int DetailsMinLength { get; set; }
            public int DetailsMaxLength { get; set; }
        

    }
}
