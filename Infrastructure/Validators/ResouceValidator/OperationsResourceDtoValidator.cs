using FluentValidation;
using Infrastructure.DtoModels.DtoFile;
using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.ResouceValidator
{
    public class OperationsResourceDtoValidator : AbstractValidator<DtoOperationsResource>
    {
        public OperationsResourceDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.Title).NotEmpty().Length(settings.ContentValidationSettings.TitleMinLength, settings.ContentValidationSettings.TitleMaxLength);
            RuleFor(c => c.Details).NotEmpty().Length(settings.ContentValidationSettings.DetailsMinLength, settings.ContentValidationSettings.DetailsMaxLength);
            RuleFor(c => c.ContentId).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
            RuleFor(c => c.Url).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
            
        }
    }
}
