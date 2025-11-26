using FluentValidation;
using Infrastructure.DtoModels.DtoFile;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.FileValidator
{
    public class UpdateFileDtoValidtor : AbstractValidator<DtoUpdateFile>
    {
        public UpdateFileDtoValidtor(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.Title).NotEmpty().Length(settings.ContentValidationSettings.TitleMinLength, settings.ContentValidationSettings.TitleMaxLength);
            RuleFor(c => c.Details).NotEmpty().Length(settings.ContentValidationSettings.DetailsMinLength, settings.ContentValidationSettings.DetailsMaxLength);
            RuleFor(c => c.Id).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);

        }
    }
}
