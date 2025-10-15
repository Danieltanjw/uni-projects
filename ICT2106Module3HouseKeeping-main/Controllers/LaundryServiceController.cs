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
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace ICT2106Module3.Controllers
{
    public class LaundryServiceController : Controller
    {        
        private readonly ILogger<HomeController> _logger;
        private readonly ILaundryService _laundryService;
        private readonly IPricedItem _pricedItem;

        public LaundryServiceController(ILogger<HomeController> logger, ILaundryService laundryService, IPricedItem pricedItem)
        {
            _logger = logger;
            _laundryService = laundryService;
            _pricedItem = pricedItem;
        }

        public IActionResult LaundryService()
        {
            Dictionary<string,Dictionary<string,string>> allLaundryServices = _laundryService.getAllLaundryRequest();
            List<ItemsForRequest> laundryItemsPrice = _pricedItem.getAllProductDetailsByType("Laundry");
            if(allLaundryServices != null && laundryItemsPrice != null)
            {
                ViewBag.allLaundryServices = allLaundryServices;
                ViewBag.allLaundryItemPrice = laundryItemsPrice;
                Console.WriteLine("all Laundry found");
            }
            else
            {
                Console.WriteLine("Error getting laundry service");
            }
            return View();
        }

        public async Task<JsonResult> getRoomLaundryRequest(int requestId)
        {
            Dictionary<string,string> laundryService = _laundryService.getRoomLaundryRequest(requestId);

            if (laundryService != null)
            {
                ViewBag.laundryService = laundryService;
            }
            else
            {
                Console.WriteLine("Error Retrieving");
            }
            return Json(laundryService);
        }

        [HttpPost]
        public IActionResult createLaundryRequest(IFormCollection form)
        {
            string roomstring = Regex.Replace(form["roomnum"], @"(\s+|@|&|'|\(|\)|<|>|#|,)", "");
            //int roomId, int guestId, bool sameDay , List<string> laundryItems, double laundryPrice
            int roomid = int.Parse(roomstring);
            int guestid = int.Parse(form["guestname"].ToString());
            bool sameDay = bool.Parse(form["sameday"].ToString());

            Dictionary<string, int> laundryitems = new Dictionary<string, int>();
            laundryitems = form["laundryitems"].ToString().Replace("{","").Replace("}", "").Replace("\"", "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split(':'))
                .ToDictionary(split => split[0], split => int.Parse(split[1]));

            double laundryPrice = double.Parse(form["billprice"].ToString());

            _laundryService.createLaundryRequest(roomid, guestid, sameDay, laundryitems, laundryPrice);
            Console.WriteLine("roomid: {0} guestid: {1}", roomstring, form["guestname"]);
            //Console.WriteLine("sameday: {0}, laundryprice: {1}", form["sameday"], double.Parse(form["billprice"]));
            //Console.WriteLine("{0}", form["roomnum"].ToString());

            return RedirectToAction(nameof(LaundryService));
        }

        [HttpPost]
        public IActionResult updateLaundryRequest(IFormCollection form)
        {
            //int laundryId, List<string> laundryItems, string laundryState, double laundryPrice
            Console.WriteLine("Updating Request...");
            string requestIDString = Regex.Replace(form["editrequestid"], @"(\s+|@|&|'|\(|\)|<|>|#|,)", "");
            int requestId = int.Parse(requestIDString);
            int guestid = int.Parse(form["editguestnum"].ToString());
            bool sameDay = bool.Parse(form["editsameday"].ToString());
            Dictionary<string, int> laundryitems = new Dictionary<string, int>();
            Console.WriteLine(form["editlaundryitems"].ToString());
            laundryitems = form["editlaundryitems"].ToString().Replace("{", "").Replace("}", "").Replace("\"", "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split(':'))
                .ToDictionary(split => split[0], split => int.Parse(split[1]));
            Console.WriteLine("Controller: " + requestId);
            Console.WriteLine("Controller: " + guestid);
            foreach (var item in laundryitems)
            {
                Console.WriteLine("Controller Dict: " + item.Key + " " + item.Value);
            }

            double laundryPrice = double.Parse(form["editbillprice"].ToString());
            string laundryStatus = form["editstatus"].ToString();
            
            _laundryService.updateLaundryRequest(requestId, laundryitems, laundryStatus, laundryPrice, sameDay);

            return RedirectToAction(nameof(LaundryService));
        }

        [HttpPost]
        public IActionResult cancelLaundryRequest(IFormCollection form)
        {
            
            Console.WriteLine("REQCancel: {0}", form["removeReqId"]);
            int requestId = int.Parse(form["removeReqId"]);
            _laundryService.cancelLaundryRequest(requestId);
            return RedirectToAction(nameof(LaundryService));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
