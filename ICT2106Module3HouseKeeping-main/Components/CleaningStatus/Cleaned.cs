using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Components.CleaningStatus
{
    public class Cleaned : ICleaningStatus {
        private readonly string DIRTY = "Dirty";
        private readonly string CLEANED = "Cleaned";
        private readonly string OUT_OF_ORDER= "Out Of Order";
        private string errorMsg = "";

        private bool toCleaned(string currentStatus) {
            try {
                //Check status currently
                if (currentStatus == DIRTY || currentStatus == CLEANED || currentStatus == OUT_OF_ORDER) {
                    throw new CleaningStatusTransitionException(currentStatus, CLEANED);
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
            if (toCleaned(currentStatus)) {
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
            if (toCleaned(currentStatus)) {
                return true;
            } else {
                //Log error
                Console.WriteLine(errorMsg);
                return false;
            }
        }
    }
}