using FluentValidation;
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
    public class RequestFavoriteDtoValidtor : AbstractValidator<DtoRequestFavorite>
    {
        public RequestFavoriteDtoValidtor(IOptions<ValidationSettings> options)
        {
            var settings = options.Value;
            RuleFor(c => c.ContentId).NotEmpty().Length(settings.NormailMinLength, settings.NormailMaxLength);

        }
    }
}
