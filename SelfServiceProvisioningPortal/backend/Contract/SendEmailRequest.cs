using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Contract
{
    public record SendEmailRequest(string Recipient, string Subject, string Body);

}