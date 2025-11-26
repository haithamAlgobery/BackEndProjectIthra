using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.SettingsClass.ValidationSettings
{
    public class ContentValidationSettings
    {

        public int TitleMinLength { get; set; }
        public int TitleMaxLength { get; set; }
        public int DetailsMinLength { get; set; }
        public int DetailsMaxLength { get; set; }
        public int DescriptionMinLength { get; set; }
        public int DescriptionMaxLength { get; set; }

    }
}
