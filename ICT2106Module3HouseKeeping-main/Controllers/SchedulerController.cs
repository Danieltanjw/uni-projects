using System.Diagnostics;
using ICT2106Module3.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ICT2106Module3.Components.Scheduler;
using System.Collections.Generic;
using System;
using ICT2106Module3.Components.StaffManagement;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ICT2106Module3.Controllers
{
    public class SchedulerController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IScheduler _scheduler;
        private readonly IScheduleBuilder _builder;
        private readonly IStaffManagement _staffManagement;

        public List<StaffSchedule> schedulerList = null;
        public List<StaffSchedule> presonalScheduleList = null;
        public List<Assignment> assignmentList = null;
        public List<Staff> staffList = null;

        List<int> staffOverloadedList = new List<int>();
        List<SelectListItem> StaffNameRoomAttendant = new List<SelectListItem>();
        List<SelectListItem> StaffNameHouseman = new List<SelectListItem>();
        public SchedulerController(ILogger<HomeController> logger, IScheduler scheduler, IScheduleBuilder builder, IStaffManagement staffManagement)
        {
            _logger = logger;
            _scheduler = scheduler;
            _builder = builder;
            _staffManagement = staffManagement;
        }
        public IActionResult OverallSchedulePage()
        {
            var id = HttpContext.Session.GetInt32("staffid");
            string name = _staffManagement.retrieveStaffName((int)id);
            HttpContext.Session.SetString("staffname", name);
            ViewBag.name = name;

            var date = DateTime.Today;
            ViewBag.Date = date.ToString("dddd, dd MMMM yyyy");
            //Get daily schedule
            this.schedulerList = _scheduler.retrieveDailySchedule(date);
            if (this.schedulerList != null)
            {
                ViewBag.schedulerList = schedulerList;
            }
            this.staffList = _staffManagement.retrieveAllStaff();
            if (this.staffList != null)
            {
                ViewBag.staffList = staffList;
            }
            // Value for DDL
            foreach (var staff in staffList)
            {
                if (staff.retrieveStaffDetails("staff_role") == "Room Attendant")
                {
                    StaffNameRoomAttendant.Add(new SelectListItem
                    {
                        Text = staff.retrieveStaffDetails("staff_name"),
                        Value = staff.retrieveStaffDetails("staff_id")
                    });
                }
                else if (staff.retrieveStaffDetails("staff_role") == "Housemen")
                {
                    StaffNameHouseman.Add(new SelectListItem
                    {
                        Text = staff.retrieveStaffDetails("staff_name"),
                        Value = staff.retrieveStaffDetails("staff_id")
                    });
                }
            }
            ViewBag.StaffNameRoomAttendant = StaffNameRoomAttendant;
            ViewBag.StaffNameHouseman = StaffNameHouseman;
            
            int overWorkCount = 0;
            int roomAttendantOverWorkCount = 0;
            int housemenOverWorkCount = 0;
            int assignmentTotal = 0;
            int assignmentComplete = 0;
            int assignmentIncomplete = 0;
            foreach (var schedule in schedulerList)
            {
                //Check if anyone overwork > 17
                if (schedule.retrieveWorkload() > 17)
                {
                    if (schedule.staff_role == "RoomAttendant")
                    {
                        roomAttendantOverWorkCount += 1;
                    }
                    else if (schedule.staff_role == "Housemen")
                    {
                        housemenOverWorkCount += 1;
                    }
                    overWorkCount += 1;
                    staffOverloadedList.Add(schedule.staff_id);
                }
                foreach (var assigment in schedule.retrieveAssignments())
                {
                    Console.WriteLine(assigment.retrieveIdentifier());
                    var status = assigment.retrieveAssignmentDetails("status");
                    if (status == "complete")
                    {
                        assignmentComplete += 1;
                    }
                    else if (status == "assigned")
                    {
                        assignmentIncomplete += 1;
                    }
                    assignmentTotal += 1;
                }
            }
            ViewBag.staffOverloadedList = staffOverloadedList;
            ViewBag.overWorkCount = overWorkCount;
            ViewBag.roomAttendantOverWorkCount = roomAttendantOverWorkCount;
            ViewBag.housemenOverWorkCount = housemenOverWorkCount;
            ViewBag.assignmentComplete = assignmentComplete;
            ViewBag.assignmentIncomplete = assignmentIncomplete;
            ViewBag.assignmentTotal = assignmentTotal;

            var roomAttendantList = _scheduler.retrieveRoomAttendantShift(date, "morning");
            ViewBag.numRoomAttendantWorkingDay = roomAttendantList.Count;
            var housemanList = _scheduler.retrieveHousemanShift(date, "morning");
            ViewBag.numHousemanWorkingDay = housemanList.Count;
            var morningShiftTotal = roomAttendantList.Count + housemanList.Count;
            ViewBag.morningShiftTotal = morningShiftTotal;

            roomAttendantList.Clear();
            housemanList.Clear();

            roomAttendantList = _scheduler.retrieveRoomAttendantShift(date, "night");
            ViewBag.numRoomAttendantWorkingNight = roomAttendantList.Count;
            housemanList = _scheduler.retrieveHousemanShift(date, "night");
            ViewBag.numHousemanWorkingNight = housemanList.Count;
            var nightShiftTotal = roomAttendantList.Count + housemanList.Count;
            ViewBag.nightShiftTotal = nightShiftTotal;

            return View();
        }

        [HttpPost] //Update status
        //[Route("Scheduler/OverallSchedulePage/")]
        public IActionResult OverallSchedulePage(IFormCollection form)
        {
            //Value to take in the status 
            DateTime date = Convert.ToDateTime(form["date"]);
            int oldStaffID = int.Parse(form["oldStaffID"]);
            int newStaffID = int.Parse(form["newStaffID"]);
            int assignmentID = int.Parse(form["assignmentID"]);
            string staffRole = form["staffRole"];
            string password = form["password"];
            string oldStaffName = "";
            string newStaffName = "";
            this.schedulerList = _scheduler.retrieveDailySchedule(date);
            //Get all the staff with assigment more than 17.
            foreach (var schedule in schedulerList)
            {
                if (schedule.retrieveWorkload() > 17)
                {
                    staffOverloadedList.Add(schedule.staff_id);
                }
            }

            this.staffList = _staffManagement.retrieveAllStaff();
            int checker = 0;
            //Get the staff name
            foreach (var staff in staffList)
            {
                if (staff.retrieveStaffDetails("staff_role") == staffRole)
                {
                    if(checker >= 2)
                    {
                        break;
                    }else
                    {
                        if (oldStaffID == int.Parse(staff.retrieveStaffDetails("staff_id")))
                        {
                            oldStaffName = staff.retrieveStaffDetails("staff_name");
                            checker += 1;
                        }
                        if (newStaffID == int.Parse(staff.retrieveStaffDetails("staff_id")))
                        {
                            newStaffName = staff.retrieveStaffDetails("staff_name");
                            checker += 1;
                        }
                    }
                }
            }
            if (password == "123")
            {
                if (!staffOverloadedList.Contains(newStaffID))
                {
                    var result = _scheduler.manualAssignAssignments(date, oldStaffID, newStaffID, assignmentID);
                    if (result == true)
                    {
                        ViewBag.Message = ("Assginment change successfully, the assigment from " + oldStaffName + " has been reassign to " + newStaffName + "." );
                    }
                    else if (result == false)
                    {
                        ViewBag.Message = ("Assginment unable to change. Contact System admin");
                    }
                } else
                {
                    var result = _scheduler.manualAssignAssignments(date, oldStaffID, newStaffID, assignmentID);
                    if (result == true)
                    {
                        ViewBag.Message = ("Assginment change successfully however " + newStaffName +" currently has more than 17 assigment currently");
                    }
                    else if (result == false)
                    {
                        ViewBag.Message = ("Assginment unable to change. Contact System admin");
                    }                    
                }
                
            } else
            {
                ViewBag.Message = ("Sorry the Manager code you key is invalid.");
            }
            

            ViewBag.Date = date.ToString("dddd, dd MMMM yyyy");
            //Get daily schedule
            this.schedulerList = _scheduler.retrieveDailySchedule(date);
            if (this.schedulerList != null)
            {
                ViewBag.schedulerList = schedulerList;
            }
            this.staffList = _staffManagement.retrieveAllStaff();
            if (this.staffList != null)
            {
                ViewBag.staffList = staffList;
            }
            // Value for DDL
            foreach (var staff in staffList)
            {
                if (staff.retrieveStaffDetails("staff_role") == "Room Attendant")
                {
                    StaffNameRoomAttendant.Add(new SelectListItem
                    {
                        Text = staff.retrieveStaffDetails("staff_name"),
                        Value = staff.retrieveStaffDetails("staff_id")
                    });
                }
                else if (staff.retrieveStaffDetails("staff_role") == "Housemen")
                {
                    StaffNameHouseman.Add(new SelectListItem
                    {
                        Text = staff.retrieveStaffDetails("staff_name"),
                        Value = staff.retrieveStaffDetails("staff_id")
                    });
                }
            }
            ViewBag.StaffNameRoomAttendant = StaffNameRoomAttendant;
            ViewBag.StaffNameHouseman = StaffNameHouseman;

            int overWorkCount = 0;
            int roomAttendantOverWorkCount = 0;
            int housemenOverWorkCount = 0;
            int assignmentTotal = 0;
            int assignmentComplete = 0;
            int assignmentIncomplete = 0;
            staffOverloadedList.Clear();
            foreach (var schedule in schedulerList)
            {
                //Check if anyone overwork > 17
                if (schedule.retrieveWorkload() > 17)
                {
                    if (schedule.staff_role == "RoomAttendant")
                    {
                        roomAttendantOverWorkCount += 1;
                    }
                    else if (schedule.staff_role == "Housemen")
                    {
                        housemenOverWorkCount += 1;
                    }
                    overWorkCount += 1;
                    staffOverloadedList.Add(schedule.staff_id);
                }
                foreach (var assigment in schedule.retrieveAssignments())
                {
                    Console.WriteLine(assigment.retrieveIdentifier());
                    var status = assigment.retrieveAssignmentDetails("status");
                    if (status == "complete")
                    {
                        assignmentComplete += 1;
                    }
                    else if (status == "assigned")
                    {
                        assignmentIncomplete += 1;
                    }
                    assignmentTotal += 1;
                }
            }
            ViewBag.staffOverloadedList = staffOverloadedList;
            ViewBag.overWorkCount = overWorkCount;
            ViewBag.roomAttendantOverWorkCount = roomAttendantOverWorkCount;
            ViewBag.housemenOverWorkCount = housemenOverWorkCount;
            ViewBag.assignmentComplete = assignmentComplete;
            ViewBag.assignmentIncomplete = assignmentIncomplete;
            ViewBag.assignmentTotal = assignmentTotal;

            var roomAttendantList = _scheduler.retrieveRoomAttendantShift(date, "morning");
            ViewBag.numRoomAttendantWorkingDay = roomAttendantList.Count;
            var housemanList = _scheduler.retrieveHousemanShift(date, "morning");
            ViewBag.numHousemanWorkingDay = housemanList.Count;
            var morningShiftTotal = roomAttendantList.Count + housemanList.Count;
            ViewBag.morningShiftTotal = morningShiftTotal;

            roomAttendantList.Clear();
            housemanList.Clear();

            roomAttendantList = _scheduler.retrieveRoomAttendantShift(date, "night");
            ViewBag.numRoomAttendantWorkingNight = roomAttendantList.Count;
            housemanList = _scheduler.retrieveHousemanShift(date, "night");
            ViewBag.numHousemanWorkingNight = housemanList.Count;
            var nightShiftTotal = roomAttendantList.Count + housemanList.Count;
            ViewBag.nightShiftTotal = nightShiftTotal;


            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
