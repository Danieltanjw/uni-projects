using System;
using System.Collections.Generic;
using System.Linq;
using ICT2106Module3.Components.Notification;
using ICT2106Module3.DataSource;
using ICT2106Module3.Models;

/* -- SCHEDULER COMPONENT IMPLEMENTATION --
 * 
 * ALL methods/functions require schedule() to be initialized first DAILY.
 * 
 * Handles Staff shift, schedule and assignment related features.
 * Initializes the daily staff schedules, and enables reassignment of staff
 * assignments between schedules.
 * Staff Shifts, Assignments and Schedules are created, manipulated here.
 * Also, allows updating of assignment status to Cleaned status, and 
 * adhoc assignments can be assigned to staff.
 * All assignments are EQUALLY DISTRIBUTED accross all the staff.
 */

namespace ICT2106Module3.Components.Scheduler
{
    public class Scheduler : IScheduler
    {
        private readonly IStaffShiftGateway _staffShiftGateway;
        private readonly IScheduleBuilder _scheduleBuilder;
        private readonly IAssignmentGateway _assignmentGateway;
        private readonly AssignmentFactory _assignmentFactory;

        public Scheduler(IStaffShiftGateway staffShiftGateway, IScheduleBuilder scheduleBuilder
            ,IAssignmentGateway assignmentGateway, AssignmentFactory assignmentFactory)
        {
            _staffShiftGateway = staffShiftGateway;
            _scheduleBuilder = scheduleBuilder;
            _assignmentGateway = assignmentGateway;
            _assignmentFactory = assignmentFactory;
        }

        /* Calls the schedule builder to build schedule for room attendants to clean
         * rooms. Only morning shift staff schedules are assigned assignments. Night shift
         * staff schedules are initialized empty until assigned later. Uses builder pattern.
         * @params {List<int>} listofrooms - a list of rooms for room attendants to clean
         * Done by Gordon
         * **/
        public bool schedule(List<int> listofrooms)
        {
            try
            {
                String staff_role = "RoomAttendant";
                DateTime today = DateTime.Today;
                if (!_scheduleBuilder.checkExistingSchedule(today, staff_role))
                {
                    _scheduleBuilder.buildShift("morning");
                    _scheduleBuilder.buildShift("night");
                    _scheduleBuilder.buildStaffSchedule(staff_role);
                    _scheduleBuilder.mapAssignmentToSchedule(listofrooms);
                }
                else
                {
                    Console.WriteLine("Stopped automatic scheduling because schedule already exists");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
                return false;
            }
            return true;
        }

        /* Calls the schedule builder to build schedule for housemen to clean
         * rooms. Only morning shift staff schedules are assigned assignments. Night shift
         * staff schedules are initialized empty until assigned later. Uses builder pattern. 
         * @params {List<string>} listofcommonarea - a list of common areas for housemen to clean
         * Done by Gordon
         * **/
        public bool schedule(List<string> listofcommonarea)
        {
            try
            {
                String staff_role = "Housemen";
                DateTime today = DateTime.Today;
                if (!_scheduleBuilder.checkExistingSchedule(today, staff_role))
                {
                    _scheduleBuilder.buildShift("morning");
                    _scheduleBuilder.buildShift("night");
                    _scheduleBuilder.buildStaffSchedule(staff_role);
                    _scheduleBuilder.mapAssignmentToSchedule(listofcommonarea);
                }
                else
                {
                    Console.WriteLine("Stopped automatic scheduling because schedule already exists");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
            return true;
        }

        /* Retrieves all schedules belonging to a particular staff on a particular date
         * @params { DateTime } date - the date of the schedule
         * @params { int } staff_id - id of the staff that the schedule belongs to
         * Done by Gordon
         * **/
        public StaffSchedule retrievePersonalSchedule(DateTime date, int staff_id)
        {
            return _scheduleBuilder.createSchedule(staff_id, date);
        }

        /* Retrieves all schedules belonging to a particular date
         * @params { DateTime } date - the date of the schedules to be retrieved
         * Done by Gordon
         * **/
        public List<StaffSchedule> retrieveDailySchedule(DateTime date)
        {
            return _scheduleBuilder.createAllSchedule(date);
        }

        /* Changes the room state from Dirty/Cleaning -> Cleaned
         * @params { DateTime } date - the date of the schedule
         * @params { int } staff_id - id of the staff that the schedule belongs to
         * @params { int } assignment_id - id of the targeted assignment 
         * Done by Gordon
         * **/
        public bool updateAssignmentStatus(DateTime date, int staff_id , int assignment_id)
        {
            try
            {
                StaffSchedule schedule = _scheduleBuilder.createSchedule(staff_id, date);
                foreach (var assignment in schedule.retrieveAssignments())
                {
                    if (Int32.Parse(assignment.retrieveAssignmentDetails("id")) == assignment_id)
                    {
                        assignment.updatestatus();
                        _assignmentGateway.update();



                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
            
            return false;
        }

        /* Takes the assignment from one StaffSchedule and transfers it over to another StaffSchedule
         * and then deletes the old assignment
         * @params { DateTime } date - the date of the schedules
         * @params { int } old_staff_id - id of the staff that the schedule belongs to
         * @params { int } new_staff_id - id of the targeted staff that the assignment is transfered to
         * @params { int } assignment_id - id of the targeted assignment 
         * Done by Gordon
         * **/
        public bool manualAssignAssignments(DateTime date, int old_staff_id, int new_staff_id, int assignment_id)
        {
            try
            {
                StaffSchedule old_staff_schedule = _scheduleBuilder.createSchedule(old_staff_id, date);
                StaffSchedule new_staff_schedule = _scheduleBuilder.createSchedule(new_staff_id, date);

                foreach (var old_assignment in old_staff_schedule.retrieveAssignments()) 
                {
                    if (Int32.Parse(old_assignment.retrieveAssignmentDetails("id")) == assignment_id)
                    {
                        //replace old foreign key, with new one
                        old_assignment.schedule_id = new_staff_schedule.schedule_id;
                        _assignmentGateway.update();
                        return true;
                    }
                }
            }
            catch (Exception e) 
            {
                Console.WriteLine(e.StackTrace);
            }
            return false;
        }

        /* Polymorphism
         * To balance & assign a list of common areas to roomAttendant, currently on shift.
         * Get all the roomAttendant id on the current shift, determined by current hour.
         * Get all StaffSchedules of roomAttendant working in current shift only.
         * Assigns the commonareas to each roomAttendant, equally. (balanced)
         * @params {List<String>} listofrooms - list of rooms worked on by roomAttendant only
         * Done by Gordon
         * **/
        public bool balanceWorkload(List<int> listofrooms)
        {
            try
            {
                DateTime today = DateTime.Today;
                DateTime now = DateTime.Now;
                int today_hour = now.Hour;
                List<int> roomAttendant_id_list = new List<int>();
                if (today_hour >= 7 && today_hour <= 16) //7am to 4pm
                {
                    roomAttendant_id_list = _staffShiftGateway.find(today, "morning")
                        .retreiveStaffonDuty("RoomAttendant");
                }
                else if (today_hour >= 15 && (today_hour <= 23 || today_hour == 0)) //3pm to 12am
                {
                    roomAttendant_id_list = _staffShiftGateway.find(today, "night")
                        .retreiveStaffonDuty("RoomAttendant");
                }

                List<StaffSchedule> schedule_list = _scheduleBuilder.createAllSchedule(today);
                List<StaffSchedule> housemen_schedule_list = new List<StaffSchedule>();
                //filter
                foreach (StaffSchedule schedule in schedule_list)
                {
                    if (schedule.staff_role == "RoomAttendant" && 
                        roomAttendant_id_list.Contains(schedule.staff_id))
                    {
                        housemen_schedule_list.Add(schedule);
                    }
                }
                //map StaffSchedule to workload
                var map = housemen_schedule_list.Select((schedule, i) =>
                          new { Schedule = schedule, Workload = schedule.retrieveWorkload() });

                //sort by workload, convert Enumerable to List
                var sorted_map = map.OrderBy(tuple => tuple.Workload).ToList();

                int index_pointer = 0; int size = housemen_schedule_list.Count;
                for (var i = 0; i < listofrooms.Count; i++)
                {
                    Assignment assignment = _assignmentFactory.createAssignment(listofrooms[i]);
                    assignment.schedule_id = sorted_map[index_pointer].Schedule.schedule_id;
                    sorted_map[index_pointer].Schedule.addAssignment(assignment);

                    index_pointer++;
                    if (index_pointer == size)
                    {
                        index_pointer = 0;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
                Console.WriteLine("Schedule doesn't exist");
                return false;
            }
            _assignmentGateway.update();
            return true;
        }

        /* Polymorphism
         * To balance & assign a list of common areas to housemen, currently on shift.
         * Get all the housemen id on the current shift, determined by current hour.
         * Get all StaffSchedules of housemen working in current shift only.
         * Assigns the commonareas to each housmen, equally. (balanced)
         * @params {List<String>} listofcommonarea - list of commonareas worked on by housemen only
         * Done by Gordon
         * **/
        public bool balanceWorkload(List<string> listofcommonarea) 
        {
            try 
            {
                DateTime today = DateTime.Today;
                DateTime now = DateTime.Now;
                int today_hour = now.Hour;
                List<int> housemen_id_list = new List<int>();
                if (today_hour >= 7 && today_hour <= 16) //7am to 4pm
                {
                    housemen_id_list = _staffShiftGateway.find(today, "morning")
                        .retreiveStaffonDuty("Housemen");
                }
                else if (today_hour >=15 && (today_hour <= 23 || today_hour == 0)) //3pm to 12am
                {
                    housemen_id_list= _staffShiftGateway.find(today, "night")
                        .retreiveStaffonDuty("Housemen");
                }               

                List<StaffSchedule> schedule_list = _scheduleBuilder.createAllSchedule(today);
                List<StaffSchedule> housemen_schedule_list = new List<StaffSchedule>();
                //filter
                foreach (StaffSchedule schedule in schedule_list) 
                {
                    if (schedule.staff_role == "Housemen" && 
                        housemen_id_list.Contains(schedule.staff_id))
                    {
                        housemen_schedule_list.Add(schedule);
                    }
                }
                //map StaffSchedule to workload
                var map = housemen_schedule_list.Select((schedule, i) =>
                          new { Schedule = schedule, Workload = schedule.retrieveWorkload() });

                //sort by workload, convert Enumerable to List
                var sorted_map = map.OrderBy(tuple => tuple.Workload).ToList();

                int index_pointer = 0; int size = housemen_schedule_list.Count;
                for (var i = 0; i < listofcommonarea.Count; i++)
                {
                    Assignment assignment = _assignmentFactory.createAssignment(listofcommonarea[i]);
                    assignment.schedule_id = sorted_map[index_pointer].Schedule.schedule_id;
                    sorted_map[index_pointer].Schedule.addAssignment(assignment);

                    index_pointer++;
                    if (index_pointer == size) 
                    {
                        index_pointer = 0;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
                Console.WriteLine("Schedule doesn't exist");
                return false;
            }
            _assignmentGateway.update();
            return true;
        }

        /* 
         * Retrieve list of Room attendant based on the date and shift type given
         * @params { DateTime } date - the date for the shift
         * @params { string } shift - type of shift. "morning" or "night"
         * Done by Ho Mun
         */
        public List<int> retrieveRoomAttendantShift(DateTime date, string shift)
        {
            var result = _staffShiftGateway.find(date, shift);
            var list = result.retreiveStaffonDuty("RoomAttendant");

            for(int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i].ToString());
            }
            return list;
        }
        /* 
         * Retrieve list of Housemen based on the date and shift type given
         * @params { DateTime } date - the date for the shift
         * @params { string } shift - type of shift. "morning" or "night"
         * Done by Ho Mun
         */
        public List<int> retrieveHousemanShift(DateTime date, string shift)
        {
            var result = _staffShiftGateway.find(date, shift);
            var list = result.retreiveStaffonDuty("Housemen");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i].ToString());
            }
            return list;
        }

    }
}
