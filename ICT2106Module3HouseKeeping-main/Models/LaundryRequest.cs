using System;

namespace ICT2106Module3.Models
{
    public class LaundryRequest : Request
    {
        private bool sameDayCollection { get; set; }

        public LaundryRequest() { }

        public LaundryRequest(int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate, bool sameDayCollection) : base(roomNo, guestNo, requestDate, requestState, requestResolvedDate)
        {
            this.sameDayCollection = sameDayCollection;
        }
    }
}
