using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Components.GuestRooms
{
    public interface IGuestRoom
    {
        public Dictionary<string, string> searchGuestRoom(int guest_room_id);
        public bool doAction(int guest_room_name, string status);
        public Dictionary<int, Dictionary<string, string>> getAllGuestRoomDetail();
    }
}
