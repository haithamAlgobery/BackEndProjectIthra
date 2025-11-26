using FluentValidation;
using Infrastructure.DtoModels.DtoComment;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.CommentValidator
{
    public class UpdateCommentDtoValidator : AbstractValidator<DtoUpdateComment>
    {
        public UpdateCommentDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;

            RuleFor(c => c.CommentText).NotEmpty().Length(settings.CommentTextMinLength, settings.CommentTextMaxLength);
            RuleFor(c => c.CommentId).Length(settings.NormailMinLength, settings.NormailMaxLength).When(c => !string.IsNullOrEmpty(c.CommentId)); ;


        }
    }
}
