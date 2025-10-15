using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ICT2106Module3.Models;
using ICT2106Module3.ViewModels;
using ICT2106Module3.Components;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using ICT2106Module3.DataSource;
using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.Components.BarFridge;
using ICT2106Module3.Components.Requests;
using ICT2106Module3.Components.Count;
using ICT2106Module3.Components.Payment;
using ICT2106Module3.DataSource.RequestMapper;
using ICT2106Module3.Components.Scheduler;

namespace ICT2106Module3.Controllers
{
    public class GuestRoomController : Controller
    {
        private readonly ILogger<GuestRoomController> _logger;
        private readonly IGuestRoom _guestRoomControl;
        private readonly ICount _count;
        private readonly IBarFridge bf;
        private readonly IScheduler _scheduler;

        public GuestRoomController(ILogger<GuestRoomController> logger, IGuestRoom guestRoomControl, IBarFridge barFridge, IScheduler scheduler)
        {
            _logger = logger;
            _guestRoomControl = guestRoomControl;
            _count = (ICount)guestRoomControl;
            bf = barFridge;
            _scheduler = scheduler;
            //scheduler.schedule(new List<int>());
            //scheduler.schedule(new List<string>());
        }

        [HttpGet]
        public IActionResult GuestRoomList(string guest_room_name = null) // main index page 
        {
            Dictionary<int, Dictionary<string, string>> guestRoomDetails;
            GuestRoomResults viewall;
            ViewBag.name = HttpContext.Session.GetString("staffname");
            Console.WriteLine("Total Number: " + _count.retrieveTotalRoomCount());
            Console.WriteLine("Number of Dirty: " + _count.countCleaningStatus("Dirty"));
            Console.WriteLine("Number of Cleaned: " + _count.countCleaningStatus("Cleaned"));
            Console.WriteLine("Number of Cleaning: " + _count.countCleaningStatus("Cleaning"));

            //If the page is first loaded, display all the guest rooms
            viewall = new GuestRoomResults();
            viewall.Floor = Floors();
            viewall.Status = Status();
            viewall.guestRoomList = new List<GuestRoomViewModel>();
            viewall.drinksList = new List<BarFridgeViewModel>();

            // List<BarFridgeViewModel> drinksList = new List<BarFridgeViewModel>();
            //  ViewBag.Message = "HERE IN MAIN";// still fixing not working 

            Dictionary<string, Dictionary<string, string>> dicDrink = bf.barfridgeList();
            int count = 0;
            foreach (var item in dicDrink)
            {
                count++;
                viewall.drinksList.Add(new BarFridgeViewModel(count, item.Value["Drink Name"], item.Value["Drink Description"], item.Value["Drink Price"], 1, "0.00"));
                Console.WriteLine(item.Value["Drink Name"] + item.Value["Drink Description"] + item.Value["Drink Price"]);
            }
            if (string.IsNullOrEmpty(guest_room_name)) {
                //IGuestRoom guestRoomControl = new GuestRoomControl(_guestRoomGateway);
                guestRoomDetails = _guestRoomControl.getAllGuestRoomDetail();
               
                
                /*viewall.drinksList.Add(new BarFridgeViewModel(1, "Coke", "Coke is a popular drink", "8.00", 1, "0.00"));
                viewall.drinksList.Add(new BarFridgeViewModel(2, "Sprite", "Sprite is a fizzy lemon drink", "8.50", 1, "0.00"));
                viewall.drinksList.Add(new BarFridgeViewModel(3, "Soju", "Drink that gets you drunk", "19.90", 1, "0.00"));
                viewall.drinksList.Add(new BarFridgeViewModel(4, "Heineken", "Expensive beer, don't buy it!", "14.50", 1,"0.00"));*/
                // trying to show value from the console for drinks 
                for (var i = 0; i < viewall.drinksList.Count; i++) {
              //    Console.WriteLine(viewall.drinksList[i].drink_ID + "  mainname " + viewall.drinksList[i].drink_name);
                }
                foreach (var item in guestRoomDetails)
                {
                    //ConsumedDrinks consumedDrinks = new ConsumedDrinks(int.Parse(item.Value["guest_room_name"]), drinksList);
                    viewall.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
                    // viewall.drinksList.Add(new BarFridgeViewModel(consumedDrinks));
                }
                return View(viewall);
            } else {
                //If the guest room name has been queried from search bar

                //IGuestRoom guestRoomControl = new GuestRoomControl(_guestRoomGateway);
                guestRoomDetails = _guestRoomControl.getAllGuestRoomDetail();
                
                viewall.Floor = Floors();
                viewall.Status = Status();
                viewall.guestRoomList = new List<GuestRoomViewModel>();

                // List<BarFridgeViewModel> drinksList = new List<BarFridgeViewModel>();
                //  ViewBag.Message = "HERE IN MAIN";// still fixing not working 

                foreach (var item in guestRoomDetails)
                {
                    if (guest_room_name == item.Value["guest_room_name"])
                    {

                        viewall.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
                    }
                    if (string.IsNullOrEmpty(guest_room_name))
                    {
                        viewall.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
                    }

                }
                return View(viewall);
            }
        }

        [HttpPost] //Run the Filter function based from the dropdown boxes selections
        public IActionResult GuestRoomList(GuestRoomResults dropdown)
        {
            ViewBag.name = HttpContext.Session.GetString("staffname");
            dropdown.drinksList = new List<BarFridgeViewModel>();
            // List<Drink> drinksList = new List<Drink>();
            List<BarFridgeViewModel> drinksList = new List<BarFridgeViewModel>();
            Dictionary<string, Dictionary<string, string>> dicDrink = bf.barfridgeList();
            int count = 0;
            foreach (var item in dicDrink)
            {
                dropdown.drinksList.Add(new BarFridgeViewModel(count, item.Value["Drink Name"], item.Value["Drink Description"], item.Value["Drink Price"], 1, "0.00"));
                Console.WriteLine(item.Value["Drink Name"], item.Value["Drink Description"] +"NEED DE MAMA DRINK ");
                count++;
            }
          //  dropdown.drinksList.Add(new BarFridgeViewModel(1, "Coke", "Coke is a popular drink", 8.00, 0, 0.00));
          //  dropdown.drinksList.Add(new BarFridgeViewModel(2, "Sprite", "Sprite is a fizzy lemon drink", 8.00, 0, 0.00));
          //  dropdown.drinksList.Add(new BarFridgeViewModel(3, "Soju", "Drink that gets you drunk", 19.90, 0, 0.00));
            //dropdown.drinksList.Add(new BarFridgeViewModel(4, "Heineken", "Expensive beer, don't buy it!", 14.50, 0, 0.00));
            //  trying to show value from the console for  drinks 
            for (var i = 0; i < dropdown.drinksList.Count; i++) {
             //   Console.WriteLine(dropdown.drinksList[i].drink_ID+ " name " + dropdown.drinksList[i].drink_name);
            }
            //IGuestRoom guestRoomControl = new GuestRoomControl(_guestRoomGateway);
            Dictionary<int, Dictionary<string, string>> guestRoomDetails = _guestRoomControl.getAllGuestRoomDetail();
            dropdown.Floor = Floors();
            dropdown.Status = Status();
            dropdown.guestRoomList = new List<GuestRoomViewModel>();

            var selectedFloor = dropdown.Floor.Find(p => p.Value == dropdown.floor_id.ToString());

            var selectedStatus = dropdown.Status.Find(s => s.Value == dropdown.status_id.ToString());

            //select for floor/status

            if (selectedStatus != null || (selectedFloor != null))
            {
                selectedFloor.Selected = true;
                selectedStatus.Selected = true;

                foreach (var item in guestRoomDetails)
                {
                    if (item.Value["guest_room_floor"] == selectedFloor.Value.ToString() && item.Value["guest_room_status"] == selectedStatus.Text.ToString())
                    {
                        //   ViewBag.Message += "\\my select room: " + item.Value["public_area_id"];
                        dropdown.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
                    }
                    else if ("Floors" == selectedFloor.Text.ToString() && item.Value["guest_room_status"] == selectedStatus.Text.ToString())
                    {
                        dropdown.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
                    }
                    else if (item.Value["guest_room_floor"] == selectedFloor.Value.ToString() && "Status" == selectedStatus.Text.ToString())
                    {
                        dropdown.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
                    }
                }
            }
            return View(dropdown);
        }

        [HttpPost] //Update Cleaning Status
        //[Route("GuestRoom/GuestRoomList/GuestRoomUpdate")]
        public IActionResult GuestRoomUpdate(IFormCollection form, GuestRoomResults viewall)
        {
            ViewBag.name = HttpContext.Session.GetString("staffname");
            //Value to take in the status 
            string guestRoom = form["guestRoom"];
            string oldCleaningStatus = form["oldCleaningStatus"]; //Old Cleaning Status
            string newCleaningStatus = form["cleaningStatus"]; //New Cleaning Status


            //IGuestRoom guestRoomControl = new GuestRoomControl(_guestRoomGateway);
            viewall.Floor = Floors(); //Retrieve from drop down floor
            viewall.Status = Status(); //Retrieve from drop down status 
            viewall.guestRoomList = new List<GuestRoomViewModel>();
            ViewBag.Message = "name: " + guestRoom; // show info of what i take in to update 
            ViewBag.Message += "\\nStatus update: " + newCleaningStatus;
          
            List<BarFridgeViewModel> drinksList = new List<BarFridgeViewModel>();
            Dictionary<string, Dictionary<string, string>>  dicDrink = bf.barfridgeList();
            int count = 0;
            foreach (var item in dicDrink)
            {
                drinksList.Add(new BarFridgeViewModel(count, item.Value["Drink Name"],  item.Value["Drink Description"], item.Value["Drink Price"], 1, "0.00"));
                count++;
            }
            /*drinksList.Add(new BarFridgeViewModel(1, "Coke", "Coke is a popular drink", "8.00", 1, "0.00"));
            drinksList.Add(new BarFridgeViewModel(2, "Sprite", "Sprite is a fizzy lemon drink", "8.50", 1, "0.00"));
            drinksList.Add(new BarFridgeViewModel(3, "Soju", "Drink that gets you drunk", "19.90", 1, "0.00"));
            drinksList.Add(new BarFridgeViewModel(4, "Heineken", "Expensive beer, don't buy it!", "14.50", 1, "0.00"));
            */
            viewall.drinksList = drinksList;
            Dictionary<string, int> bfDetails = new Dictionary<string, int>();
            for (var i = 0; i < viewall.drinksList.Count; i++)
            {
                string newDrinkName = form["drinksName_" + drinksList[i].drink_ID];
                string newQuantity = form["quantity_" + drinksList[i].drink_ID + guestRoom];
                //string[] quatity = newQuantity.Split(',');
                if (newQuantity != null)
                {
                    Console.WriteLine("my new drink " + newDrinkName + " new quantity " + newQuantity + " this guest room" + guestRoom);// here to check 
                    bfDetails.Add(newDrinkName, int.Parse(newQuantity));// this is taking all the drink list 
                }
            }

            //Brandon, please call done
            bf.sendConsumeDrink(bfDetails, int.Parse(guestRoom));

            if (_guestRoomControl.doAction(int.Parse(guestRoom), newCleaningStatus) == false)
            {
                //Display error message if cleaning state transition fails
                ViewBag.Message = "Error, failed to transition from " + oldCleaningStatus + " to " + newCleaningStatus + ", please try again!";
            } else {
                List<int> guestRoomList = new List<int>();
                guestRoomList.Add(int.Parse(guestRoom));
                //_scheduler.balanceWorkload(guestRoomList);
            }
            Dictionary<int, Dictionary<string, string>> guestRoomDetails = _guestRoomControl.getAllGuestRoomDetail();
            foreach (var item in guestRoomDetails)
            {
                //Get cards to display with updated status (if there is)
                viewall.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
            }
            return View(viewall);
        }

        //GuestRoomUpdate for a particular guest room
        public IActionResult GuestRoomUpdate(string guest_room_name)
        {
            //IGuestRoom guestRoomControl = new GuestRoomControl(_guestRoomGateway);
            Dictionary<int, Dictionary<string, string>> guestRoomDetails = _guestRoomControl.getAllGuestRoomDetail();
            GuestRoomResults viewall = new GuestRoomResults();
            viewall.Floor = Floors();
            viewall.Status = Status();
            viewall.guestRoomList = new List<GuestRoomViewModel>();
            viewall.drinksList = new List<BarFridgeViewModel>();

            // List<BarFridgeViewModel> drinksList = new List<BarFridgeViewModel>();
            //  ViewBag.Message = "HERE IN MAIN";// still fixing not working 
            List<BarFridgeViewModel> drinksList = new List<BarFridgeViewModel>();

            Dictionary<string, Dictionary<string, string>> dicDrink = bf.barfridgeList();
            int count = 0;
            foreach (var item in dicDrink)
            {
                count++;
                viewall.drinksList.Add(new BarFridgeViewModel(count, item.Value["Drink Name"], item.Value["Drink Description"], item.Value["Drink Price"], 1, "0.00"));
                Console.WriteLine(item.Value["Drink Name"] + item.Value["Drink Description"] + item.Value["Drink Price"]);
            }
            //UPDATE
     
   
           // bf.sendConsumeDrink(bfDetails, int.Parse(guestRoom));
            foreach (var item in guestRoomDetails)
            {
                if (guest_room_name == item.Value["guest_room_name"])
                {

                    viewall.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
                }
                if (string.IsNullOrEmpty(guest_room_name))
                {
                    viewall.guestRoomList.Add(new GuestRoomViewModel(int.Parse(item.Value["guest_room_id"]), int.Parse(item.Value["guest_room_name"]), item.Value["guest_room_status"], int.Parse(item.Value["guest_room_floor"])));
                }

            }
            return View(viewall);
        }

        private static List<SelectListItem> Floors()
        {
            List<SelectListItem> floor = new List<SelectListItem>();
            for (int i = 0; i <= 6; i++)
            {
                if (i == 0)
                {
                    floor.Add(new SelectListItem { Text = "Floors", Value = i.ToString(), });
                }
                else
                {
                    floor.Add(new SelectListItem { Text = "Level " + i, Value = i.ToString(), });
                }

            }

            return floor;
        }
        private static List<SelectListItem> Status()
        {
            List<SelectListItem> status = new List<SelectListItem>();

            string[] status_val = { "Status", "Dirty", "Cleaning", "Cleaned", "Out of Order" };
            for (int i = 0; i < status_val.Length; i++)
            {
                status.Add(new SelectListItem { Text = status_val[i].ToString(), Value = i.ToString(), });
            }

            return status;
        }
    }
}
