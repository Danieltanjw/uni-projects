using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.RequestGateWay
{
    public class GeneralRequestDTO : RequestDTO
    {
        public string requestDetails { get; set; }

        public GeneralRequestDTO() { }
        public GeneralRequestDTO(int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate, string requestDetails) : base(roomNo, guestNo, requestDate, requestState, requestResolvedDate)
        {
            this.requestDetails = requestDetails;
        }
       
    }
}
