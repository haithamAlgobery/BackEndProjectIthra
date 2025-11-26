using FluentValidation;
using Infrastructure.DtoModels.DtoComment;
using Infrastructure.DtoModels.DtoDataBasic;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators
{
    public class UpdateDataBasicValidtor : AbstractValidator<DtoUpdateDataBasic>
    {
        public UpdateDataBasicValidtor(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.Title).NotEmpty().Length(settings.DataBasicValidationSettings.TitleMinLength, settings.DataBasicValidationSettings.TitleMaxLength);
            RuleFor(c => c.NameWeb).NotEmpty().Length(settings.DataBasicValidationSettings.NameWebMinLength, settings.DataBasicValidationSettings.NameWebMaxLength);
            RuleFor(c => c.Description).NotEmpty().Length(settings.DataBasicValidationSettings.DescriptionMinLength, settings.DataBasicValidationSettings.DescriptionMaxLength);

        }
    }
}
