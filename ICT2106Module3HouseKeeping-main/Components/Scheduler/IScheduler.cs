using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;

namespace ICT2106Module3.Components.Scheduler
{
    public interface IScheduler
    {

        public bool schedule(List<int> listofrooms);
        public bool schedule(List<string> listofcommonarea);
        public StaffSchedule retrievePersonalSchedule(DateTime date, int staff_id);
        public List<StaffSchedule> retrieveDailySchedule(DateTime date);
        //public string[] retrieveShift(DateTime date, string shift);
        public bool updateAssignmentStatus(DateTime date, int staff_id, int assignment_id);
        public bool manualAssignAssignments(DateTime date, int old_staff_id, int new_staff_id, int assignment_id);
        public bool balanceWorkload(List<int> listofrooms);
        public bool balanceWorkload(List<string> listofcommonarea);
        public List<int> retrieveHousemanShift(DateTime date, string shift);
        public List<int> retrieveRoomAttendantShift(DateTime date, string shift);
    }
}
