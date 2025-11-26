using Domain.Models;
using Infrastructure.DtoModels.DtoReaction;
using Infrastructure.DtoModels.DtoReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryReport :IRepository<Report>
    {
        Task<IEnumerable<DtoGetReport>> GetAllReportsDto();
        Task<IEnumerable<DtoGetReport>> GetDataBrowsingAsync(DtoModelBrowsingReport model);
        Task<DtoGetReport> GetReportIncludeType(Guid id);


    }
}
