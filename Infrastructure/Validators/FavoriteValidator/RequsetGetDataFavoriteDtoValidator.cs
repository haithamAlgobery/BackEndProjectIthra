using FluentValidation;
using Infrastructure.DtoModels.DtoDataBasic;
using Infrastructure.DtoModels.DtoFavorite;
using Infrastructure.SettingsClass.ValidationSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Validators.FavoriteValidator
{
    public class RequsetGetDataFavoriteDtoValidator : AbstractValidator<DtoRequsetGetDataFavorite>
    {
        public RequsetGetDataFavoriteDtoValidator(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;
            RuleFor(c => c.Take).GreaterThanOrEqualTo(settings.TakeMinCount).LessThanOrEqualTo(settings.TakeMaxCount);

            RuleFor(c => c.Spik).GreaterThanOrEqualTo(settings.SpikMinCount).LessThanOrEqualTo(settings.SpikMaxCount);
        }

    }
}
