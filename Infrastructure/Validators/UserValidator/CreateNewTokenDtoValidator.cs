using FluentValidation;
using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.UserValidator
{
    public class CreateNewTokenDtoValidator : AbstractValidator<DtoCreateNewToken>
    {
        public CreateNewTokenDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

       

            RuleFor(u => u.Email).EmailAddress().Length(settings.UserValidationSettings.EmailMinLength, settings.UserValidationSettings.EmailMaxLength);
            RuleFor(u => u.Password).NotEmpty().Length(settings.UserValidationSettings.PasswordMinLength, settings.UserValidationSettings.PasswordMaxLength);





        }
    }
}
