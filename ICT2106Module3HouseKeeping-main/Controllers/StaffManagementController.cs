using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ICT2106Module3.Models;
using ICT2106Module3.Components.StaffManagement;
using ICT2106Module3.Components.Notification;
using Microsoft.AspNetCore.Http;
using ICT2106Module3.Components.Authenticate;

namespace ICT2106Module3.Controllers
{
    public class StaffManagementController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IStaffManagement _staffManagement;
        private readonly IAuthenticate _authenticate;
        public List<Staff> stafflist = null;

        public string name = "";

        public StaffManagementController(ILogger<HomeController> logger, IStaffManagement staffManagement, IAuthenticate authenticate)
        {
            _logger = logger;
            _staffManagement = staffManagement;
        }

        public IActionResult ManageStaff()
        {
            if (HttpContext.Session.GetString("staffrole") != "sysadmin")
            {
                return RedirectToAction("Index", "Home");
            }

            //Get all staff from database
            this.stafflist = _staffManagement.retrieveAllStaff();

            if (this.stafflist != null)
            {
                ViewBag.stafflist = stafflist;
            }
            return View();
        }
        /* CreateForm methods to capture HttpPost to create staff account and handle form inputs
           Display ViewBag dialog message if staff create is successful */
        [HttpPost]
        public IActionResult createForm()
        {
            string username = (Request.Form["username"]);
            string email = (Request.Form["email"]);
            string password = (Request.Form["password"]);
            string name = (Request.Form["name"]);
            string role = (Request.Form["sRole"]);
            _staffManagement.createStaff(username, email, password, name, role);

            //Get all staff from database
            this.stafflist = _staffManagement.retrieveAllStaff();

            if (this.stafflist != null)
            {
                ViewBag.stafflist = stafflist;
            }

            //ViewBag message for dialog
            ViewBag.display = true;
            ViewBag.message = "Successfully Created Staff";

            return View("ManageStaff");
        }

        /* updateForm methods to capture HttpPost to update exsisting staff account and handle form inputs 
           Display ViewBag dialog message if staff update is successful */
        public IActionResult updateForm()
        {
            int id = Int32.Parse((Request.Form["id"]));
            string email = (Request.Form["email"]);
            string password = (Request.Form["password"]);
            string name = (Request.Form["name"]);
            string role = (Request.Form["sRole"]);
            _staffManagement.updateStaff(id, email, password, name, role);

            //Get all staff from database
            this.stafflist = _staffManagement.retrieveAllStaff();

            if (this.stafflist != null)
            {
                ViewBag.stafflist = stafflist;
            }

            //ViewBag message for dialog
            ViewBag.display = true;
            ViewBag.message = "Successfully Updated Staff";

            return View("ManageStaff");
        }

        /* deleteForm methods to capture HttpPost to delete exsisting staff account and handle form inputs 
           Display ViewBag dialog message if staff delete is successful */
        public IActionResult deleteForm()
        {
            int id = Int32.Parse((Request.Form["id"]));
            _staffManagement.deleteStaff(id);

            //Get all staff from database
            this.stafflist = _staffManagement.retrieveAllStaff();

            if (this.stafflist != null)
            {
                ViewBag.stafflist = stafflist;
            }

            //ViewBag message for dialog
            ViewBag.display = true;
            ViewBag.message = "Successfully Deleted Staff";

            return View("ManageStaff");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}