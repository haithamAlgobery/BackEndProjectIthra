using Infrastructure.DtoModels.DtoEmail;
using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IEmailIntegrationService
    {
        Task<IResultProcessing<GetEmailDto>> ProcessingSendEmail(EmailIntegrationDto model);
    }
}
