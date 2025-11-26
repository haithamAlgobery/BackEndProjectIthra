using Infrastructure.DtoModels.DtoAnalytics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IAnalyticsRepository
    {
        Task<GeneralStatsDto> GetGeneralStatsAsync(DateTime? from, DateTime? to, CancellationToken ct);
        Task<IList<ContentTopDto>> GetTopContentsAsync(DateTime? from, DateTime? to, int topN, CancellationToken ct);
        Task<IList<UserTopDto>> GetTopUsersAsync(DateTime? from, DateTime? to, int topN, CancellationToken ct);
        Task<IList<DailyUsageDto>> GetDailyUsageAsync(DateTime? from, DateTime? to, CancellationToken ct);
        Task<UserActivityDto> GetUserActivityAsync(string userId, DateTime? from, DateTime? to, CancellationToken ct);
    }
}
