
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.PublicAreaGateway
{
    public class PublicAreaDTO
    {
        [Key]
        public int public_area_id { get; set; }
        public string public_area_name { get; set; }
        public int public_area_floor { get; set; }
        public string public_area_status { get; set; }
        public bool is_facility { get; set; }
        public int max_pax { get; set; }
        public PublicAreaDTO(int public_area_id, string public_area_name, string public_area_status, int public_area_floor, bool is_facility, int max_pax){
            this.public_area_id = public_area_id;
            this.public_area_name = public_area_name;
            this.public_area_status = public_area_status;
            this.public_area_floor = public_area_floor;
            this.is_facility = is_facility;
            this.max_pax = max_pax;
        }
    }
}