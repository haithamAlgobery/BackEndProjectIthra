using Domain.Models;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.SettingsClass;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Limitations
{
    public class ServiceLimitation : IServiceLimitation
    {
        private readonly AppSettings _settings;
        private readonly ILimitationRepository _limitationRepository;

        public ServiceLimitation(ILimitationRepository limitationRepository, IOptions<AppSettings> options)
        {
            _settings = options.Value;
            _limitationRepository = limitationRepository;
        }

        public async Task<string?> ContentLimitation(string userId, Types typeContent)
        {

           int getCountlimitas=await _limitationRepository.GetContentCountByUserIdAndTypeIdBetweenDateTime(userId, typeContent.Id,_settings.Limits.ContentCreateionHours);

            if (getCountlimitas == 0)
                return string.Empty;

            if (_settings.Research == typeContent.Code) 
                return getCountlimitas >= _settings.Limits.ResearchContentCount ? $"Error Create Max Limitation By {typeContent.Code}" : string.Empty;

            return getCountlimitas >= _settings.Limits.NormailContentCount ? $"Error Create Max Limitation By {typeContent.Code}" : string.Empty;

        }


        public async Task<string?> CommentByUserLimitation(string userId, string contentId)
        {
            int getCountlimitas = await _limitationRepository.GetCommentCountByContentIdAndUserIdBetweenDateTime( Guid.Parse(contentId),userId, _settings.Limits.CommentCreateionUserHours);

            if (getCountlimitas == 0)
                return string.Empty;

                return getCountlimitas >= _settings.Limits.CommentByUserCount ? $"Error Create Max Limitation Comment To User" : string.Empty;

        }

        public async Task<string?> CommentLimitation(string contentId)
        {
            int getCountlimitas = await _limitationRepository.GetCommentCountByContentId(Guid.Parse(contentId));

            if (getCountlimitas == 0)
                return string.Empty;

            return getCountlimitas >= _settings.Limits.CommentCount ? $"Error Create Max Limitation Comment >${_settings.Limits.CommentCount}" : string.Empty;

        }


        public  string? TagsLimitation(List<string> tags)
        {
         
                return  tags.Count() < _settings.Limits.TagsCount ? string.Empty :
            $"The Count Tags > {_settings.Limits.TagsCount}";

        }


        public async Task<string?> FileLimitationByContentiId(string contentId)
        {

            int getCountlimitas = await _limitationRepository.GetFileCountByContentId(Guid.Parse(contentId));

            if (getCountlimitas == 0)
                return string.Empty;

            return getCountlimitas >= _settings.Limits.FileCount ? $"Error Create Max Limitation File > {_settings.Limits.FileCount}" : string.Empty;
        }

        public async Task<string?> ResuorceLimitationByContentiId(string contentId)
        {
            int getCountlimitas = await _limitationRepository.GetResuorceCountByContentId(Guid.Parse(contentId));

            if (getCountlimitas == 0)
                return string.Empty;

            return getCountlimitas >= _settings.Limits.ResuorceCount ? $"Error Create Max Limitation Resuorce > {_settings.Limits.ResuorceCount}" : string.Empty;
        }
    }
}
