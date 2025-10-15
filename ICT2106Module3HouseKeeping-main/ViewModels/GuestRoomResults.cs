using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ICT2106Module3.ViewModels
{
    public class GuestRoomResults
    {
        public List<SelectListItem> Status { set; get; }
        public List<SelectListItem> Floor { get; set; }
        public int? floor_id { get; set; }
        public int? status_id { get; set; }
        public List<GuestRoomViewModel> guestRoomList;
        public List<BarFridgeViewModel> drinksList;
    }
}