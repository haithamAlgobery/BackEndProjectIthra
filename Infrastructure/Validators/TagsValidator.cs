using FluentValidation;
using Infrastructure.DtoModels.DtoTag;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators
{
    public class TagsValidator : AbstractValidator<TagsUpdateDto>
    {
        public TagsValidator(IOptions<ValidationSettings> options)
    { 
        var settings = options.Value;

        RuleFor(c => c.ContentId).Length(settings.NormailMinLength, settings.NormailMaxLength).When(c => !string.IsNullOrEmpty(c.ContentId)); ;
            RuleForEach(c => c.Tags).NotEmpty()
               .MinimumLength(settings.TagMinLength).MaximumLength(settings.TagMaxLength);

        }
}
}
