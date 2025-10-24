using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.DTOs.Email
{
    public class EmailDto
    {
        public string To { get; set; }
        public string Subject { get; set; }

        public string username;
        public string? Link { get; set; }
        public int Otp { get; set; }
        public MailTemplates Template { get; set; }

    }
    public enum MailTemplates
    {
        ForgetPassword = 1,
        Welcome = 2,
        General = 3
    }
}

