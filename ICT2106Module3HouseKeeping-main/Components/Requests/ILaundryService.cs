using System;
using System.Collections.Generic;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Requests
{
    public interface ILaundryService
    {
        public Dictionary<string, Dictionary<string, string>> getAllLaundryRequest();

        public Dictionary<string,string> getRoomLaundryRequest(int requestId);

        public void createLaundryRequest(int roomId, int guestId, bool sameDay, Dictionary<string, int> laundryItems, double laundryPrice);

        public void updateLaundryRequest(int laundryId, Dictionary<string, int> laundryItems, string laundryState, double laundryPrice, bool sameDay);

        public void cancelLaundryRequest(int requestId);
    }
}