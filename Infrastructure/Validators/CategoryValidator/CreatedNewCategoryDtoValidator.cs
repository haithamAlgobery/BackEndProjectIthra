using FluentValidation;
using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.CategoryValidator
{
    public class CreatedNewCategoryDtoValidator : AbstractValidator<DtoCreatedNewCategory>
    {
        public CreatedNewCategoryDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.Description).NotEmpty().Length(settings.ContentValidationSettings.DetailsMinLength,settings.ContentValidationSettings.DetailsMaxLength);
            RuleFor(c => c.Title).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
            RuleFor(c => c.Icon).Length(settings.NormailMinLength, settings.NormailMaxLength)
            .When(c => !string.IsNullOrEmpty(c.Icon));

            RuleFor(c => c.CategoryMainId).Length(settings.NormailMinLength, settings.NormailMaxLength)
              .When(c => !string.IsNullOrEmpty(c.CategoryMainId));
 


        }
    }
}
