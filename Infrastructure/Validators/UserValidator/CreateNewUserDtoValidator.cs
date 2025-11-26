using FluentValidation;
using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.UserValidator
{
    public class CreateNewUserDtoValidator : AbstractValidator<DtoCreateNewUser>
    {
        public CreateNewUserDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(u=>u.FirstName).NotEmpty().Length(settings.UserValidationSettings.FirstNameMinLength, settings.UserValidationSettings.FirstNameMaxLength);

            RuleFor(u => u.LastName).Length(settings.UserValidationSettings.LastNameMinLength, settings.UserValidationSettings.LastNameMaxLength)
                .When(u => !string.IsNullOrEmpty(u.LastName));


            RuleFor(u=>u.UserName).Length(settings.UserValidationSettings.UserNameMinLength, settings.UserValidationSettings.UserNameMaxLength).When(u => !string.IsNullOrEmpty(u.UserName)); ;
            RuleFor(u => u.Email).EmailAddress().Length(settings.UserValidationSettings.EmailMinLength, settings.UserValidationSettings.EmailMaxLength);
            RuleFor(u => u.Password).NotEmpty().Length(settings.UserValidationSettings.PasswordMinLength, settings.UserValidationSettings.PasswordMaxLength);

            RuleFor(u => u.Phone).Matches(@"^\+?[1-9]\d{8,14}$")
                  .When(u => !string.IsNullOrEmpty(u.Phone));

            RuleFor(u => u.Details).Length(settings.UserValidationSettings.DetailsMinLength, settings.UserValidationSettings.DetailsMaxLength)
               .When(u => !string.IsNullOrEmpty(u.Details));




        }
    }
}
