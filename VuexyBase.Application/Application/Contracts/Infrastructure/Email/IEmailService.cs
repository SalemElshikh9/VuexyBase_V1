using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.DTOs.Email;

namespace VuexyBase.Application.Application.Contracts.Infrastructure.Email
{
    public interface IEmailService
    {

        public void SendEmail(EmailDto email);
        
    }
}
