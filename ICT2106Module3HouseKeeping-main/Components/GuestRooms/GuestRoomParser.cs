using System.Collections.Generic;
using ICT2106Module3.DataSource;
using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.Models;
using ICT2106Module3.Components.Parser;
using ICT2106Module3.Components.Count;

namespace ICT2106Module3.Components.GuestRooms
{
    public class GuestRoomParser :IParser{
        private Dictionary<string, GuestRoom> GuestRoomList;
        
        private static GuestRoomParser grp = null;
        private GuestRoomParser(List<object> guestRooms) {
            this.GuestRoomList = new Dictionary<string, GuestRoom>();
            GuestRoomDTO tmp;
            foreach (var item in guestRooms)
            {
                tmp = (GuestRoomDTO)item;
                this.GuestRoomList.Add(tmp.guest_room_name.ToString(), new GuestRoom(tmp.guest_room_id, tmp.guest_room_name, tmp.guest_room_status, tmp.guest_room_floor));
            }
        }
        public static GuestRoomParser getInstance(List<object> guestRooms) {
            if (grp == null) {
                grp = new GuestRoomParser(guestRooms);
            }
            return grp;
        }

        public object search(string guest_room_name) {
            GuestRoom guestRoom;
            if (GuestRoomList.ContainsKey(guest_room_name))
            {
                guestRoom = GuestRoomList[guest_room_name];
                return guestRoom;
            }
            return null;
        }

        public bool updateCleaningStatus(string guest_room_name, string status) {
            if (GuestRoomList.ContainsKey(guest_room_name))
            {
                GuestRoomList[guest_room_name].updateRCleaningStatus(status);
                return true;
            }
            return false;
        }
        public Dictionary<string, Dictionary<string, string>> getAllDetails() {
            Dictionary<string, Dictionary<string, string>> tmpDic = new Dictionary<string, Dictionary<string, string>>();
            foreach (var item in GuestRoomList)
            { 
                tmpDic.Add(item.Key, item.Value.getGuestRoomDetail());
            }
            return tmpDic;
        }

        public int countStatus(string cleaningStatus) {
            IStatusCount _statusCount = StatusCountFactory.StatusCreator("Guest Room");
            return _statusCount.countStatus(cleaningStatus, this.getAllDetails());
        }

    }
}
