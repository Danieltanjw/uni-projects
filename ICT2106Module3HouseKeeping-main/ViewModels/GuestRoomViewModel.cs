using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.ViewModels
{
    public class GuestRoomViewModel
    {
        public int guest_room_id;
        
        public int guest_room_name;

        public String guest_room_status;

        public int guest_room_floor;

        public GuestRoomViewModel(int guest_room_id, int guest_room_name, string guest_room_status, int guest_room_floor){
            this.guest_room_id = guest_room_id;
            this.guest_room_name = guest_room_name;
            this.guest_room_status = guest_room_status;
            this.guest_room_floor = guest_room_floor;
        }

    }
}
