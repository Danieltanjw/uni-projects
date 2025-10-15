using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    /* Derived class from assignments such as
    * This assignments are given to Room Attendents
    * Room id is the identifier given to us by Module 3 Team 5 to help Notification Component
    * Update the status of the Guest Rooms later on later on
    * Done by Yue Heng
    */
    public class RoomAssignment : Assignment
    {

        private int roomid { get; set; }

        public RoomAssignment()
        {

        }
        public RoomAssignment(string status, int roomid) : base(status)
        {
            this.roomid = roomid;
        }

        public RoomAssignment(int assignment_id, string status, int roomid, int schedule_id) 
            : base(assignment_id, status, schedule_id)
        {
            this.roomid = roomid;
        }
        public override string retrieveIdentifier()
        {
            return this.roomid.ToString();
        }

    }
}
