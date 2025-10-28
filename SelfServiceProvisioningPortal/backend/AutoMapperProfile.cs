using System;
using System.Collections.Generic;

using System.Linq;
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
        }
    }
}