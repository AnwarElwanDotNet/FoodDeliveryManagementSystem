using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
}
