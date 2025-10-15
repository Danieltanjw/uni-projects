using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ICT2106Module3.Models;
using ICT2106Module3.Components.Requests;
using Microsoft.AspNetCore.Http;

using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.Components.PublicAreas;

namespace ICT2106Module3.Controllers
{
    public class MaintenanceController : Controller
    {        
        private readonly ILogger<HomeController> _logger;
        private readonly IMaintenance _maintenance;
        private readonly IGuestRoom _guestRoom;
        private readonly IPublicArea _publicArea;

        public MaintenanceController(ILogger<HomeController> logger, IMaintenance maintenance, IGuestRoom guestRoom, IPublicArea publicArea)
        {
            //services.AddScoped<IMaintenance, MaintenanceManagement>(); in Startup.cs
            _logger = logger;
            _maintenance = maintenance;
            _guestRoom = guestRoom;
            _publicArea = publicArea;
        }

        /// <summary>
        /// fetch staff name, fetch any messages from http session
        /// fetch get all maintenanceIssues.
        /// fetch allGuestRoomDetail(Team5), allPublicArea(Team5) and 
        /// abstract all locations from these and to get which floor the 
        /// room/public area is located.
        /// </summary>
        /// <returns>View</returns>
        public IActionResult Maintenance()
        {
            // Maintenance page
            try
            {
                ViewBag.name = HttpContext.Session.GetString("staffname");
            }
            catch
            {
                ViewBag.name = "";
            }

            // fetch any message from previous actions
            try
            {
                string flashMsgFromSession = HttpContext.Session.GetString("flashMessage");
                if (flashMsgFromSession.Length > 0)
                {
                    ViewBag.flashMessage = flashMsgFromSession;
                }
                else
                {
                    ViewBag.flashMessage = null;
                }
            }
            catch
            {
                ViewBag.flashMessage = null;
            }

            // clear session used to store flashMessage
            HttpContext.Session.SetString("flashMessage", "");

            // get All Maintenance
            Dictionary<string, Dictionary<string, string>> allMaintenance = _maintenance.getAllMaintenance();
            if (allMaintenance != null)
            {
                foreach(var i in allMaintenance)
                {
                    ViewBag.aMaintenance = i.Value;
                    break;
                }

                ViewBag.allMaintenance = allMaintenance;

                // get guestRoom details to find out the floor of guestRooms
                Dictionary<int, Dictionary<string, string>> allGuestRooms = _guestRoom.getAllGuestRoomDetail();
                ViewBag.allGuestRooms = allGuestRooms;

                // get publicArea details to find out the floor of publicArea
                Dictionary<string, Dictionary<string, string>> allPublicAreas = _publicArea.getAllPublicAreaDetail();
                ViewBag.allPublicAreas = allPublicAreas;

                // get all possible location
                List<string> locations = new List<string>();
                foreach (var key in allGuestRooms.Keys)
                {
                    locations.Add(key.ToString());
                }

                foreach (var key in allPublicAreas.Keys)
                {
                    locations.Add(key.ToString());
                }
                //convert to array
                string[] arrLocation = locations.ToArray();
                //assign to viewbag
                ViewBag.locations = arrLocation;

                Console.WriteLine("all Maintenance fetched");
            }
            else
            {
                Console.WriteLine("Error fetching all Maintenance");
            }
            return View();
        }

        /// <summary>
        /// this function is called when user clicks on the link in location 
        /// cell of the row they want to edit/view.
        /// UI displays a popup modal, thus no view is return.
        /// </summary>
        /// <param name="faultId">pass in according to which 
        /// row the user selects</param>
        /// <returns>Json format of a row of record details for the UI to fetch</returns>
        public async Task<JsonResult> getMaintenance(int faultId)
        {
            // a function to return a single maintenance
            Dictionary<string, string> aMaintenance = _maintenance.getMaintenance(faultId);
            if (aMaintenance != null)
            {
                ViewBag.aMaintenance = aMaintenance;
                Console.WriteLine($"Maintenance ID of {faultId} fetched");
            }
            else
            {
                Console.WriteLine($"Error fetching Maintenance ID {faultId}");
            }
            return Json(aMaintenance);
        }

        /// <summary>
        /// this function is called when user clicks on the link in location 
        /// filters to show a list of maintenance request based on location selected
        /// </summary>
        /// <param name="faultLocation">passed in according to user selection 
        /// of location filter</param>
        /// <returns>Json format of all records details for the UI to fetch</returns>
        public async Task<JsonResult> getLocationMaintenance(string faultLocation)
        {
            //get Maintenance by Location
            Dictionary<string, Dictionary<string, string>> locationMaintenance = _maintenance.getLocationMaintenance(faultLocation);
            if (locationMaintenance != null)
            {
                ViewBag.allMaintenance = locationMaintenance;
                Console.WriteLine($"all Maintenance by location {faultLocation} fetched");
            }
            else
            {
                Console.WriteLine($"Error fetching Maintenance by location {faultLocation}");
            }
            return Json(locationMaintenance);
        }

        /// <summary>
        /// this function is called when user clicks on create request on
        /// the modal popup. 
        /// it does a server-side validation of the free input field, location.
        /// </summary>
        /// <param name="form">takes in a dictionary. Key is the 
        /// name attribute of the html form input</param>
        /// <returns>RedirectToAction of the maintenance page</returns>
        [HttpPost]
        public IActionResult createFaultyItem(IFormCollection form)
        {
            // add new Maintenance
            string faultLocation = form["requestLocation"];
            string faultDescription = form["requestDescription"];
            string faultPriority = form["requestPriority"];

            //server side validation
            bool isValidLocation = false;

            // get all possible location
            Dictionary<int, Dictionary<string, string>> allGuestRooms = _guestRoom.getAllGuestRoomDetail();
            Dictionary<string, Dictionary<string, string>> allPublicAreas = _publicArea.getAllPublicAreaDetail();

            List<string> locations = new List<string>();
            foreach (var key in allGuestRooms.Keys)
            {
                locations.Add(key.ToString());
            }

            foreach (var key in allPublicAreas.Keys)
            {
                locations.Add(key.ToString());
            }

            foreach(var loc in locations)
            {
                if(loc == faultLocation)
                {
                    // exact match in location
                    isValidLocation = true;
                    break;
                }
            }

            //valid location
            if(isValidLocation)
            {
                //determine if guestRoom or publicArea
                var roomNumber = 0;
                var isGuestRoom = false;
                try
                {
                    roomNumber = int.Parse(faultLocation);
                    isGuestRoom = true;
                }
                catch { }

                if (isGuestRoom)
                {
                    // update room status to out of order
                    var result = _guestRoom.doAction(roomNumber, "Out of Order");
                    Console.WriteLine($"Guest Room update to Out of Order is: {result}");
                }
                else
                {
                    // determine priority
                    switch (faultPriority)
                    {
                        case "Low":
                        case "Medium":
                            break;
                        case "High":
                            // update public area status to out of order
                            var result = _publicArea.doAction(faultLocation, "Out of Order");
                            Console.WriteLine($"Public Area update to Out of Order is: {result}");
                            break;
                    }
                }

                _maintenance.createFaultyItem(faultLocation, faultDescription, faultPriority);

                // set flashMessage
                string message = "Saved Successfully";
                HttpContext.Session.SetString("flashMessage", message);

                // refresh page
                return RedirectToAction(nameof(Maintenance));
            }
            else
            {
                // set flashMessage
                string message = "Error: Invalid location was enter. No Maintenance request was created.";
                HttpContext.Session.SetString("flashMessage", message);

                // refresh page
                return RedirectToAction(nameof(Maintenance));
            }
        }

        /// <summary>
        /// this function is called when user clicks on Update Request of the 
        /// modal popup when users update the maintenance request.
        /// </summary>
        /// <param name="form">takes in a dictionary. Key is the 
        /// name attribute of the html form input</param>
        /// <returns>RedirectToAction of the maintenance page</returns>
        [HttpPost]
        public IActionResult updateMaintenance(IFormCollection form)
        {
            // update Maintenance
            int faultId = int.Parse(form["updateFaultId"]);
            string faultState = form["updateStatus"];
            string faultDescription = form["updateDescription"];
            /*string faultPriority = form["updatePriority"];*/
            string faultLocation = form["updateLocation"];

            //determine if guestRoom or publicArea
            var roomNumber = 0;
            var isGuestRoom = false;
            try
            {
                roomNumber = int.Parse(faultLocation);
                isGuestRoom = true;
            }
            catch { }

            //set successful message
            string message = "";

            //update area status accordingly to request state
            switch (faultState)
            {
                case "Open":
                    message = "Updated Successfully";
                    break;
                case "Closed":
                    message = "Request closed";
                    if (isGuestRoom)
                    {
                        // update room status to Dirty
                        var result = _guestRoom.doAction(roomNumber, "Dirty");
                        Console.WriteLine($"Guest Room update to Dirty is: {result}");
                    }
                    else
                    {
                        // update public area status to Dirty
                        var result = _publicArea.doAction(faultLocation, "Dirty");
                        Console.WriteLine($"Public Area update to Dirty is: {result}");
                    }
                    break;
                case "Cancelled":
                    message = "Request cancelled successfully";
                    break;
            }

            _maintenance.updateMaintenance(faultId, faultState, faultDescription);

            // set flashMessage
            HttpContext.Session.SetString("flashMessage", message);

            //refresh page
            return RedirectToAction(nameof(Maintenance));
        }

        /// <summary>
        /// this function is called when user clicks on the Cancel button.
        /// </summary>
        /// <returns>RedirectToAction of the maintenance page</returns>
        [HttpPost]
        public IActionResult cancelMaintenance(int faultId, string faultLocation)
        {
            //determine if guestRoom or publicArea
            var roomNumber = 0;
            var isGuestRoom = false;
            try
            {
                roomNumber = int.Parse(faultLocation);
                isGuestRoom = true;
            }
            catch { }

            if (isGuestRoom)
            {
                // update room status to Dirty
                var result = _guestRoom.doAction(roomNumber, "Dirty");
                Console.WriteLine($"Guest Room update to Dirty is: {result}");
            }
            else
            {
                // update public area status to Dirty
                var result = _publicArea.doAction(faultLocation, "Dirty");
                Console.WriteLine($"Public Area update to Dirty is: {result}");
            }

            _maintenance.updateMaintenance(faultId, "Cancelled", default);

            // set flashMessage
            string message = "Request cancelled successfully";
            HttpContext.Session.SetString("flashMessage", message);

            //refresh page
            return RedirectToAction(nameof(Maintenance));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
