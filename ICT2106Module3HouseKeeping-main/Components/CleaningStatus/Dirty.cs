using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Components.Scheduler;

namespace ICT2106Module3.Components.CleaningStatus
{
    public class Dirty : ICleaningStatus {
        private readonly string CLEANING = "Cleaning";
        private readonly string DIRTY = "Dirty";
        private string errorMsg = "";
        private IScheduler _scheduler;

        public Dirty(IScheduler scheduler) {
            _scheduler = scheduler;
        }
        private bool toDirty(string currentStatus) {
            try {
                //Check status currently
                if (currentStatus == CLEANING || currentStatus == DIRTY) {
                    throw new CleaningStatusTransitionException(currentStatus, DIRTY);
                } else {
                    return true;
                }
            } catch (CleaningStatusTransitionException ex) {
                //Print error message to console and return false
                errorMsg = ex.ToString();
                return false;
            }
        }

        //For Guest Rooms
        public bool doAction(int guest_room_name, string currentStatus)
        {
            if (toDirty(currentStatus)) {
                //Call Yueheng scheduler to pass him the list of rooms at Scheduler
                List<int> guestRoomList = new List<int>();
                guestRoomList.Add(guest_room_name);
                _scheduler.balanceWorkload(guestRoomList);
                return true;
            }
            else {
                //Log error
                Console.WriteLine(errorMsg);
                return false;
            }
        }

        //For Public Areas
        public bool doAction(string public_area_name, string currentStatus) {
            if (toDirty(currentStatus)) {
                //Call Yueheng scheduler to pass him the list of rooms at Scheduler
                List<string> publicAreaList = new List<string>();
                publicAreaList.Add(public_area_name);
                _scheduler.balanceWorkload(publicAreaList);
                return true;
            } else {
                //Log error
                Console.WriteLine(errorMsg);
                return false;
            }
        } 
    }
}