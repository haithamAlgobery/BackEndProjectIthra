using Infrastructure.DtoModels.DtoEmail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.EmailService
{
    public interface IEmailService
    {
        Task SendEmailAsync(CustomEmailRequestDto model);
    }
}
