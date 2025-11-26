using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.SettingsClass.ValidationSettings
{
    public class DataBasicValidationSettings
    {

            public int TitleMinLength { get; set; }
            public int TitleMaxLength { get; set; }
            public int DescriptionMinLength { get; set; }
            public int DescriptionMaxLength { get; set; }
            public int NameWebMinLength { get; set; }
            public int NameWebMaxLength { get; set; }
      
    }
}
