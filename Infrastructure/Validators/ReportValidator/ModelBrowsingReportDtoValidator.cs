using FluentValidation;
using Infrastructure.DtoModels.DtoContent;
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
    public class ModelBrowsingReportDtoValidator : AbstractValidator<DtoModelBrowsingReport>
    {
        public ModelBrowsingReportDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;
            RuleFor(c => c.Take).GreaterThanOrEqualTo(settings.TakeMinCount).LessThanOrEqualTo(settings.TakeMaxCount);

            RuleFor(c => c.Spik).GreaterThanOrEqualTo(settings.SpikMinCount).LessThanOrEqualTo(settings.SpikMaxCount);

            RuleFor(c => c.SearchKey).Length(settings.SearchKeyMinLength, settings.SearchKeyMaxLength)
                 .When(c => !string.IsNullOrEmpty(c.SearchKey));

            RuleFor(c => c.ContentId).Length(settings.NormailMinLength, settings.NormailMaxLength)
                .When(c => !string.IsNullOrEmpty(c.ContentId));

            RuleFor(c => c.TypeReportId).Length(settings.NormailMinLength, settings.NormailMaxLength)
             .When(c => !string.IsNullOrEmpty(c.TypeReportId));

            RuleFor(c => c.UserId).Length(settings.NormailMinLength, settings.NormailMaxLength)
              .When(c => !string.IsNullOrEmpty(c.UserId));




        }
    }
}
