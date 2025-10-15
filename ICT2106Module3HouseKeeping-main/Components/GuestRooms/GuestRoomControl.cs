using ICT2106Module3.Components.CleaningStatus;
using ICT2106Module3.Components.Parser;
using ICT2106Module3.DataSource;
using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using ICT2106Module3.Components.Count;
using ICT2106Module3.Components.Scheduler;

namespace ICT2106Module3.Components.GuestRooms
{
    public class GuestRoomControl: IGuestRoom, ICount
    {
        private readonly IHouseKeepingDB _context;
        private readonly IGateway _gateway;
        private readonly IParser _parser;
        private readonly IScheduler _scheduler;

        public GuestRoomControl(IHouseKeepingDB context, IScheduler scheduler) {
            _context = context;
            _scheduler = scheduler;
            _gateway = GatewayFactory.GatewayCreator("Guest Room", context);
            _parser = ParserFactory.ParserCreator("Guest Room", _gateway.getAllResults());
        }
        public Dictionary<string, string> searchGuestRoom(int guest_room_name) {
            GuestRoom guestRoom = (GuestRoom)_parser.search(guest_room_name.ToString());
            return guestRoom.getGuestRoomDetail();
        }
        public Dictionary<int, Dictionary<string, string>> getAllGuestRoomDetail() {
            Dictionary<string, Dictionary<string, string>> dictionary = _parser.getAllDetails();
            Dictionary<int, Dictionary<string, string>> tmpDic = new Dictionary<int, Dictionary<string, string>>();
            foreach (var item in dictionary)
            {
                tmpDic.Add(int.Parse(item.Key), item.Value);
            }
            return tmpDic;
        }
        public bool doAction(int guest_room_name, string projected_status) {
            GuestRoom guestRoom = (GuestRoom)_parser.search(guest_room_name.ToString());
            //Console.WriteLine("Control do action");

            if (guestRoom != null){
                Console.WriteLine("guest room found");
                /*update status in guest rooms and run doAction*/
                Dictionary<string, string> guestRoomDetail = guestRoom.getGuestRoomDetail();
                ICleaningStatus cleaningStatus = CleaningStatusFactory.CleaningStateCreator(projected_status, _scheduler);
                bool stateAcceptable = cleaningStatus.doAction(guest_room_name, guestRoomDetail["guest_room_status"]);
                if (stateAcceptable) {
                    _parser.updateCleaningStatus(guest_room_name.ToString(), projected_status);
                    _gateway.updateCleaningStatus(guest_room_name.ToString(), projected_status);
                    return true;
                } else {
                    Console.WriteLine("Transition failed.");
                    return false;
                }
            }
            return false;
        }

        public int retrieveTotalRoomCount() {
            return _parser.getAllDetails().Values.Count;
        }

        public int countCleaningStatus(string cleaningStatus) {
            return _parser.countStatus(cleaningStatus);
        }
    }
}
