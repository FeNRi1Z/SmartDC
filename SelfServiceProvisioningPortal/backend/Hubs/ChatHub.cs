using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
namespace backend.Hubs
{
    public class ChatHub : Hub
    {
        public async Task UpdatePackage(string eventdetail)
        {
            await Clients.All.SendAsync("NewEvents", eventdetail);
        }
        public async Task UpdateStatus(string eventupdate)
        {
            await Clients.All.SendAsync("StatusUpdated", eventupdate);
        }
        public async Task AddClientEmail(string email)
        {
            await Clients.All.SendAsync("ReceiveEmail", email);
        }
    }
}