using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ICT2106Module3.Models;
using Microsoft.EntityFrameworkCore;
using ICT2106Module3.Components.Requests;

namespace ICT2106Module3.Controllers
{
    public class RoomServiceController : Controller
    {        
        private readonly ILogger<HomeController> _logger;
        private readonly IRoomService _roomService;
        private readonly IPricedItem _pricedItem;

        public RoomServiceController(ILogger<HomeController> logger, IRoomService roomService, IPricedItem pricedItem)
        {
            _logger = logger;
            _roomService = roomService;
            _pricedItem = pricedItem;
        }
        public IActionResult Index()
        {
            List<ItemsForRequest> allPricedItems = _pricedItem.getAllProductDetails();
            if (allPricedItems != null)
            {
                ViewBag.allPricedItems = allPricedItems;
                Console.WriteLine("pricedItemsFound");
            }
            else
            {
                Console.WriteLine("Error getting items");
            }
            return View(allPricedItems);
        }

        public IActionResult RoomService()
        {
            List<RoomService> allRoomService = _roomService.getAllRoomServiceRequest();
            if(allRoomService != null) {
                ViewBag.allRoomService = allRoomService;
                Console.WriteLine("Checky checky room service");
            } else
            {
                Console.WriteLine("Can't get room service");
            }
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
