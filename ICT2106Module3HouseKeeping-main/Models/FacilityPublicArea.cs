using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    public class FacilityPublicArea : PublicArea
    {
        public FacilityPublicArea(int public_area_id, string public_area_name, string public_area_status, int public_area_floor, int max_pax): base(public_area_id, public_area_name, public_area_status, public_area_floor, max_pax)
        {
        }
    }
}
