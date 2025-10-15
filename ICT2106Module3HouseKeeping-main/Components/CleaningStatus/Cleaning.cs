using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Components.CleaningStatus
{
    public class Cleaning : ICleaningStatus {
        private readonly string CLEANED = "Cleaned";
        private readonly string CLEANING = "Cleaning";
        private readonly string OUT_OF_ORDER= "Out Of Order";
        private string errorMsg = "";
        private bool toCleaning(string currentStatus) {
           try {
                //Check status currently
                if (currentStatus == CLEANED || currentStatus == CLEANING || currentStatus == OUT_OF_ORDER) {
                    throw new CleaningStatusTransitionException(currentStatus, CLEANING);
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
            if (toCleaning(currentStatus)) {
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
             if (toCleaning(currentStatus)) {
                return true;
            } else {
                //Log error
                Console.WriteLine(errorMsg);
                return false;
            }
        } 
    }
}