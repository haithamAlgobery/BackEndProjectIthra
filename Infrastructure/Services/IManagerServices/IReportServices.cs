using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IReportServices
    {
        Task<IResultProcessing<DtoGetReport>> ProcessingCreateNewReport(DtoCreateNewReport model);
        Task<IResultProcessing<IEnumerable<DtoGetReport>>> ProcessingGetBrowsingReport(DtoModelBrowsingReport model);
        Task<IResultProcessing<DtoGetReport>> ProcessingSwitchActive(DtoModelSwitchActive model);
        Task<string> ProcessingDeleteReport(string id);
        Task<DtoGetReport> ProcessingGetReportById(string id);
    }
}
