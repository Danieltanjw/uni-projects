using System;
using System.Collections.Generic;
using System.Linq;
using ICT2106Module3.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace ICT2106Module3.DataSource
{
    /* StaffSchedule Mapper
    * Uses HousekeepingDB to connect to database
    * Helps to retrieve the StaffScheduleMapper data for the ScheduleBuilder to instantiate
    * Done by Yue Heng
    */
    public class StaffScheduleMapper:IStaffScheduleMapper
    {
        private readonly IHouseKeepingDB _appContext;

        public StaffScheduleMapper(IHouseKeepingDB appContext)
        {
            _appContext = appContext;
        }
        public bool insert(StaffSchedule staffschedule)
        {
            _appContext.StaffScheduleDB().Add(staffschedule);
            _appContext.SaveChanges();
            return true;
        }

        public bool updateSchedule()
        {
            _appContext.SaveChanges();
            return true;
        }

        public StaffSchedule find(int staff_id, DateTime date)
        {
            var schedule = _appContext.StaffScheduleDB().
                Include(x => x.assignment_list).ToList().
                FirstOrDefault(schedule => schedule.staff_id == staff_id && schedule.date == date);

            var CAAssignment = _appContext.CommonAreaAssignmentDB()
                .Where(x => x.schedule_id == schedule.schedule_id).ToList();

            var RoomAssignments = _appContext.RoomAssignmentDB()
               .Where(x => x.schedule_id == schedule.schedule_id).ToList();

            schedule.assignment_list = CAAssignment.Cast<Assignment>().ToList();
            var castedRoomAssignments = RoomAssignments.Cast<Assignment>().ToList();
            schedule.assignment_list.AddRange(castedRoomAssignments);
            return schedule;
        }
        public List<StaffSchedule> findall(DateTime date)
        {

            List<StaffSchedule>schedules = _appContext.StaffScheduleDB().Include(x => x.assignment_list).ToList().Where(schedule => schedule.date == date).ToList();

            foreach (StaffSchedule schedule in schedules)
            {
                var CAAssignment = _appContext.CommonAreaAssignmentDB()
               .Where(x => x.schedule_id == schedule.schedule_id).ToList();

                var RoomAssignments = _appContext.RoomAssignmentDB()
                   .Where(x => x.schedule_id == schedule.schedule_id).ToList();

                schedule.assignment_list = CAAssignment.Cast<Assignment>().ToList();
                var castedRoomAssignments = RoomAssignments.Cast<Assignment>().ToList();
                schedule.assignment_list.AddRange(castedRoomAssignments);
            }
            return schedules;

        }

    }
}