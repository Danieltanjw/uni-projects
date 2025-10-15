using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    /* Derived class from assignments such as
    * This assignments are given to Houseman
    * Area_name is the identifier given to us by Module 3 Team 5 to help Notification Component
    * Update the status of the Common area later on
    * Done by Yue Heng
    */
    public class CommonAreaAssignment:Assignment
    {
        private string area_name { get; set; }
         
        public CommonAreaAssignment(string status, string area_name) : base(status)
        {
            this.area_name = area_name;
        }
        public CommonAreaAssignment(int assignment_id, string status, string area_name, int schedule_id) : 
            base(assignment_id, status, schedule_id)
        {
            this.area_name = area_name;
        }

        public override string retrieveIdentifier()
        {
            return this.area_name;
        }
    }
}
