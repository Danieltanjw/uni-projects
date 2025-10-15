using System;
using ICT2106Module3.Models;
using System.Collections.Generic;

namespace ICT2106Module3.DataSource
{
    public interface IStaffScheduleMapper
    {
        public bool insert(StaffSchedule staffschedule);
        public bool updateSchedule();

        public StaffSchedule find(int staff_id, DateTime date);
        public List<StaffSchedule> findall(DateTime date);

    }
}