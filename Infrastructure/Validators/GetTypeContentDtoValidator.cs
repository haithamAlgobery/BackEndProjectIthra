using FluentValidation;
using Infrastructure.DtoModels.DtoTypeContent;
using Infrastructure.DtoModels.DtoTypeReport;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators
{
    public class GetTypeContentDtoValidator: AbstractValidator<DtoGetTypeContent>
    {
        public GetTypeContentDtoValidator(IOptions<ValidationSettings> options)
    {
        var settings = options.Value;

        RuleFor(c => c.Title).NotEmpty().Length(settings.ContentValidationSettings.TitleMinLength, settings.ContentValidationSettings.TitleMaxLength);
        RuleFor(c => c.Code).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);

    }
}
}
