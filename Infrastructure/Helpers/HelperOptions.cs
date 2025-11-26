using Infrastructure.SettingsClass;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers
{
    public class HelperOptions
    {
        private readonly AppSettings _settings;

        public HelperOptions(IOptions<AppSettings> options)
        {
            _settings = options.Value;
            
        }
       
    }
}
