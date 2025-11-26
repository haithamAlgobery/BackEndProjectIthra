using FluentValidation;
using Infrastructure.DtoModels.DtoDataBasic;
using Infrastructure.DtoModels.DtoReaction;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators
{
    public class OperationsReactionDtoValidator : AbstractValidator<DtoOperationsReaction>
    {
        public OperationsReactionDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.ContentId).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
        }
    }
}
