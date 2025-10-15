using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.RequestGateWay
{
    public class RoomServiceDTO :RequestDTO
    {
        public string srNotes { get; set; }
        public RoomServiceDTO() { }
        public RoomServiceDTO(int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate, string srNotes) : base(roomNo, guestNo, requestDate, requestState, requestResolvedDate)
        {
            this.srNotes = srNotes;
        }
    }
}
