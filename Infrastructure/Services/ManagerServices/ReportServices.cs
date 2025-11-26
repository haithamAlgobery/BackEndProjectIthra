using Domain.Models;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoReport;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Helpers;
using Infrastructure.Services.IManagerServices;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class  ReportServices : IReportServices
    {
        private readonly IContentServices _contentServices;
        private readonly IReportTypeServices _reportTypeServices;
        private readonly UserManager<ModelUser> _userManager;

        public ReportServices(IUnitOfWork unitOf,IContentServices contentServices,IReportTypeServices reportTypeServices, UserManager<ModelUser> userManager)
        {
            _unitOf = unitOf;
           _contentServices = contentServices;
           _reportTypeServices = reportTypeServices;
            _userManager = userManager;
        }

        private IUnitOfWork _unitOf { get; }


        public async Task<IResultProcessing<DtoGetReport>> ProcessingCreateNewReport(DtoCreateNewReport model)
        {
           var result=new ResultProcessing<DtoGetReport>();


            var typeReport=await _reportTypeServices.GetReportTypeById(model.TypeReportId);

            if(typeReport==null)
            {
                result.Message = "The Id Report Type Is Not Found";
                return result;
            }

            var content = await _contentServices.GetContentNotDto(model.ContentId);

            if (content == null)
            {
                result.Message = "The Content Id Is Not Found";
                return result;
            }

            var newReport = new Report
            {
                Title= model.Title,
                DateCreate= DateTime.Now,
                Details=model.Detail,
                ContentId=content.Id,
                TypeReportId=Guid.Parse(model.TypeReportId),
                UserId=model.UserId!,
                
            };


            await _unitOf.Report.AddAsync(newReport);
            _unitOf.Save();

            result.Data=newReport.MapDataReport();
            result.IsSccess=true;

            return result;
        }


       
         
        public async Task<DtoGetReport> ProcessingGetReportById(string id)
        {
            var report = await GetReportByIdIncludeType(id);
                if (report == null)
                return null;

            return report;
        }

        public async Task<IResultProcessing<IEnumerable<DtoGetReport>>> ProcessingGetBrowsingReport(DtoModelBrowsingReport model)
        {
            var result= new ResultProcessing<IEnumerable<DtoGetReport>>();


         
            if (!string.IsNullOrEmpty(model.TypeReportId))
            {
            var typeReport = await _reportTypeServices.GetReportTypeById(model.TypeReportId);
                if (typeReport == null)
                {
                    result.Message = "The Id Report Type Is Not Found";
                    return result;
                }
            }

            if (!string.IsNullOrEmpty(model.ContentId))
            {

                var content = await _contentServices.GetContentNotDto(model.ContentId);

                if (content == null)
                {
                    result.Message = "The Content Id Is Not Found";
                    return result;
                }
            }
            if (!string.IsNullOrEmpty(model.UserId))
            {

                var user=await _userManager.FindByIdAsync(model.UserId);
                if(user == null)
                {
                    result.Message = "The User Id Is Not Found";
                    return result;
                }

            }

         


            result.Data=await _unitOf.Report.GetDataBrowsingAsync(model);
            result.IsSccess = true;
            return result;


        }

        public async Task<IResultProcessing<DtoGetReport>> ProcessingSwitchActive(DtoModelSwitchActive model)
        {
          var result= new ResultProcessing<DtoGetReport>();

            var report= await GetReportByIdNotDto(model.ReportId);

            if (report == null)
            {
                result.Message = "Report Id Not Found";
                return result;
            }

            if(report.IsActive== model.IsActive)
            {
                result.Message = "Report Already Assigned To This Input Switch";
                return result;
            }

            report.IsActive = model.IsActive;
            await _unitOf.Report.UpdateAsync(report);
             _unitOf.Save();


            result.IsSccess = true;
            result.Data = report.MapDataReport();


            return result;
        }

        public async Task<string> ProcessingDeleteReport(string id)
        {
            var report = await GetReportByIdNotDto(id);

            if (report == null)
            {
                return  "Report Id Not Found";
              
            }

            await _unitOf.Report.DeleteAsync(report.Id);
            _unitOf.Save();

            return string.Empty;

        }


        private async Task<Report> GetReportByIdNotDto(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {

                return await _unitOf.Report.GetByIdAsync(Id);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        private async Task<DtoGetReport> GetReportByIdIncludeType(string id)
        {

            if (!Guid.TryParse(id, out var Id))
            {

                return null;
            }

            try
            {

                return await _unitOf.Report.GetReportIncludeType(Id);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
