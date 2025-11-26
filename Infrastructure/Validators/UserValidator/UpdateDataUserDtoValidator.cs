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
    public class UpdateDataUserDtoValidator : AbstractValidator<DtoUpdateDataUser>
    {
        public UpdateDataUserDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(u => u.FirstName).NotEmpty().Length(settings.UserValidationSettings.FirstNameMinLength, settings.UserValidationSettings.FirstNameMaxLength);

            RuleFor(u => u.LastName).Length(settings.UserValidationSettings.LastNameMinLength, settings.UserValidationSettings.LastNameMaxLength)
                .When(u => !string.IsNullOrEmpty(u.LastName));
            RuleFor(u => u.PhoneNumber).Matches(@"^\+?[1-9]\d{8,14}$")
                  .When(u => !string.IsNullOrEmpty(u.PhoneNumber));

            RuleFor(u => u.Details).Length(settings.UserValidationSettings.DetailsMinLength, settings.UserValidationSettings.DetailsMaxLength)
               .When(u => !string.IsNullOrEmpty(u.Details));



        }
    }
}
