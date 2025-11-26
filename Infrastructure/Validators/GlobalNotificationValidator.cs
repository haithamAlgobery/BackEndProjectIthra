using FluentValidation;
using Infrastructure.DtoModels.DtoGlobalNotifications;
using Infrastructure.DtoModels.DtoRole;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators
{
    public class GlobalNotificationValidator : AbstractValidator<CreateAndUpdateGlobalNotificationDto>
    {
        public GlobalNotificationValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.Title).NotEmpty().Length(settings.ContentValidationSettings.TitleMinLength, settings.ContentValidationSettings.TitleMaxLength);
            RuleFor(c => c.Message).NotEmpty().Length(settings.ContentValidationSettings.DetailsMinLength, settings.ContentValidationSettings.DetailsMaxLength);

        }
    }
}

