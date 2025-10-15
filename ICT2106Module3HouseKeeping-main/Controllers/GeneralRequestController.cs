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

namespace ICT2106Module3.Controllers
{
    public class GeneralRequestController : Controller
    {        
        private readonly ILogger<HomeController> _logger;
        private readonly IGeneralRequest _generalRequest;

        public GeneralRequestController(ILogger<HomeController> logger, IGeneralRequest generalRequest)
        {
            _logger = logger;
            _generalRequest = generalRequest;
        }

        public IActionResult GeneralRequest()
        {
            Dictionary<string, Dictionary<string, string>> allGeneralRequests = _generalRequest.getAllGuestRequest();
            if (allGeneralRequests != null)
            {
                ViewBag.allGeneralRequests = allGeneralRequests;
                Console.WriteLine("all General Requests found");
            }
            else
            {
                Console.WriteLine("Error getting general request");
            }
            return View();
        }
        public async Task<JsonResult> getGuestRequest(int requestId)
        {
            Dictionary<string, string> generalRequest = _generalRequest.getGuestRequest(requestId);
            if (generalRequest != null)
            {
                ViewBag.generalRequest = generalRequest;
            }
            else
            {
                Console.WriteLine("Error Retrieving");
            }
            return Json(generalRequest);
        }

        [HttpPost]
        public IActionResult createGeneralRequest(IFormCollection form)
        {
            string roomstring = Regex.Replace(form["roomnum"], @"(\s+|@|&|'|\(|\)|<|>|#|,)", "");
          
            int roomid = int.Parse(roomstring);
            int guestid = int.Parse(form["guestname"].ToString());
            string description = form["requestdesc"].ToString();


            _generalRequest.createGuestRequest(roomid, guestid, description);
            Console.WriteLine("roomid: {0} guestid: {1}", roomstring, form["guestname"]);
           

            return RedirectToAction(nameof(GeneralRequest));
        }

        [HttpPost]
        public IActionResult updateLaundryRequest(IFormCollection form)
        {
            //int laundryId, List<string> laundryItems, string laundryState, double laundryPrice

            string requestIDString = Regex.Replace(form["editrequestid"], @"(\s+|@|&|'|\(|\)|<|>|#|,)", "");

            int requestId = int.Parse(requestIDString);
            int guestid = int.Parse(form["editguestnum"].ToString());
            string description = form["description"].ToString();
            string generalStatus = form["editstatus"].ToString();


            _generalRequest.updateGuestRequest(requestId, description, generalStatus);

            return RedirectToAction(nameof(GeneralRequest));
        }

        [HttpPost]
        public IActionResult cancelGeneralRequest(IFormCollection form)
        {

            Console.WriteLine("REQCancel: {0}", form["removeReqId"]);
            int requestId = int.Parse(form["removeReqId"]);
            _generalRequest.cancelGeneralRequest(requestId);
            return RedirectToAction(nameof(GeneralRequest));
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
