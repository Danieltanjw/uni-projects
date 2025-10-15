using System.Collections.Generic;
using ICT2106Module3.DataSource;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Count
{
    public class GuestRoomStatusCount : IStatusCount{
        private int count;
        public GuestRoomStatusCount() {
           count = 0;
        }

        public int countStatus(string cleaningStatus, Dictionary<string, Dictionary<string, string>> allGuestRooms) {
            this.count = 0;
            if (cleaningStatus == "Dirty") {
                //DO For loop inside to get Dirty Guest Rooms
                foreach(var room in allGuestRooms) {
                    if (room.Value["guest_room_status"] == cleaningStatus) {
                        count++;
                    }
                }
                return count;
            } else if (cleaningStatus == "Cleaned") {
                //DO For loop inside to get Cleaned Guest Rooms
                foreach(var room in allGuestRooms) {
                    if (room.Value["guest_room_status"] == cleaningStatus) {
                        count++;
                    }
                }
                return count;
            } else if (cleaningStatus == "Cleaning") {
                //DO For loop inside to get Cleaning Guest Rooms
                foreach(var room in allGuestRooms) {
                    if (room.Value["guest_room_status"] == cleaningStatus) {
                        count++;
                    }
                }
                return count;
            } else if (cleaningStatus == "Out Of Order") {
                //DO For loop inside to get Out Of Order Guest Rooms
                foreach(var room in allGuestRooms) {
                    if (room.Value["guest_room_status"] == cleaningStatus) {
                        count++;
                    }
                }
                return count;
            }
            return 0;
        }
    }
}
