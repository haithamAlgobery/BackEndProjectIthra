using Domain.Models;
using Infrastructure.DtoModels.DtoTypeReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryReportType : IRepository<TypeReport>
    {
        Task<IEnumerable<DtoGetReportType>> GetAllDto();
    }
}
