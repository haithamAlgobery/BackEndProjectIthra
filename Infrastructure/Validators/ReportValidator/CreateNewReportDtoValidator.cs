using FluentValidation;
using Infrastructure.DtoModels.DtoCategory;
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
    public class CreateNewReportDtoValidator : AbstractValidator<DtoCreateNewReport>
    {
        public CreateNewReportDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.Title).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
            RuleFor(c => c.Detail).Length(settings.ContentValidationSettings.DetailsMinLength, settings.ContentValidationSettings.DetailsMaxLength)
                .When(c => !string.IsNullOrEmpty(c.Detail)); ;
            RuleFor(c => c.ContentId).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);
            RuleFor(c => c.TypeReportId).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);




        }
    }
}
