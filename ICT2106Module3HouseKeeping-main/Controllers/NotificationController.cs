using System;
using System.Diagnostics;
using ICT2106Module3.Components.Notification;
using ICT2106Module3.Components.Scheduler;
using ICT2106Module3.Components.StaffManagement;
using ICT2106Module3.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ICT2106Module3.Controllers
{
    /* Notification Controller
    * Connects to view to retrieve data from Business Layer
    * Connects to Notification to help notify the new state of the room/commonarea
    * Retrieves personal schedule of staff so as to update status of room/commonarea and their assignment status
    * Done by Yue Heng
    */
    public class NotificationController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IScheduler _scheduler;
        private readonly INotification _notification;
        private readonly IStaffManagement _staffManagement;

        public NotificationController(ILogger<HomeController> logger, IScheduler scheduler, INotification notification, IStaffManagement staffManagement)
        {
            _logger = logger;
            _scheduler = scheduler;
            _notification = notification;
            _staffManagement = staffManagement;
        }
        [HttpGet]
        public IActionResult PersonalSchedulePage()
        {
            var id = HttpContext.Session.GetInt32("staffid");
            string name = _staffManagement.retrieveStaffName((int)id);
            HttpContext.Session.SetString("staffname", name);
            ViewBag.name = name;
            if (HttpContext.Session.GetString("staffrole") != "Housemen" &&
                HttpContext.Session.GetString("staffrole") != "Room Attendant") 
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                var schedule = _scheduler.retrievePersonalSchedule(DateTime.Today, (int)HttpContext.Session.GetInt32("staffid"));
                var assignments = schedule.retrieveAssignments();
                var srole = HttpContext.Session.GetString("staffrole");
                //ViewBag.staffrole = HttpContext.Session.GetString("staffrole");
                System.Diagnostics.Trace.WriteLine(srole);
                ViewBag.staffroles = srole;
                ViewBag.assignments = assignments;
                return View();
            }
        }
        [HttpPost]
        public IActionResult PersonalSchedulePage(IFormCollection form)
        {
            if (HttpContext.Session.GetString("staffrole") != "Housemen" &&
                HttpContext.Session.GetString("staffrole") != "Room Attendant")
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                string assignmentid = form["id"];
                _scheduler.updateAssignmentStatus(DateTime.Today,
                    (int)HttpContext.Session.GetInt32("staffid"),
                    Int32.Parse((assignmentid)));

                var schedule = _scheduler.retrievePersonalSchedule(DateTime.Today, 
                    (int)HttpContext.Session.GetInt32("staffid"));

                foreach (Assignment assignment in schedule.assignment_list)
                {
                    if (assignment.retrieveAssignmentDetails("id") == assignmentid)
                    {
                        var isNumeric = int.TryParse(assignment.retrieveIdentifier(), out var identifier);
                        if (isNumeric == true)
                        {
                            _notification.roomUpdateStatus(identifier,
                                assignment.retrieveAssignmentDetails("status"));
                        }
                        else
                        {
                            _notification.areaUpdateStatus(assignment.retrieveIdentifier(),
                                assignment.retrieveAssignmentDetails("status"));
                        }
                    }
                }
                var assignments = schedule.retrieveAssignments();
                ViewBag.staffrole = HttpContext.Session.GetInt32("staffrole");
                ViewBag.assignments = assignments;
                return View();
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}