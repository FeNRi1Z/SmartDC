using System;
using System.Collections.Generic;

using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;


namespace backend
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Users, GetUserDto>();
            CreateMap<GetUserDto, Users>();
            CreateMap<Racks, GetRackDto>();
            CreateMap<GetRackDto, Racks>();
            CreateMap<Rooms, GetRoomDto>();
            CreateMap<GetRackPackageDto, RackPackages>();
            CreateMap<RackPackages, GetRackPackageDto>();
            CreateMap<RackPackages, GetRackPackageDto>();
            CreateMap<ServiceTypes, GetServiceTypeDto>();
            CreateMap<GetServiceTypeDto, ServiceTypes>();
            CreateMap<ServicePackages, GetServicePackageDto>();
            CreateMap<GetServicePackageDto, ServicePackages>();
            CreateMap<SelfServiceEvents, GetSelfServiceEventDto>();
            CreateMap<GetSelfServiceEventDto, SelfServiceEvents>();
            CreateMap<UpdateUserDto, Users>();
            CreateMap<Users, UpdateUserDto>();
            CreateMap<ClientEmails, GetClientEmailDto>();
            CreateMap<GetClientEmailDto, ClientEmails>();
            CreateMap<ResourceUsage, GetResourceUsageDto>();
            CreateMap<GetResourceUsageDto, ResourceUsage>();
            CreateMap<AddServicePackageDto, ServicePackages>();
            CreateMap<ServicePackages, AddServicePackageDto>();
            CreateMap<AddRackDto, Racks>();
            CreateMap<Racks, AddRackDto>();
            CreateMap<EditRackDto, Racks>();
            CreateMap<Racks, EditRackDto>();
        }
    }
}