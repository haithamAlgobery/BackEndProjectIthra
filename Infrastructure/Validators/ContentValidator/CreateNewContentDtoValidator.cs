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
    public class CreateNewContentDtoValidator :AbstractValidator<DtoCreateNewContent>
    {
        public CreateNewContentDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

           RuleFor(c => c.Title)
                .NotEmpty()
                .MinimumLength(settings.ContentValidationSettings.TitleMinLength).MaximumLength(settings.ContentValidationSettings.TitleMaxLength);

           RuleFor(c => c.Details)
              .NotEmpty()
              .MinimumLength(settings.ContentValidationSettings.DetailsMinLength).MaximumLength(settings.ContentValidationSettings.DetailsMaxLength);

           RuleFor(c => c.Description).MinimumLength(settings.ContentValidationSettings.DescriptionMinLength).MaximumLength(settings.ContentValidationSettings.DescriptionMaxLength)
                .When(c => !string.IsNullOrEmpty(c.Description));

           RuleFor(c => c.CategoryId)
              .NotEmpty()
              .MinimumLength(settings.NormailMinLength).MaximumLength(settings.NormailMaxLength);

           RuleFor(c => c.TypeCode)
           .NotEmpty()
           .MinimumLength(settings.NormailMinLength).MaximumLength(settings.NormailMaxLength);

           RuleForEach(c => c.Tags)
           .MinimumLength(settings.TagMinLength).MaximumLength(settings.TagMaxLength);

         
        }


    }
}
