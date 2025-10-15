
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.GuestRoomGateway
{
    public class GuestRoomDTO
    {
        [Key]
        public int guest_room_id { get; set; }
        public int guest_room_name { get; set; }
        public string guest_room_status { get; set; }
        public int guest_room_floor { get; set; }
        public GuestRoomDTO(int guest_room_id, int guest_room_name, string guest_room_status, int guest_room_floor) {
            this.guest_room_id = guest_room_id;
            this.guest_room_name = guest_room_name;
            this.guest_room_status = guest_room_status;
            this.guest_room_floor = guest_room_floor;
        }
    }
}