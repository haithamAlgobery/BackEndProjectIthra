using FluentValidation;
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
    public class ChangePasswordByAdminDtoValidtor : AbstractValidator<DtoChangePasswordByAdmin>
    {
        public ChangePasswordByAdminDtoValidtor(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.UserId).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
            RuleFor(u => u.NewPassword).NotEmpty().Length(settings.UserValidationSettings.PasswordMinLength, settings.UserValidationSettings.PasswordMaxLength);

        }
    }
}
