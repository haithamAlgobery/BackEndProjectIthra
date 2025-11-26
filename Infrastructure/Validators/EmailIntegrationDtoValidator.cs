using FluentValidation;
using Infrastructure.DtoModels.DtoDataBasic;
using Infrastructure.DtoModels.DtoEmail;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators
{
    public class EmailIntegrationDtoValidator : AbstractValidator<EmailIntegrationDto>
    {
        public EmailIntegrationDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.Subject).NotEmpty().Length(settings.ContentValidationSettings.TitleMinLength, settings.ContentValidationSettings.TitleMaxLength);
            RuleFor(c => c.Body).NotEmpty().Length(settings.ContentValidationSettings.DetailsMinLength, settings.ContentValidationSettings.DetailsMaxLength) ;
            RuleFor(c => c.UserId).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
        }
    }
}
