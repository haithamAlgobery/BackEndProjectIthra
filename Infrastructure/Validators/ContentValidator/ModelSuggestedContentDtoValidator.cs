using FluentValidation;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.ContentValidator
{
    public class ModelSuggestedContentDtoValidator : AbstractValidator<DtoModelSuggestedContent>
    {
        public ModelSuggestedContentDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;
            RuleFor(c => c.Take).GreaterThanOrEqualTo(settings.TakeMinCount).LessThanOrEqualTo(settings.TakeMaxCount);

            RuleFor(c => c.Spik).GreaterThanOrEqualTo(settings.SpikMinCount).LessThanOrEqualTo(settings.SpikMaxCount);

            RuleFor(c => c.ContentId).Length(settings.NormailMinLength, settings.NormailMaxLength)
                .When(c => !string.IsNullOrEmpty(c.ContentId));

        }
    }
}
