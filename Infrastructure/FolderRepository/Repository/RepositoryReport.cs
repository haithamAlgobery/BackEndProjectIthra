using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoReport;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryReport : Repository<Report>, IRepositoryReport
    {
        public RepositoryReport(MyAppDBContext myAppDB) : base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }

        public async Task<IEnumerable<DtoGetReport>> GetAllReportsDto()
        {
            return await _myAppDB.Reports.Include(r=>r.TypeReport).Select(r=> MappingData.MapDataReportIncludeType(r)).ToListAsync();
        }

        public async Task<DtoGetReport> GetReportIncludeType(Guid id)
        {
            return await _myAppDB.Reports.Where(r => r.Id == id).Include(r => r.TypeReport).Select(r=> r.MapDataReportIncludeType()).FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<DtoGetReport>> GetDataBrowsingAsync(DtoModelBrowsingReport model)
        {
            var query = _myAppDB.Reports.AsQueryable();

            if (model.IsActive.HasValue)
            {
                query = query.Where(u => u.IsActive == model.IsActive.Value);

            }

            if (!string.IsNullOrEmpty(model.TypeReportId))
            {
                query=query.Where(r=>r.TypeReportId== Guid.Parse(model.TypeReportId));
            }
            if (!string.IsNullOrEmpty(model.ContentId))
            {
                query = query.Where(r => r.ContentId == Guid.Parse(model.ContentId));

            }
            if (!string.IsNullOrEmpty(model.UserId))
            {
                query = query.Where(r => r.UserId == model.UserId);

            }

            if (!string.IsNullOrEmpty(model.SearchKey))
            {
                query = query.Where(r => r.Title.ToLower().Contains(model.SearchKey) || r.Details.ToLower().Contains(model.SearchKey));

            }

            query = query.OrderByDescending(r => r.DateCreate).Skip(model.Spik * model.Take).Take(model.Take);

            return await query.Include(r=>r.TypeReport).Select(r => r.MapDataReportIncludeType()).ToListAsync();
        }
    }
}
