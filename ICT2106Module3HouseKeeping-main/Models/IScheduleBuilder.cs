using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    public interface IScheduleBuilder
    {
        public bool checkExistingSchedule(DateTime date, String staff_role);
        public bool buildShift(string shiftType);
        public bool buildStaffSchedule(string cmd);
        public bool mapAssignmentToSchedule(List<int> listofrooms);
        public bool mapAssignmentToSchedule(List<string> listofcommonarea);
        public StaffSchedule createSchedule(int staff_id, DateTime date);
        public List<StaffSchedule> createAllSchedule(DateTime date);



    }
}
