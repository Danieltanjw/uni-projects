using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ICT2106Module3.Models;
using ICT2106Module3.ViewModels;
using ICT2106Module3.Components;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using ICT2106Module3.DataSource;
using ICT2106Module3.DataSource.PublicAreaGateway;
using ICT2106Module3.Components.PublicAreas;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.Components.Count;
using ICT2106Module3.Components.Scheduler;

namespace ICT2106Module3.Controllers
{
    public class PublicAreaController : Controller
    {
        private readonly ILogger<PublicAreaController> _logger;
        private readonly IPublicArea _publicAreaControl;
        private readonly ICount _count;
        private readonly IScheduler _scheduler;

        public PublicAreaController(ILogger<PublicAreaController> logger, IPublicArea publicAreaControl, IScheduler scheduler)
        {
            _logger = logger;
            _publicAreaControl = publicAreaControl;
            _count = (ICount) publicAreaControl;
            _scheduler = scheduler;
        }
       
       [HttpGet]
        public IActionResult PublicAreaList(string public_area_name = null) // main index page 
        {
            Dictionary<string, Dictionary<string, string>> publicAreaDetails;
            PublicAreaResults viewall;
            ViewBag.name = HttpContext.Session.GetString("staffname");
            Console.WriteLine("Total Number: " + _count.retrieveTotalRoomCount());
            Console.WriteLine("Number of Dirty: " + _count.countCleaningStatus("Dirty"));
            Console.WriteLine("Number of Cleaned: " + _count.countCleaningStatus("Cleaned"));
            Console.WriteLine("Number of Cleaning: " + _count.countCleaningStatus("Cleaning"));

            //If the page is first loaded, display all the public areas
            if (string.IsNullOrEmpty(public_area_name)) {
                //IPublicArea publicAreaControl = new PublicAreaControl(_publicAreaGateway);
                publicAreaDetails = _publicAreaControl.getAllPublicAreaDetail();
                viewall = new PublicAreaResults();
                viewall.Floor = Floors();
                viewall.Status = Status();
                viewall.publicAreaList = new List<PublicAreaViewModel>();
                
                foreach (var item in publicAreaDetails)
                {
                    viewall.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                }
                return View(viewall);
            } else {
                 //If the public area name has been queried from search bar
                foreach (var item in _publicAreaControl.getAllFacilityResults())
                {
                    foreach (var it in item.Value)
                    {
                        Console.WriteLine(it.Key);
                    }
                }
                
                //IPublicArea publicAreaControl = new PublicAreaControl(_publicAreaGateway);
                publicAreaDetails = _publicAreaControl.getAllPublicAreaDetail();
                viewall = new PublicAreaResults();
                viewall.Floor = Floors();
                viewall.Status = Status();
                viewall.publicAreaList = new List<PublicAreaViewModel>();

                foreach (var item in publicAreaDetails)
                {
                    if (public_area_name.ToLower() == item.Value["public_area_name"].ToLower())
                    {

                        viewall.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                    }
                    if (string.IsNullOrEmpty(public_area_name))
                    {
                        viewall.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                    }
                }
                return View(viewall);
            }
        }
        [HttpPost] // Filter
        // [Route("PublicArea/PublicAreaList/")]
        public IActionResult PublicAreaList(PublicAreaResults dropdown)// for dropdown 
        {
            ViewBag.name = HttpContext.Session.GetString("staffname");

            //IPublicArea publicAreaControl = new PublicAreaControl(_publicAreaGateway);
            Dictionary<string, Dictionary<string, string>> publicAreaDetails = _publicAreaControl.getAllPublicAreaDetail();
            dropdown.Floor = Floors();
            dropdown.Status = Status();
            dropdown.publicAreaList = new List<PublicAreaViewModel>();
          
            var selectedFloor = dropdown.Floor.Find(p => p.Value == dropdown.floor_id.ToString());
      
            var selectedStatus = dropdown.Status.Find(s => s.Value == dropdown.status_id.ToString());
  
            //select for floor/status

            if (selectedStatus != null || (selectedFloor != null))
            {         
                selectedFloor.Selected = true;
                selectedStatus.Selected = true;

                foreach (var item in publicAreaDetails)
                {
                    if (item.Value["public_area_floor"] == selectedFloor.Value.ToString() && item.Value["public_area_status"] == selectedStatus.Text.ToString())
                    {
                     //   ViewBag.Message += "\\my select room: " + item.Value["public_area_id"];
                        dropdown.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                    }
                    else if ("Floors" == selectedFloor.Text.ToString() && item.Value["public_area_status"] == selectedStatus.Text.ToString())
                    {
                        dropdown.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                    }
                    else if (item.Value["public_area_floor"] == selectedFloor.Value.ToString() && "Status" == selectedStatus.Text.ToString())
                    {
                        dropdown.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                    } /*else {
                        dropdown.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                    }*/
                }
            }
            return View(dropdown);
        }
        [HttpPost] //Update status
        //[Route("PublicArea/PublicAreaList/PublicAreaUpdate")]
        public IActionResult PublicAreaUpdate(IFormCollection form, PublicAreaResults viewall) {
            ViewBag.name = HttpContext.Session.GetString("staffname");

            //Value to take in the status 
            string public_area_name = form["publicArea"];
            string oldCleaningStatus = form["oldCleaningStatus"]; //Old Cleaning Status
            string newCleaningStatus = form["cleaningStatus"]; //New Cleaning Status
            //IPublicArea publicAreaControl = new PublicAreaControl(_publicAreaGateway);
            viewall.Floor = Floors(); //Retrieve from drop down floor
            viewall.Status = Status(); //Retrieve from drop down status
            viewall.publicAreaList = new List<PublicAreaViewModel>();
            ViewBag.Message = "name: " + public_area_name; // show info of what i take in to update 
            ViewBag.Message += "\\nStatus update: " + newCleaningStatus;


            if (_publicAreaControl.doAction(public_area_name, newCleaningStatus) == false)
            {
                //Display error message if cleaning state transition fails
                ViewBag.Message = "Error, failed to transition from " + oldCleaningStatus + " to " + newCleaningStatus + ", please try again!";
            } else {
                List<string> publicAreaList = new List<string>();
                publicAreaList.Add(public_area_name);
                //_scheduler.balanceWorkload(publicAreaList);
            }
            Dictionary<string, Dictionary<string, string>> publicAreaDetails = _publicAreaControl.getAllPublicAreaDetail();
            foreach (var item in publicAreaDetails)
            {
                //Get cards to display with updated status (if there is)
                viewall.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
            }
            return View(viewall);
        }
        public IActionResult PublicAreaUpdate(string public_area_name)
        {
            ViewBag.name = HttpContext.Session.GetString("staffname");

            //IPublicArea publicAreaControl = new PublicAreaControl(_publicAreaGateway);
            Dictionary<string, Dictionary<string, string>> publicAreaDetails = _publicAreaControl.getAllPublicAreaDetail();
            PublicAreaResults viewall = new PublicAreaResults();
            viewall.Floor = Floors();
            viewall.Status = Status();
            viewall.publicAreaList = new List<PublicAreaViewModel>();

            foreach (var item in publicAreaDetails)
            {
                if (public_area_name.ToLower()  == item.Value["public_area_name"].ToLower() )
                {

                    viewall.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                }
                if (string.IsNullOrEmpty(public_area_name))
                {
                    viewall.publicAreaList.Add(new PublicAreaViewModel(int.Parse(item.Value["public_area_id"]), item.Value["public_area_name"], item.Value["public_area_status"], int.Parse(item.Value["public_area_floor"])));
                }

            }
            return View(viewall);
        }
        private static List<SelectListItem> Floors()
        {
            List<SelectListItem> floor = new List<SelectListItem>();
            for (int i = 0; i <=6; i++)
            {
                if (i == 0)
                {
                    floor.Add(new SelectListItem { Text = "Floors", Value = i.ToString(), });
                }
                else {
                    floor.Add(new SelectListItem { Text = "Level " + i, Value = i.ToString(), });
                }
              
            }

            return floor;
        }
        private static List<SelectListItem> Status()
        {
            List<SelectListItem> status = new List<SelectListItem>();
        
            string[] status_val = { "Status", "Dirty", "Cleaning", "Cleaned", "Out of Order" };
            for (int i = 0; i <status_val.Length; i++)
            {
                status.Add(new SelectListItem { Text = status_val[i].ToString(), Value = i.ToString(), });
            }

            return status;
        }
    }

}
