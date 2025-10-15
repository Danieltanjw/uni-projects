using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.RequestGateWay
{
    public class LaundryRequestDTO : RequestDTO
    {
        public bool sameDayCollection { get; set; }

        public LaundryRequestDTO() { }

        public LaundryRequestDTO(int requestId, int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate, bool sameDayCollection) : base(requestId, roomNo, guestNo, requestDate, requestState, requestResolvedDate)
        {
            this.sameDayCollection = sameDayCollection;
        }
    }
}

