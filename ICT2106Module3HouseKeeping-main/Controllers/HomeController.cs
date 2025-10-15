using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ICT2106Module3.Models;
using Microsoft.AspNetCore.Http;
using ICT2106Module3.Components.Authenticate;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.Components.PublicAreas;
using ICT2106Module3.Components.Scheduler;
using ICT2106Module3.Components.StaffManagement;
using ICT2106Module3.Components.Count;
using ICT2106Module3.DataSource;

namespace ICT2106Module3.Controllers
{
    /* HomeController
    * Uses authenticate component to help user to login to view their different views
    * Login and homepage mainly
    * Done by Yue Heng
    */
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAuthenticate _authenticate;
        private readonly IStaffManagement _staffManagement;


        private readonly IGuestRoom _guestRoom;
        private readonly IPublicArea _publicArea;
        private readonly ICount _guestRoomCount;
        private readonly ICount _publicAreaCount;
        private readonly IScheduler _scheduler;

        // Instantiate random number generator. 
        private readonly Random _random;
        private readonly string DIRTY = "Dirty";
        // private readonly IStaffScheduleMapper _staffScheduleMapper;
        // private readonly IStaffShiftGateway _staffshiftgateway;


        public HomeController(ILogger<HomeController> logger, IAuthenticate authenticate,
            IStaffManagement staffManagement, IStaffScheduleMapper staffScheduleMapper, IStaffShiftGateway staffShiftGateway, IGuestRoom guestRoomControl, IPublicArea publicAreaControl, IScheduler scheduler)
        {
            _logger = logger;
            _authenticate = authenticate;
            _staffManagement = staffManagement;
            _scheduler = scheduler;
            _guestRoom = guestRoomControl;
            _publicArea = publicAreaControl;
            _random = new Random();
            _guestRoomCount = (ICount) _guestRoom;
            _publicAreaCount = (ICount) _publicArea;


            // _staffScheduleMapper = staffScheduleMapper;
            // _staffshiftgateway = staffShiftGateway;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("staffid") != null)
            {
                //Example of how to call session
                var id = HttpContext.Session.GetInt32("staffid");
                var role = HttpContext.Session.GetString("staffrole");

                string name = _staffManagement.retrieveStaffName((int)id);
                HttpContext.Session.SetString("staffname", name);
                ViewBag.name = name;
                return View();
            }
            else
            {
                return RedirectToAction("login");
            }
        }
        public IActionResult login()
        {
            // var xd = _staffScheduleMapper.findall(new DateTime(1997, 03, 02));
            // var xd2 = _staffshiftgateway.find(new DateTime(1997, 03, 02),"morning");

            // Console.WriteLine(xd2.retreiveStaffonDuty("housemen")[0]);
            // Console.WriteLine(xd[0].assignment_list[0].retrieveAreaName());
            // Console.WriteLine(xd[0].schedule_id);

            // Call "simulated" daily cleaning here for all public areas to turn dirty, will be called once / day
            Dictionary<string, Dictionary<string, string>> retrievePublicAreas = _publicArea.getAllPublicAreaDetail();

            //This will be all the list of public areas that will be used for daily cleaning
            List<string> publicAreaList = new List<string>();
            _scheduler.schedule(publicAreaList);
            for (int i = 0; i < _publicAreaCount.retrieveTotalRoomCount(); i++) {
                //Retrieve old cleaning status
                string oldCleaningStatus = retrievePublicAreas.ElementAt(i).Value["public_area_status"];
                if (_publicArea.doAction(retrievePublicAreas.ElementAt(i).Key,  DIRTY) == false) {
                    //Display error message if cleaning state transition fails
                    ViewBag.Message = "Error, failed to transition from " + oldCleaningStatus + " to " +  DIRTY + ", please try again!";
                } else {
                    publicAreaList.Add(retrievePublicAreas.ElementAt(i).Key);
                }
            }
           

            // Call "simulated" daily cleaning here for 30 guest rooms to turn dirty, will be called once / day
            Dictionary<int, Dictionary<string, string>> retrieveGuestRooms = _guestRoom.getAllGuestRoomDetail();
            List<int> randomGuestRoomIndexes = new List<int>();
            List<int> guestRoomList = new List<int>();
            _scheduler.schedule(guestRoomList);
            //Update 30 RANDOM guest rooms at once only
            int roomQuantity = 0;
            while (roomQuantity < 30)
            {
                int getRandomNum = randomNumber(0, _guestRoomCount.retrieveTotalRoomCount());
                //Ensures distinct Indexes will be inputted
                if (!randomGuestRoomIndexes.Contains(getRandomNum))
                {
                    randomGuestRoomIndexes.Add(getRandomNum);
                    roomQuantity++;
                }
            }

            for (int k = 0; k < 30; k++) {
                //Retrieve old cleaning status
                Console.WriteLine("Random Room ID: " + retrieveGuestRooms.ElementAt(randomGuestRoomIndexes[k]).Key);
                string oldCleaningStatus = retrieveGuestRooms.ElementAt(randomGuestRoomIndexes[k]).Value["guest_room_status"];
                if (_guestRoom.doAction(retrieveGuestRooms.ElementAt(randomGuestRoomIndexes[k]).Key, DIRTY) == false) {
                    //Display error message if cleaning state transition fails
                    ViewBag.Message = "Error, failed to transition from " + oldCleaningStatus + " to " +  DIRTY + ", please try again!";
                } else {
                    guestRoomList.Add(retrieveGuestRooms.ElementAt(randomGuestRoomIndexes[k]).Key);
                }
            }
            
            
            return View();
        }
        public IActionResult logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("login");
        }
        public IActionResult authenticate(IFormCollection form)
        {
            string username = form["username"];
            string password = form["password"];
            var staff = _authenticate.authenticateLogin(username, password);
            if (staff != null)
            {
                HttpContext.Session.SetInt32("staffid", Int32.Parse(staff.retrieveStaffDetails("staff_id")));
                HttpContext.Session.SetString("staffrole", staff.retrieveStaffDetails("staff_role"));
            }
            else
            {
                return RedirectToAction("login");
            }
           
            return RedirectToAction("Index");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Generates a random number within a range.      
        public int randomNumber(int min, int max)  
        {  
            return _random.Next(min, max);  
        } 
    }
}
