using Domain.Models;
using Infrastructure.ContentBrowserCache;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.Helpers;
using Infrastructure.Services.IManagerServices;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class ContentBrowserServices : IContentBrowserServices
    {
        private readonly IContentBrowserRepository _contentBrowserRepository;
        private readonly ICategoryServices _categoryServices;
        private readonly ITypeContentServices _typeContent;
        private readonly UserManager<ModelUser> _userManager;
        private readonly IContentBrowserCache _contentBrowserCache;

        public ContentBrowserServices(IContentBrowserRepository contentBrowserRepository,ICategoryServices categoryServices, ITypeContentServices typeContent, UserManager<ModelUser> userManager, IContentBrowserCache contentBrowserCache)
        {
            _contentBrowserRepository = contentBrowserRepository;
            _categoryServices = categoryServices;
            _typeContent = typeContent;
            _userManager = userManager;
            _contentBrowserCache = contentBrowserCache;
        }




        public async Task<IResultProcessing<DtoGetFullContent>> GetFullDataContent(string contentId, string userId, bool IsAdmin)
        {
            var result = new ResultProcessing<DtoGetFullContent>();


            var Content = await GetContentNotDto(contentId);


            if (Content == null)
            {
                result.Message = "Error: Id Content not found.";
                return result;
            }

            if (!IsAdmin) {

                if (!Content.IsActive)
                {
                    result.Message = "Error: Id Content not found.";
                    return result;
                }
            }

            var getData = await _contentBrowserRepository.GetFullContentByIdDtoAsync(Content.Id, userId);

            // استعلام منفصل لجلب بيانات المستخدم المرتبط
            var user = await _userManager.FindByIdAsync(getData.Content.UserId);
            if (user != null)
            {
                getData.ShortDetailsUser = MappingData.MapTheShortDetailsUser(user);
            }



            result.IsSccess = true;
            result.Data = getData;

            return result;
        }


        public async Task<IResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>> ProcessingDataBrowsing(DtoModelBrowsing model, string? userId)
        {
            var result = new ResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>();

            // 1. تحقق من المعرفات/القيم (مثل CheckIdsBrowsingView)
            var check = await CheckIdsBrowsingView(model.Type, model.CategoryId);
            if (!string.IsNullOrEmpty(check))
            {
                result.Message = check;
                return result;
            }


            if (!string.IsNullOrEmpty(model.UserName))
            {
                var user = await _userManager.FindByNameAsync(model.UserName);
                if (user == null)
                {

                    result.Message = "Error: User Id not found.";
                    return result;

                }

                model.UserName = user.Id;

            }



            if (!string.IsNullOrEmpty(model.Type))
            {
                var typeContent = await _typeContent.GetTypesNotDtoAsync(model.Type);
                model.Type = typeContent.Id.ToString();
            }



            // 2. قرار الاستفادة من الكاش
            var isCacheCandidate = string.IsNullOrEmpty(model.UserName)
                                  && string.IsNullOrEmpty(model.SearchKey);
                                 

            IEnumerable<CachedContentDto>? cached = null;
            if (isCacheCandidate)
            {
                cached = await _contentBrowserCache.GetAsync(model);
            }

            if (cached == null)
            {
                // جلب من DB وإنشاء الكاش
                var fresh = await _contentBrowserRepository.GetCachedContentsAsync(model);
                if (isCacheCandidate)
                {
                    await _contentBrowserCache.SetAsync(model, fresh);
                }
                cached = fresh;
            }

            // 3. إذا كان المستخدم موثّقًا - جلب تفاعلاته على مجموعة الـ contentIds دفعة واحدة
            var contentIds = cached.Select(c => c.ContentId).ToList();
            Dictionary<string, DtoGetMyInteractiveToContent> userInteractions = new();
            if (!string.IsNullOrEmpty(userId))
            {
                userInteractions = await _contentBrowserRepository.GetUserInteractionsForContentIds(userId, contentIds);
                // DtoMyInteraction: { ContentId, IsLike, IsNotLike, IsLove }
            }

            // 4. تحويل إلى DTO النهائي مع overlay
            var final = cached.Select(c => {
                var dto = new DtoGetDataContentBrowsing
                {
                    
                    Content = c.Content,
                    InteractiveCounts = c.InteractiveCounts,
                    ShortDetailsUser = c.ShortDetailsUser,
                    Category = c.Category,
                    MyInterActive = new DtoGetMyInteractiveToContent()
                };

                if (!string.IsNullOrEmpty(userId) && userInteractions.TryGetValue(c.ContentId, out var inter))
                {
                    dto.MyInterActive.IsLike = inter.IsLike;
                    dto.MyInterActive.IsNotLike = inter.IsNotLike;
                    dto.MyInterActive.IsLove = inter.IsLove;
                }

                return dto;
            }).ToList();

            result.Data = final;
            result.IsSccess = true;
            return result;
        }



        public async Task<IResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>> ProcessingGetSuggestedContentsAsync(DtoModelSuggestedContent model)
        {
            var result = new ResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>();


            var Content = await GetContentNotDto(model.ContentId);

            if (Content == null)
            {
                result.Message = "Error: Id Content not found.";
                return result;
            }

           


            result.Data = await _contentBrowserRepository.GetSuggestedContentsAsync(model);
            result.IsSccess = true;

            return result;


        }
        public async Task<IResultProcessing<IEnumerable<DtoGetContent>>> ProcessingDataBrowsingByAdmin(DtoModelBrowsingByAdmin model)
        {

            var result = new ResultProcessing<IEnumerable<DtoGetContent>>();

            string? resultCheckIds = await CheckIdsBrowsing(model.Type, model.UserId, model.CategoryId);

            if (!string.IsNullOrEmpty(resultCheckIds))
            {
                result.Message = resultCheckIds;
                return result;
            }

            if (!string.IsNullOrEmpty(model.Type))
            {
                var typeContent = await _typeContent.GetTypesNotDtoAsync(model.Type);
                model.Type = typeContent.Id.ToString();
            }


            result.Data=await _contentBrowserRepository.GetDataBrowsingByAdmin(model);
            result.IsSccess = true;
            return result;
        }

        private async Task<Content?> GetContentNotDto(string IdContent)
        {
            if (!Guid.TryParse(IdContent, out var id))
            {

                return null;
            }

            try
            {

                return await _contentBrowserRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        private async Task<string?> CheckIdsBrowsing(string? type,string? userId,string? categoryId)
        {


            if (!string.IsNullOrEmpty(categoryId))
            {
                var Category = await _categoryServices.GetCategoryById(categoryId);
                if (Category == null)
                {
                    return "Error: Id category not found.";
                    
                }
            }


            if (!string.IsNullOrEmpty(type))
            {

                if (await _typeContent.GetTypeContentByCode(type) == null)
                {
                    return "Error: Code Type not found.";
                   

                }

              
            }


            if (!string.IsNullOrEmpty(userId))
            {

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return "Error: User Id not found.";
               
                }

            }

            return string.Empty;


        }



        private async Task<string?> CheckIdsBrowsingView(string? type, string? categoryId)
        {


            if (!string.IsNullOrEmpty(categoryId))
            {
                var Category = await _categoryServices.GetCategoryById(categoryId);
                if (Category == null)
                {
                    return "Error: Id category not found.";

                }
            }


            if (!string.IsNullOrEmpty(type))
            {

                if (await _typeContent.GetTypeContentByCode(type) == null)
                {
                    return "Error: Code Type not found.";


                }


            }


       

            return string.Empty;


        }
    
    
    }
}
