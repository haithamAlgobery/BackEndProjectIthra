using Domain.Models;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoTypeReport;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Services.IManagerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class ReportTypeServices :IReportTypeServices
    {

        public ReportTypeServices(IUnitOfWork unitOf)
        {
            _unitOf = unitOf;

        }

        private IUnitOfWork _unitOf { get; }

        public async Task<DtoGetReportType> CreateNewReportType(DtoCreateAndUpdateTypeReport model)
        {
            var newReportType = new TypeReport { Title = model.Title };
            await _unitOf.ReportType.AddAsync(newReportType);
            _unitOf.Save();
            return newReportType.MapDataReportType();

        }

        public async Task<string?> DeletedReportType(string id)
        {
            var getReportType = await GetReportTypeByIdNotDto(id);

            if (getReportType == null)
                return "Id Report Type not found.";

          await  _unitOf.ReportType.DeleteAsync(getReportType.Id);
            _unitOf.Save();


            return string.Empty;
        }



        public async Task<IEnumerable<DtoGetReportType>?> GetAllReportTypes()
        {
            return await _unitOf.ReportType.GetAllDto();            
            
        }

        public async Task<DtoGetReportType?> GetReportTypeById(string id)
        {
           var getReportType=await GetReportTypeByIdNotDto(id);

            if (getReportType == null)
                return null;
            else
               return getReportType.MapDataReportType();
        }


        public async Task<IResultProcessing<DtoGetReportType>> UpdateReportType(DtoCreateAndUpdateTypeReport model)
        {
            var result=new ResultProcessing<DtoGetReportType>();
            var getReportType = await GetReportTypeByIdNotDto(model.Id!);
            if(getReportType==null)
            {
                result.Message = "Id Report Type not found.";
                return result;
            }

            getReportType.Title = model.Title;
           await _unitOf.ReportType.UpdateAsync(getReportType);
            _unitOf.Save();

            result.IsSccess=true;
            result.Data = getReportType.MapDataReportType();

            return result;
        }


        private async Task<TypeReport> GetReportTypeByIdNotDto(string id)
        {
            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {
                var result = await _unitOf.ReportType.GetByIdAsync(Id);


                if (result == null)
                    return null;

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
