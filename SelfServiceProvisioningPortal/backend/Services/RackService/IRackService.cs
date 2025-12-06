using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.RackService
{
    public interface IRackService
    {
        Task<ServiceResponse<List<RackAllServiceDto>>> GetAllRacksForUser();
        Task<ServiceResponse<List<RackEventStatusDto>>> GetRacksByType(string type);

        Task<ServiceResponse<GetRackPackageDto>> GetPackageByRackName(string rackName, string serviceType);
        Task<ServiceResponse<GetSelfServiceEventDto>> ChangePackage(string rackName, string newPackageName, string serviceType);
        Task<ServiceResponse<GetSelfServiceEventDto>> CancelChangePackage(string rackName, string serviceType);
        Task<ServiceResponse<float>> GetCurrentBill();
        Task<ServiceResponse<List<RackAllServiceDto>>> GetAllRacks();
        Task<ServiceResponse<List<GetRoomDto>>> GetAllRooms();
        Task<ServiceResponse<List<GetRackPackageDto>>> AddRack(AddRackDto newRack);
        Task<ServiceResponse<GetRackDto>> EditRack(EditRackDto updateRack);
        Task<ServiceResponse<bool>> DeleteRack(Guid rackId);
        
    }
}