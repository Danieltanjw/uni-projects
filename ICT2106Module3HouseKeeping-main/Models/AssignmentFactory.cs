using ICT2106Module3.DataSource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    /* Factory Creational Pattern Mainly Instantiates Assignments such as:
    * Room Assignments and Common Area Assignments
    * Used by ScheduleBuilder to help construct staff schedules which consists of list of assignments
    * Done by Yue Heng
    */
    public class AssignmentFactory
    {
        private readonly IAssignmentGateway _AssignmentGateway;

        public AssignmentFactory(IAssignmentGateway assignmentGateway)
        {
            _AssignmentGateway = assignmentGateway;
        }
        public Assignment createAssignment(int roomid)
        {
            return _AssignmentGateway.insert("assigned",roomid);
        }
        public Assignment createAssignment(string area_name)
        {
            return _AssignmentGateway.insert("assigned", area_name);
        }
        
    }
}