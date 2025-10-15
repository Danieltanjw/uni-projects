using System;
using System.Collections.Generic;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Requests
{
    public interface IGeneralRequest
    {
        public Dictionary<string, Dictionary<string, string>> getAllGuestRequest();

        public Dictionary<string, string>  getGuestRequest(int roomId);

        public void createGuestRequest(int roomId, int guestId, string requestDetails);

        public void updateGuestRequest(int requestId, string requestDetails, string requestState);

        public void cancelGeneralRequest(int requestId);


    }
}