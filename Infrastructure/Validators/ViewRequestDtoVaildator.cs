using FluentValidation;
using Infrastructure.DtoModels.DtoTypeContent;
using Infrastructure.DtoModels.DtoView;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators
{
    public class ViewRequestDtoVaildator : AbstractValidator<RegisterViewsRequest>
    {
        public ViewRequestDtoVaildator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            //RuleFor(c => c.ContentIds).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);

        }
    }
}
