using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.ViewModels
{
    public class PublicAreaViewModel
    {
        public int public_area_id;
        public String public_area_name;

        public String public_area_status;

        public int public_area_floor;
        public PublicAreaViewModel(int public_area_id, string public_area_name, string public_area_status, int public_area_floor)
        {
            this.public_area_id = public_area_id;
            this.public_area_name = public_area_name;
            this.public_area_status = public_area_status;
            this.public_area_floor = public_area_floor;
        }
    }
}
