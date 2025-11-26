using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.SettingsClass
{
    public class AppSettings
    {
        public PathsSettings Paths { get; set; }
        public string Research { get; set; }
        public SizesSettings Sizes { get; set; }
        public LimitsSettings Limits { get; set; }
        public CacheSettings Cache { get; set; }
        public string LoginPage { get; set; }

    }
}
