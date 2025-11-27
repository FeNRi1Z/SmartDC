using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.UserService
{
    public interface IUserService
    {
        Task<ServiceResponse<List<GetUserDto>>> GetAllUsers();
        Task<ServiceResponse<GetUserDto>> GetCurrentUser();
        Task<ServiceResponse<UpdateUserDto>> SaveUserData(UpdateUserDto updatedUser);
        Task<ServiceResponse<List<GetClientEmailDto>>> GetClientEmails();
        Task<ServiceResponse<List<GetClientEmailDto>>> AddClientEmail(string newClientEmail);
        Task<ServiceResponse<List<GetClientEmailDto>>> DeleteClientEmail(string clientEmail);
        Task<ServiceResponse<List<GetClientEmailDto>>> AddSelectedClientEmail(string selectedEmail);
    }
}