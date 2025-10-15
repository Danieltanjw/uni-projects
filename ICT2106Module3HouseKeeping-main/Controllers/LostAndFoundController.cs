using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ICT2106Module3.Models;
using ICT2106Module3.Components.Requests;

namespace ICT2106Module3.Controllers
{
    public class LostAndFoundController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ILostAndFound _iLostAndFound;

        public LostAndFoundController(ILogger<HomeController> logger, ILostAndFound iLostAndFound)
        {
            _iLostAndFound = iLostAndFound;
            _logger = logger;
        }


        //
        //GET: /LostAndFound/
        public IActionResult LostAndFound()
        {
            return View();
        }



        [HttpGet]
        public IActionResult getAllLostAndFoundItems()
        {
            // a function to return a single maintenance
            return View();
            
        }

        [HttpPost]
        public IActionResult getAllFoundItems()
        {
            List<LostAndFound> lafList = _iLostAndFound.getAllFoundItems();
            return Json(new { data = lafList });
        }

        [HttpPost]
        public IActionResult GetAllReportedMissing()
        {
            List<LostAndFound> lafList = _iLostAndFound.getAllLostItems();
            return Json(new { data = lafList });
        }


        [HttpGet]
        public IActionResult createLostItem(int id)
        {
            List<LostAndFound> lafList = new List<LostAndFound>();
            _iLostAndFound.getAllLostItems();
            return Json(new { data = lafList });
        }

        [HttpGet]
        public ActionResult AddOrEditLI(int id = 0)
        {
            if (id == 0)
                return View(new LostAndFound());
            else
            {
                LostAndFound laf =_iLostAndFound.getLostItem(id);
                return View();
                
            }
        }

        [HttpPost]
        public ActionResult AddOrEditLI(LostAndFound laf)
        {
           
                if (laf.lostAndFoundID == 0)
                {
                    _iLostAndFound.createLostAndFoundItem(laf);
                    return Json(new { success = true, message = "Saved Successfully" });
                }
                else
                {
                _iLostAndFound.updateLostAndFoundItem(laf);
                    return Json(new { success = true, message = "Updated Successfully" });
                }

        }

        [HttpPost]
        public IActionResult updateLostItem()
        {
            //Get Form data here

            //Call control class to find current foundItem

            //Make update if entry is found

            //If successful return to LostAndFound Action

            return RedirectToAction(nameof(LostAndFound));
        }


        public IActionResult getAllLostAndFoundByRoom()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
