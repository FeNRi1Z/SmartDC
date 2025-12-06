using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.EventService
{
    public interface IEventService
    {
        Task<ServiceResponse<List<GetSelfServiceEventDto>>> GetAllEventsOfUser(string sortBy, string sortOrder);
        Task MarkEventAsRead(Guid eventId);
        Task<ServiceResponse<List<GetSelfServiceEventDto>>> GetAllEvents();
        Task<ServiceResponse<List<GetSelfServiceEventDto>>> ApproveEvent(Guid eventId,bool isApproved);
    }
}