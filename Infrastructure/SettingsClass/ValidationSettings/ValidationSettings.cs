using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.SettingsClass.ValidationSettings
{
    public class ValidationSettings
    {
        public ContentValidationSettings ContentValidationSettings { get; set; }
        public UserValidationSettings UserValidationSettings { get; set; }
        public DataBasicValidationSettings DataBasicValidationSettings { get; set; }
        public int NormailMinLength { get; set; }
        public int NormailMaxLength { get; set; }
        public int TagMinLength { get; set; }
        public int TagMaxLength { get; set; }

        public int SearchKeyMaxLength { get; set; }
        public int SearchKeyMinLength { get; set; }
        public int TakeMinCount { get; set; }
        public int TakeMaxCount { get; set; }
        public int SpikMinCount { get; set; }
        public int SpikMaxCount { get; set; }

        public int CommentTextMinLength { get; set; }
        public int CommentTextMaxLength { get; set; }


    }
}
