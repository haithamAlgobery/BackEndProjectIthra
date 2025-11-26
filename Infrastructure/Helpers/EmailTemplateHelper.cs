using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers
{
    public class EmailTemplateHelper
    {
        private static readonly string TemplatesFolder = Path.Combine(Directory.GetCurrentDirectory(), "Templates");
        public static async Task<string> GetTemplateAsync(string templateName, Dictionary<string, string> values)
        {
            var path = Path.Combine(TemplatesFolder, templateName + ".html");
            var template = await File.ReadAllTextAsync(path);

            foreach (var kv in values)
            {
                template = template.Replace("{{" + kv.Key + "}}", kv.Value);
            }

            return template;
        }
    }
}
