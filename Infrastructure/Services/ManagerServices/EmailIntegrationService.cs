using Infrastructure.DtoModels.DtoEmail;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.EmailService;
using Infrastructure.Services.IManagerServices;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class EmailIntegrationService : IEmailIntegrationService
    {
        private readonly IEmailService _emailService;
        private readonly UserManager<ModelUser> _userManager;

        public EmailIntegrationService(IEmailService emailService, UserManager<ModelUser> userManager)
        {
            _emailService = emailService;
            _userManager = userManager;
        }
        public async Task<IResultProcessing<GetEmailDto>> ProcessingSendEmail(EmailIntegrationDto model)
        {
            var result=new ResultProcessing<GetEmailDto>();
        
           var user=await _userManager.FindByIdAsync(model.UserId);

            if (user == null) 
            {
                result.Message = "User Id Is Not Found";
                return result;
            }

            try
            {
                CustomEmailRequestDto sendData = new CustomEmailRequestDto
                {
                    ToEmail=user.Email!,
                    Attachments=model.Attachments,
                    Body=model.Body,
                    Subject=model.Subject,
                };
                await _emailService.SendEmailAsync(sendData);

            }
            catch (Exception ex) { 
            result.Message = ex.Message;
                return result;
            
            }

            result.Data = new GetEmailDto
            {
                Subject = model.Subject,
                Body = model.Body,
                UserId = model.UserId,
            };

            result.IsSccess = true;
            return result;
        }
    }
}
