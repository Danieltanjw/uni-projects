using System;
using System.Collections.Generic;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Requests
{
    public interface IRoomService
    {
        public List<RoomService> getAllRoomServiceRequest();

        public RoomService getRoomServiceRequest(int roomId);

        public void createRoomServiceRequest(int roomId, List<string> roomServiceItems, double roomServicePrice);

        public void updateRoomServiceRequest(int roomServiceId, List<string> roomServiceItems, string roomServiceState, double roomServicePrice);
    }
}