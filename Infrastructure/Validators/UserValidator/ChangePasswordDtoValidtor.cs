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
    public class ChangePasswordDtoValidtor : AbstractValidator<DtoChangePassword>
    {
        public ChangePasswordDtoValidtor(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(u => u.NewPassword).NotEmpty().Length(settings.UserValidationSettings.PasswordMinLength, settings.UserValidationSettings.PasswordMaxLength);
            RuleFor(u => u.CurrentPassword).NotEmpty().Length(settings.UserValidationSettings.PasswordMinLength, settings.UserValidationSettings.PasswordMaxLength);



        }
    }
}
