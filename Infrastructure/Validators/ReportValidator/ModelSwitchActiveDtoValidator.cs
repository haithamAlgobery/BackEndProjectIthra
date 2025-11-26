using FluentValidation;
using Infrastructure.DtoModels.DtoReaction;
using Infrastructure.DtoModels.DtoReport;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.ReportValidator
{
    public class ModelSwitchActiveDtoValidator : AbstractValidator<DtoModelSwitchActive>
    {
        public ModelSwitchActiveDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.ReportId).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
        }
    
    }
}
