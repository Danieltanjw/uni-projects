using ICT2106Module3.Models;
using System;
using System.Linq;
using System.Collections.Generic;
using ICT2106Module3.DataSource.RequestGateWay;

namespace ICT2106Module3.DataSource.RequestMapper
{
    public class RoomServiceMapper:IRoomServiceMapper
    {

        private readonly IHouseKeepingDB _context;
        private const string TAG = "RoomService";

        List<RoomService> roomServiceList = new List<RoomService>();
        private List<RoomServiceDTO> roomServiceDTO;
        private List<ItemsForRequest> itemRequestDTO;
        
        public RoomServiceMapper(IHouseKeepingDB context)
        {
            _context = context;
            roomServiceDTO = _context.RoomServiceDB().ToList();
            Console.WriteLine("DTO COUNT: {0}", roomServiceDTO.Count());
        }


        public void create(RoomService roomService)
        {
            throw new NotImplementedException();
        }

        public RoomService find(int roomId)
        {
            RoomService roomService = new RoomService();
            var requestDetail = _context.RequestDB().Find(roomId);
            var itemDetail = _context.ItemsForRequestDB().Find(roomId);

            /*foreach(LaundryService item in laundryList) // Need later?
            {
                if(item.requestId == roomId)
                {
                    laundryItem = item;
                    break;
                }
            }
            if(laundryItem.requestId != roomId)
            {
                laundryItem.editLaundryService(defau)
            }*/
            return roomService;
        }

        public List<RoomService> readAll()
        {
            if (roomServiceDTO != null)
            {
                foreach (RoomServiceDTO roomService in roomServiceDTO)
                {
                    var item = new RoomService();
                    roomServiceList.Add(item.editRoomService(roomService.requestId, roomService.roomNo, roomService.guestNo, new List<string>(), 5.5,
                        roomService.requestState, roomService.requestDate, roomService.requestResolvedDate));
                }
                Console.WriteLine("GOT DATABASE ENTRY");
            }
            else
            {
                Console.WriteLine("NO DATABASE ENTRY AT ALL");
            }
            return roomServiceList;
        }

        public void update(RoomService roomService)
        {
            throw new NotImplementedException();
        }
    }
}