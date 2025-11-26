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
    public class ModelBrowsingValidator : AbstractValidator<DtoModelBrowsing>
    {
        public ModelBrowsingValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;
            RuleFor(c=>c.Take).GreaterThanOrEqualTo(settings.TakeMinCount).LessThanOrEqualTo(settings.TakeMaxCount);
          
            RuleFor(c => c.Skip).GreaterThanOrEqualTo(settings.SpikMinCount).LessThanOrEqualTo(settings.SpikMaxCount);

            RuleFor(c => c.SearchKey).Length(settings.SearchKeyMinLength,settings.SearchKeyMaxLength)
                 .When(c => !string.IsNullOrEmpty(c.SearchKey));

            RuleFor(c => c.CategoryId).Length(settings.NormailMinLength, settings.NormailMaxLength)
                .When(c => !string.IsNullOrEmpty(c.CategoryId));

            RuleFor(c => c.Type).Length(settings.NormailMinLength, settings.NormailMaxLength)
             .When(c => !string.IsNullOrEmpty(c.Type));

            RuleFor(c => c.UserName).Length(settings.NormailMinLength, settings.NormailMaxLength)
              .When(c => !string.IsNullOrEmpty(c.UserName));


            RuleFor(c => c.Sort).Length(settings.NormailMinLength, settings.NormailMaxLength)
              .When(c => !string.IsNullOrEmpty(c.Sort));

        

        }

    }
}
