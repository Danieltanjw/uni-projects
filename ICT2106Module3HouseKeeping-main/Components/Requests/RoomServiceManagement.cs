using System;
using System.Collections.Generic;
using ICT2106Module3.DataSource.RequestMapper;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Requests
{
    public class RoomServiceManagement:IRoomService
    {
        private readonly IRoomServiceMapper _roomServiceMapper;

        public RoomServiceManagement(IRoomServiceMapper roomServiceMapper)
        {
            _roomServiceMapper = roomServiceMapper;
        }
        public List<RoomService> getAllRoomServiceRequest()
        {
            return _roomServiceMapper.readAll();
        }

        public RoomService getRoomServiceRequest(int roomId)
        {
            return _roomServiceMapper.find(roomId);
        }

        public void createRoomServiceRequest(int roomId, List<string> roomServiceItems, double roomServicePrice)
        {
            throw new NotImplementedException();

        }

        public void updateRoomServiceRequest(int roomServiceId, List<string> roomServiceItems, string roomServiceState, double roomServicePrice)
        {
            throw new NotImplementedException();

        }
    }
}