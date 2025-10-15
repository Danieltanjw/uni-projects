using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Components.CleaningStatus
{
    public interface ICleaningStatus
    {
        public bool doAction(int guest_room_name, string currentStatus); //For GuestRoom
        public bool doAction(string public_area_name, string currentStatus); //For PublicArea
    }
}
