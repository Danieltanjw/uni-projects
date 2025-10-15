
using System.Collections.Generic;


namespace ICT2106Module3.Models
{
    public abstract class PublicArea
    {
        private int public_area_id { get; }
        private string public_area_name { get; }
        private string public_area_status { get; set; }
        private int public_area_floor { get; }
        private int max_pax { get; }

        public PublicArea(int public_area_id, string public_area_name, string public_area_status, int public_area_floor, int max_pax) {
            this.public_area_id = public_area_id;
            this.public_area_name = public_area_name;
            this.public_area_status = public_area_status;
            this.public_area_floor = public_area_floor;
            this.max_pax = max_pax;
        }

        public Dictionary<string, string> getPublicAreaDetail() {
            Dictionary<string, string> tmpDic = new Dictionary<string, string> {
                { "public_area_id", public_area_id.ToString() },
                { "public_area_name", public_area_name },
                { "public_area_status", public_area_status.ToString() },
                { "public_area_floor", public_area_floor.ToString() },
                { "max_pax", max_pax.ToString() }
            };
            return tmpDic;
            
        }
        public bool updatePCleaningStatus(string public_area_status) {
            // need to add check before updating status
            this.public_area_status = public_area_status;
            return true;
        }

    }
}
