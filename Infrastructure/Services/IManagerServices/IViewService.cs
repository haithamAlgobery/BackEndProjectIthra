using Infrastructure.DtoModels.DtoView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IViewService
    {
        Task<RegisterViewsResult> RegisterViewsAsync(List<string> contentIdStrings, string? userId, string? ip);
        Task<bool> RegisterSingleViewAsync(string contentIdString, string? userId, string? ip);
    }
}
