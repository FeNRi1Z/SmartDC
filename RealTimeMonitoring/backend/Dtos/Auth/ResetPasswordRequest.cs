using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Auth
{
    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; } = null!;
    }
}