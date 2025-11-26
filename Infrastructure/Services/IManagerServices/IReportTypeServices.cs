using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoTypeReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IReportTypeServices
    {
        Task<DtoGetReportType> CreateNewReportType(DtoCreateAndUpdateTypeReport model);
        Task<IResultProcessing<DtoGetReportType>> UpdateReportType(DtoCreateAndUpdateTypeReport model);
        Task<string?> DeletedReportType(string id);
        Task<IEnumerable<DtoGetReportType>?> GetAllReportTypes();
        Task<DtoGetReportType?> GetReportTypeById(string id);


    }
}
