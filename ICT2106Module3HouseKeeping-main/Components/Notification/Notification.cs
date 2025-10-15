using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Components.CleaningStatus;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.Components.PublicAreas;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Notification
{
    /* 
    * Notification control class to update the status of Room and Common area
    * after the Assignment has been completed
    * Done by Yue Heng
    */
    public class Notification : INotification
    {
        //This dependency injection is dependent on Module 3 Team 5
        private readonly IGuestRoom _guestRoom;
        private readonly IPublicArea _publicArea;

        public Notification(IGuestRoom guestRoom, IPublicArea publicArea)
        {
            _guestRoom = guestRoom;
            _publicArea = publicArea;
        }
        public bool roomUpdateStatus(int roomno, string status)
        {
            if (status == "pending")
            {
                _guestRoom.doAction(roomno, "Cleaning");
            }
            else if (status == "complete")
            {
                _guestRoom.doAction(roomno, "Cleaned");
            }
             return true;
        }
        public bool areaUpdateStatus(string areaname, string status)
        {
            if (status == "pending")
            {
                _publicArea.doAction(areaname, "Cleaning");
            }
            else if (status == "complete")
            {
                _publicArea.doAction(areaname, "Cleaned");
            }
            
            return true;
        }

    }
}