using System;
using System.Collections.Generic;

namespace ICT2106Module3.Models
{
    public class RoomService : Request
    {
        private List<string> roomServiceItems;
        private double roomServicePrice;

        /// <summary>
        /// to allow instantiation of RoomService object
        /// </summary>
        public RoomService()
        {
            // empty
        }
        /// <summary>
        /// creates a new RoomService object
        /// </summary>
        private RoomService(int roomId, int guestId, List<string> roomServiceItems, 
            double roomServicePrice) : base(roomId, guestId)
            {
                this.roomServiceItems = roomServiceItems;
                this.roomServicePrice = roomServicePrice;
            }
        
        /// <summary>
        /// updates RoomService object
        /// </summary>
        private RoomService(int requestId, int roomId, int guestId, DateTime requestDate, 
            string requestState, List<string> roomServiceItems, double roomServicePrice, 
            DateTime requestResolvedDate) : base(roomId, requestId, guestId, requestDate, 
            requestState, requestResolvedDate)
            {
                this.roomServiceItems = roomServiceItems;
                this.roomServicePrice = roomServicePrice;
            }

        private List<string> getRoomServiceItems()
        {
            return roomServiceItems;
        }

        private double getRoomServicePrice()
        {
            return roomServicePrice;
        }

        private void setRoomServiceItems(List<string> roomServiceItems)
        {
            this.roomServiceItems = roomServiceItems;
        }

        private void setRoomServicePrice(double roomServicePrice)
        {
            this.roomServicePrice = roomServicePrice;
        }

        /// <summary>
        /// <para>creates new RoomService if roomId is provided</para>
        /// <para>updates RoomService if requestId is provided and 
        /// requestState is not "closed"</para>
        /// <para>updates and closed RoomService requestId is provided 
        /// and requestState is "closed"</para>
        /// </summary>
        /// <returns>list of RoomService</returns>
        /// 
        public RoomService editRoomService(int requestId, int roomId, int guestId, 
            List<string> roomServiceItems, double roomServicePrice, string requestState, DateTime requestDate, DateTime requestResolvedDate)
            {
                if(requestId == default && roomId != default)
                {
                    //createRoomServiceRequest(int roomId, List<string> roomServiceItems, double roomServicePrice)
                    RoomService newRoomService = new RoomService(roomId, guestId, 
                        roomServiceItems, roomServicePrice);
                    return newRoomService;
                }
                else if(requestId != default && roomId == default && requestState !="closed")
                {
                    //updateRoomServiceRequest(int roomServiceId, List<string> roomServiceItems,
                    //string roomServiceState, double roomServicePrice)
                    RoomService editRoomService = new RoomService(requestId, getRoomId(), 
                        getGuestId(), getRequestDate(), requestState, roomServiceItems, 
                        roomServicePrice, getRequestResolvedDate());

                    return editRoomService;
                }
                else if(requestId != default && roomId == default && requestState =="closed")
                {
                    //update plus closed case
                    RoomService closedRoomService = new RoomService(requestId, getRoomId(), 
                        getGuestId(), getRequestDate(), requestState, roomServiceItems, 
                        roomServicePrice, DateTime.Now);

                    return closedRoomService;
                }
                else
                {
                    return default;
                }
            }

        /// <summary>
        /// <para>get a list of RoomService that is not closed for a particular room If 
        /// roomId is provided</para>
        /// <para>else, get all RoomService</para>
        /// </summary>
        /// <returns>list of getRoomService</returns>
        /// 
        /*
        public List<RoomService> getRoomService(int roomId = default)
        {
            if(roomId == default)
            {
                //getAllRoomServiceRequest()
                List<RoomService> allRoomService = new List<RoomService>();
                // where to loop through all roomId?
                allRoomService.Add(new RoomService(getRequestId(),getRoomId(),getGuestId(),
                    getRequestDate(), getRequestState(), getRoomServiceItems(), getRoomServicePrice(),
                    getRequestResolvedDate()));

                return allRoomService;
            }
            else
            {
                //getRoomServiceRequest(int roomId)
                //TODO: how to handle same roomId but are for previous guest?
                List<RoomService> existingRoomService = new List<RoomService>();
                existingRoomService.Add(new RoomService(getRequestId(), roomId, getGuestId(),
                    getRequestDate(), getRequestState(), getRoomServiceItems(), getRoomServicePrice(),
                    getRequestResolvedDate()));

                return existingRoomService;
            }
        }
        -------------------------------------------------------------------------------------- */
    }
}