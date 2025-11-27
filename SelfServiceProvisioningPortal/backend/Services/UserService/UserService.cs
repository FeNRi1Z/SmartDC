using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace backend.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHubContext<ChatHub> _hubContext;

        public UserService(DataContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IHubContext<ChatHub> hubContext)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _hubContext = hubContext;
        }

        public async Task<ServiceResponse<List<GetUserDto>>> GetAllUsers()
        {
            var res = new ServiceResponse<List<GetUserDto>>();
            var dbUsers = await _context.Users.ToListAsync();
            res.Data = dbUsers.Select(u => _mapper.Map<GetUserDto>(u)).ToList();
            return res;
        }
        private Guid GetUserId()
        {
            var userIdclaim = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdclaim, out Guid userId))
            {
                return userId;
            }
            return Guid.Empty;
        }
        public async Task<ServiceResponse<GetUserDto>> GetCurrentUser()
        {
            var res = new ServiceResponse<GetUserDto>();
            var userId = GetUserId();
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.id == userId);
            res.Data = _mapper.Map<GetUserDto>(dbUser);
            return res;
        }
        public async Task<ServiceResponse<UpdateUserDto>> SaveUserData([FromBody] UpdateUserDto updatedUser)
        {
            var res = new ServiceResponse<UpdateUserDto>();
            var userId = GetUserId();
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.id == userId);
            if (dbUser != null)
            {
                _mapper.Map(updatedUser, dbUser);
                await _context.SaveChangesAsync();
                res.Data = _mapper.Map<UpdateUserDto>(dbUser);
            }
            return res;
        }
        public async Task<ServiceResponse<List<GetClientEmailDto>>> GetClientEmails()
        {
            var res = new ServiceResponse<List<GetClientEmailDto>>();
            var userId = GetUserId();
            var dbClientEmails = await _context.ClientEmails.Where(ce => ce.user_.id == userId).Include(ce => ce.user_).ToListAsync();
            res.Data = dbClientEmails.Select(ce => _mapper.Map<GetClientEmailDto>(ce)).ToList();
            return res;
        }
        public async Task<ServiceResponse<List<GetClientEmailDto>>> AddClientEmail(string newClientEmail)
        {
            var res = new ServiceResponse<List<GetClientEmailDto>>();
            var userId = GetUserId();
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.id == userId);
            var dbClientEmails = await _context.ClientEmails.Where(ce => ce.user_.id == userId).Include(ce => ce.user_).ToListAsync();
            if (dbClientEmails.Any(ce => ce.email.ToLower() == newClientEmail.ToLower()))
            {
                res.Success = false;
                res.Message = "Client email already exists.";
                return res;
            }
            else
            {
                var newEmail = new ClientEmails
                {
                    user_ = dbUser,
                    email = newClientEmail,
                    is_selected = false,

                };
                _context.ClientEmails.Add(newEmail);
                await _context.SaveChangesAsync();
                await _hubContext.Clients.All.SendAsync("ReceiveEmail", newEmail.email);
                res.Data = dbClientEmails.Select(ce => _mapper.Map<GetClientEmailDto>(ce)).ToList();
                return res;
            }

        }
        public async Task<ServiceResponse<List<GetClientEmailDto>>> DeleteClientEmail(string clientEmail)
        {
            var res = new ServiceResponse<List<GetClientEmailDto>>();
            var userId = GetUserId();
            var dbClientEmails = await _context.ClientEmails.Where(ce => ce.user_.id == userId).Include(ce => ce.user_).ToListAsync();
            var emailToDelete = dbClientEmails.FirstOrDefault(ce => ce.email.ToLower() == clientEmail.ToLower());
            if (emailToDelete != null)
            {
                _context.ClientEmails.Remove(emailToDelete);
                await _context.SaveChangesAsync();
                dbClientEmails.Remove(emailToDelete);
                res.Data = dbClientEmails.Select(ce => _mapper.Map<GetClientEmailDto>(ce)).ToList();
                return res;
            }
            return res;
        }
        public async Task<ServiceResponse<List<GetClientEmailDto>>> AddSelectedClientEmail(string selectedEmail)
        {
            var res = new ServiceResponse<List<GetClientEmailDto>>();
            var userId = GetUserId();
            var dbSelectedEmail = await _context.ClientEmails.Where(ce => ce.user_.id == userId && ce.email.ToLower() == selectedEmail.ToLower()).Include(ce => ce.user_).FirstOrDefaultAsync();
            var dbOtherEmails = await _context.ClientEmails.Where(ce => ce.user_.id == userId && ce.email.ToLower() != selectedEmail.ToLower() && ce.is_selected == true).ToListAsync();
            foreach (var email in dbOtherEmails)
            {
                email.is_selected = false;
            }
            if (dbSelectedEmail != null)
            {
                dbSelectedEmail.is_selected = true;
                await _context.SaveChangesAsync();
                var dbClientEmails = await _context.ClientEmails.Where(ce => ce.user_.id == userId).Include(ce => ce.user_).ToListAsync();
                res.Data = dbClientEmails.Select(ce => _mapper.Map<GetClientEmailDto>(ce)).ToList();
                return res;
            }
            return res;
        }
    }
}