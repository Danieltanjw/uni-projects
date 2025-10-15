using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    public class GuestRoom
    {
        private int guest_room_id { get; }
        private int guest_room_name { get; }
        private string guest_room_status { get; set; }
        private int guest_room_floor { get; }

        public GuestRoom(int guest_room_id, int guest_room_name, string guest_room_status, int guest_room_floor)
        {
            this.guest_room_id = guest_room_id;
            this.guest_room_name = guest_room_name;
            this.guest_room_status = guest_room_status;
            this.guest_room_floor = guest_room_floor;
        }

        public Dictionary<string, string> getGuestRoomDetail()
        {
            Dictionary<string, string> tmpDic = new Dictionary<string, string> {
                { "guest_room_id", guest_room_id.ToString() },
                { "guest_room_name", guest_room_name.ToString() },
                { "guest_room_status", guest_room_status.ToString() },
                { "guest_room_floor", guest_room_floor.ToString() }
            };
            return tmpDic;

        }
        public bool updateRCleaningStatus(string guest_room_status)
        {
            // need to add check before updating status
            this.guest_room_status = guest_room_status;
            return true;
        }
    }
}
