using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.DataSource;

/* -- BUILDER DESIGN PATTERN -- 
 * 
 * To build new StaffSchedules, 
 * (NOTE: These steps to be only called in Scheduler.schedule(List<variable>))
 * Execute in this order:
 * 1. checkExistingSchedule()
 * 2. buildShift()
 * 3. buildStaffSchedule()
 * 4. mapAssignmentToSchedule()
 * 
 * To create/instantiate EXISTING StaffSchedule, 
 * Call createSchedule() or createAllSchedule()
 * 
 * Author: Gordon
 * **/

namespace ICT2106Module3.Models
{
    public class ScheduleBuilder : IScheduleBuilder
    {
        private readonly IStaffGateway _staffGateway;
        private readonly IStaffShiftGateway _staffShiftGateway;
        private readonly AssignmentFactory _assignmentFactory;
        private readonly IStaffScheduleMapper _staffSchedulerMapper;
        private readonly IAssignmentGateway _assignmentGateway;
        private StaffShift morningShift;
        private StaffShift nightShift;
        private List<StaffSchedule> staffSchedule_list;
        private DateTime date;

        public ScheduleBuilder(IStaffGateway staffGateway, IStaffShiftGateway staffShiftGateway,
            AssignmentFactory assignmentFactory, IStaffScheduleMapper staffScheduleMapper,
            IAssignmentGateway assignmentGateway)
        {
            _staffGateway = staffGateway;
            _staffShiftGateway = staffShiftGateway;
            _assignmentFactory = assignmentFactory;
            _staffSchedulerMapper = staffScheduleMapper;
            _assignmentGateway = assignmentGateway;
            staffSchedule_list = new List<StaffSchedule>();
        }

        /* Check if schedule at specific date exists. also initializes the date to be used
         * for all the schedules created
         * @params {DateTime} date - the current system date (dd/mm/yyyy)
         * Done by Gordon
         * **/
        public bool checkExistingSchedule(DateTime date, String staff_role)
        {
            bool scheduleExists = false;
            this.date = date;
            var schedule_list = _staffSchedulerMapper.findall(this.date);

            if (schedule_list.Count != 0)
            {
                foreach (var schedule in schedule_list)
                {
                    if (schedule.staff_role == staff_role)
                    {
                        scheduleExists = true;
                    }
                }

                return (scheduleExists) ? true : false;
            }
            else
            {
                //Signal OK to start Scheduling because no housemen or roomattendant schedule exists
                return false;
            }

        }

        /* To create and fetch staff shift using current system date
         * @params {string} shiftType - type of shift. "morning" or "night"
         * Done by Homun
         * **/
        public bool buildShift(string shiftType)
        {

            var shiftList = _staffShiftGateway.find(this.date, shiftType);
            if (shiftList != null)
            {
                return false;
            }
            
            //raw List
            var roomAttendantList = _staffGateway.findAllRoomAttendant();
            var housemenList = _staffGateway.findAllHousemen();

            //final list
            var roomAttendantDutyList = new List<int>();
            var housemanDutyList = new List<int>();

            var numberOfRoomAttendant = roomAttendantList.Count();
            var numberOfHousemen = housemenList.Count();

            int id = 0;
            switch (shiftType)
            {
                case ("morning"):
                    for (int i = 0; i < numberOfRoomAttendant - 2; i++)
                    {
                        id = Int32.Parse(roomAttendantList[i].retrieveStaffDetails("staff_id"));
                        roomAttendantDutyList.Add(id);
                    }
                    for (int i = 0; i < numberOfHousemen - 1; i++)
                    {
                        id = Int32.Parse(housemenList[i].retrieveStaffDetails("staff_id"));
                        housemanDutyList.Add(id);
                    }
                    this.morningShift = new StaffShift(roomAttendantDutyList, housemanDutyList, date, shiftType);
                    _staffShiftGateway.insert(morningShift);
                    break;
                case ("night"):
                    for (int i = numberOfRoomAttendant - 2; i < numberOfRoomAttendant; i++)
                    {
                        id = Int32.Parse(roomAttendantList[i].retrieveStaffDetails("staff_id"));
                        roomAttendantDutyList.Add(id);
                    }
                    id = Int32.Parse(housemenList[numberOfHousemen - 1].retrieveStaffDetails("staff_id"));
                    housemanDutyList.Add(id);
                    this.nightShift = new StaffShift(roomAttendantDutyList, housemanDutyList, date, shiftType);
                    _staffShiftGateway.insert(nightShift);
                    break;
            }

            return true;
        }

        /* Instantiates and appends the StaffSchedule of all staff (type, depending on cmd)
         * @params {string} cmd - the type of staff. "housemen" or "roomAttendant"
         * Done by Gordon
         * **/
        public bool buildStaffSchedule(string cmd)
        {
            var staff_id_list = new List<int>();
            staff_id_list.AddRange(this.morningShift.retreiveStaffonDuty(cmd));
            staff_id_list.AddRange(this.nightShift.retreiveStaffonDuty(cmd));

            foreach (int staff_id in staff_id_list)
            {
                //Append a new StaffSchedule into the list. Note that the assignment_list is still empty.
                //create -> insert -> update UnitOfWork -> retrieve and append to list
                StaffSchedule schedule = new StaffSchedule(staff_id, cmd, this.date, new List<Assignment>());
                _staffSchedulerMapper.insert(schedule);
                _staffSchedulerMapper.updateSchedule();
                schedule = _staffSchedulerMapper.find(staff_id, this.date);
                staffSchedule_list.Add(schedule);
            }
            return true;
        }

        /* Polymorphism
         * Takes a list of staff schedules, performs workbalancing,
         * and assigns the Assignments to each staff schedule.
         * Also updates the database through Unit of Work
         * @params {List<int>} listofrooms - list of rooms
         * **/
        public bool mapAssignmentToSchedule(List<int> listofrooms)
        {
            try
            {

                List<Assignment> assignmentList = new List<Assignment>();
                foreach (int room in listofrooms)
                {
                    assignmentList.Add(_assignmentFactory.createAssignment(room));
                }

                /**
                 * Sorting algorithm
                 * 
                 * Using selection sort
                 * Retrieve the workload of all the staff
                 * store in an array then sort from lowest to highest
                 * use a second array to store the position of the staff
                 * int[] numberOfAssignment holds the array for workload for each staff
                 * int[] position holds position of the item after sorting
                 * 
                 */
                List<StaffSchedule> roomAttendant_schedule_list = new List<StaffSchedule>();

                List<int> onDutyStaffId = this.morningShift.retreiveStaffonDuty("RoomAttendant");

                // get all room attendant from list
                foreach (StaffSchedule schedule in this.staffSchedule_list)
                {
                    if (schedule.staff_role == "RoomAttendant")
                    {
                        if (onDutyStaffId.Contains(schedule.staff_id))
                        {
                            roomAttendant_schedule_list.Add(schedule);
                        }

                    }
                }

                int manpower = roomAttendant_schedule_list.Count;

                int temp, minimum = 0;
                int[] numberOfAssignment = new int[manpower];
                int[] position = new int[manpower];
                int counter = 0;

                // setting up for sorting
                foreach (StaffSchedule schedule in roomAttendant_schedule_list)
                {
                    numberOfAssignment[counter] = schedule.retrieveWorkload();
                    position[counter] = counter;
                    counter++;
                }

                // selection sort
                for (int i = 0; i < manpower - 1; i++)
                {
                    minimum = i;
                    for (int j = i + 1; j < manpower; j++)
                    {
                        if (numberOfAssignment[j] < numberOfAssignment[minimum])
                        {
                            minimum = j;
                        }
                    }
                    temp = numberOfAssignment[minimum];
                    numberOfAssignment[minimum] = numberOfAssignment[i];
                    numberOfAssignment[i] = temp;

                    temp = position[minimum];
                    position[minimum] = position[i];
                    position[i] = temp;
                }

                // assigning rooms based on sorted list
                foreach (int room in listofrooms)
                {
                    if (counter > manpower - 1)
                    {
                        counter = 0;
                    }

                    assignmentList[room].schedule_id = roomAttendant_schedule_list[position[counter]].schedule_id;
                    roomAttendant_schedule_list[position[counter]].addAssignment(assignmentList[room]);
                    _staffSchedulerMapper.updateSchedule();
                    _assignmentGateway.update();
                    counter++;

                }

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        /* Polymorphism
         * Takes a list of staff schedules, performs workbalancing,
         * and assigns the Assignments to each staff schedule.
         * Also updates the database through Unit of Work
         * @params {List<string>} listofcommonarea - list of common areas
         * **/
        public bool mapAssignmentToSchedule(List<string> listofcommonarea)
        {
            try
            {
                List<Assignment> assignmentList = new List<Assignment>();
                foreach (string area in listofcommonarea)
                {
                    assignmentList.Add(_assignmentFactory.createAssignment(area));
                }

                /**
                 * Sorting algorithm
                 * 
                 * Using selection sort
                 * Retrieve the workload of all the staff
                 * store in an array then sort from lowest to highest
                 * use a second array to store the position of the staff
                 * int[] numberOfAssignment holds the array for workload for each staff
                 * int[] position holds position of the item after sorting
                 */
                List<StaffSchedule> housemen_schedule_list = new List<StaffSchedule>();

                List<int> onDutyStaffId = this.morningShift.retreiveStaffonDuty("Housemen");
                // get all houseman from list
                foreach (StaffSchedule schedule in this.staffSchedule_list)
                {
                    if (schedule.staff_role == "Housemen")
                    {
                        if (onDutyStaffId.Contains(schedule.staff_id))
                        {
                            housemen_schedule_list.Add(schedule);
                        }
                    }
                }

                int manpower = housemen_schedule_list.Count;

                int temp, minimum = 0;
                int[] numberOfAssignment = new int[manpower];
                int[] position = new int[manpower];
                int counter = 0;

                // setting up for sorting
                foreach (StaffSchedule schedule in housemen_schedule_list)
                {
                    numberOfAssignment[counter] = schedule.retrieveWorkload();
                    position[counter] = counter;
                    counter++;
                }

                // selection sort
                for (int i = 0; i < manpower - 1; i++)
                {
                    minimum = i;
                    for (int j = i + 1; j < manpower; j++)
                    {
                        if (numberOfAssignment[j] < numberOfAssignment[minimum])
                        {
                            minimum = j;
                        }
                    }
                    temp = numberOfAssignment[minimum];
                    numberOfAssignment[minimum] = numberOfAssignment[i];
                    numberOfAssignment[i] = temp;

                    temp = position[minimum];
                    position[minimum] = position[i];
                    position[i] = temp;
                }

                counter = 0;
                int areaCounter = 0;
                int numArea = listofcommonarea.Count;

                // assigning common area after sorting
                foreach (string area in listofcommonarea)
                {
                    if (counter > manpower - 1)
                    {
                        counter = 0;
                    }
                    assignmentList[areaCounter].schedule_id = housemen_schedule_list[position[counter]].schedule_id;
                    housemen_schedule_list[position[counter]].addAssignment(assignmentList[areaCounter]);
                    _staffSchedulerMapper.updateSchedule();
                    _assignmentGateway.update();
                    areaCounter++;
                    counter++;

                }

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        /* Retrieves 1 staff schedule, based on staff id and date of the schedule
         * @params { int } staff_id - specifies which staff's schedule to fetch
         * @params { DateTime } date - specifies the date of the schedule to fetch
         * Done by Gordon
         */
        public StaffSchedule createSchedule(int staff_id, DateTime date)
        {
            return _staffSchedulerMapper.find(staff_id, date);
        }

        /* Retrieves ALL staff schedules of a particular date
         * @params { int } staff_id - specifies which staff's schedule to fetch
         * @params { DateTime } date - specifies the date of the schedule to fetch
         * Done by Gordon
         */
        public List<StaffSchedule> createAllSchedule(DateTime date)
        {
            return _staffSchedulerMapper.findall(date);
        }
    }
}
