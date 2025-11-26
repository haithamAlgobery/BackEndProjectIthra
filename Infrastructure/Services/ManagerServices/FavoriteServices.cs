using Domain.Models;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoFavorite;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Helpers;
using Infrastructure.Services.IManagerServices;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class FavoriteServices :IFavoriteServices
    {
        public FavoriteServices(IUnitOfWork unitOf, IContentServices contentServices, UserManager<ModelUser> userManager)
        {
            _unitOf = unitOf;
            _contentServices = contentServices;
            _userManager = userManager;
           
        }

        private IUnitOfWork _unitOf { get; }
        private IContentServices _contentServices { get; }
        public UserManager<ModelUser> _userManager { get; }

        public async Task<IResultProcessing<string>> ProcessingRequstFavorite(DtoRequestFavorite model)
        {
           var result = new ResultProcessing<string>();


            var content = await _contentServices.GetContentById(model.ContentId, false);

            if (content == null)
            {
                result.Message = "Error: Id Content not found.";
                return result;

            }


            Love? love= await _unitOf.Favorite.GetFavoriteByContentIdAndUserId(Guid.Parse(model.ContentId),model.UserId!);

            if (love == null) {

                //Create New Favorite

                Love newLove = new Love
                {
                    UserId = model.UserId!,
                    ContentId = Guid.Parse(model.ContentId),
                    DateCreated = DateTime.Now,
                };

                await _unitOf.Favorite.AddAsync(newLove);
                _unitOf.Save();

                result.IsSccess = true;
                result.Message = "Create New Favorite";
            }
            else
            {
                //Delete Favorite
                await _unitOf.Favorite.DeleteAsync(love.Id);
                _unitOf.Save();
                result.IsSccess = true;
                result.Message = "Deleted to Favorite";


            }


            return result;
        }

        public async Task<IResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>> ProcessingGetDataFavoriteLazy(DtoRequsetGetDataFavorite model)
        {
           var result= new ResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>();


          
            result.IsSccess= true;
            result.Data = await _unitOf.Favorite.GetDataFavoriteLazy(model,_userManager);
            return result;
        }
    }
}
