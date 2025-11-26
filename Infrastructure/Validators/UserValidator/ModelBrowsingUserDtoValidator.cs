using FluentValidation;
using Infrastructure.DtoModels.DtoReport;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.UserValidator
{
    public class ModelBrowsingUserDtoValidator : AbstractValidator<DtoModelBrowsingUser>
    {
        public ModelBrowsingUserDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;
            RuleFor(c => c.Take).GreaterThanOrEqualTo(settings.TakeMinCount).LessThanOrEqualTo(settings.TakeMaxCount);

            RuleFor(c => c.Spik).GreaterThanOrEqualTo(settings.SpikMinCount).LessThanOrEqualTo(settings.SpikMaxCount);

            RuleFor(c => c.SearchKey).Length(settings.SearchKeyMinLength, settings.SearchKeyMaxLength)
                 .When(c => !string.IsNullOrEmpty(c.SearchKey));


            RuleFor(c => c.Roles).Length(settings.NormailMinLength, settings.NormailMaxLength)
              .When(c => !string.IsNullOrEmpty(c.Roles));




        }
    }
}
