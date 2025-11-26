using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoTypeReport;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryReportType : Repository<TypeReport>, IRepositoryReportType
    {
        public RepositoryReportType(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }

        public async Task<IEnumerable<DtoGetReportType>?> GetAllDto()
        {
            var getAllDto = await _myAppDB.TypeReports.Select(t => MappingData.MapDataReportType(t)).ToListAsync();

            return getAllDto ==null ? null : getAllDto;
        }
    }
}
