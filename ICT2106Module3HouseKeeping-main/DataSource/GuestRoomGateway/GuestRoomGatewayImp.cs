using ICT2106Module3.DataSource;
using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.GuestRoomGateway
{
    public class GuestRoomGatewayImp: IGateway
    {
        private readonly IHouseKeepingDB _context;
        List<GuestRoomDTO> guestRoomDTOs;

        public GuestRoomGatewayImp(IHouseKeepingDB context) {
            _context = context;
            guestRoomDTOs = _context.GuestRooms().ToList<GuestRoomDTO>();
        }
        public List<object> search(string guest_room_name) {
            List<GuestRoomDTO> guestRoomDTOList = _context.GuestRooms().Where(s => s.guest_room_name.ToString().Contains(guest_room_name)).ToList<GuestRoomDTO>();
            List<object> list = new List<object>();
            foreach (var item in guestRoomDTOList)
            {
                list.Add((object)item);
            }
            return list;
        }
        public List<object> getAllResults()
        {
            List<object> list = new List<object>();
            foreach (var item in guestRoomDTOs)
            {
                list.Add((object)item);
            }
            return list;
        }
        public bool updateCleaningStatus(string guest_room_name, string status)
        {
            try
            {
                foreach (var item in guestRoomDTOs)
                {
                    if (item.guest_room_name == int.Parse(guest_room_name))
                    {
                        item.guest_room_status = status;
                        Console.WriteLine("updated");
                        _context.GuestRooms().Update(item);
                    }

                }
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }
    }
}
