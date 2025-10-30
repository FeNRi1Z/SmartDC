using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Auth
{
   public class UserRegisterDto
   {
      public string email { get; set; } = string.Empty;
      public string username { get; set; } = string.Empty;
      public string password { get; set; } = string.Empty;
   }
}