using System;
using System.Collections.Generic;

namespace ICT2106Module3.Models
{
    public class GeneralRequest : Request
    {
        private string requestDetails;
        //private string requestDetails { get; set; }

        public GeneralRequest() { }
        private GeneralRequest(int roomId, int guestId, string requestDetails) : base(roomId, guestId)
        {
            this.requestDetails = requestDetails;
           
        }

        private GeneralRequest(int requestId, int roomId, int guestId, DateTime requestDate,
          string requestState, string requestDetails, DateTime requestResolvedDate) : base(requestId, roomId,
          guestId, requestDate, requestState, requestResolvedDate)
        {
            this.requestDetails = requestDetails;
            
        }
        private string getrequestDetails()
        {
            return requestDetails;
        }

        private void setRequestDetails(string requestDetails)
        {
            this.requestDetails = requestDetails;
        }

        public GeneralRequest editGuestRequest(int requestId, int roomId, int guestId,
         string requestDetails,  string requestState, DateTime requestDate, DateTime requestResolvedDate)
        {
            if (requestId == default && roomId != default)
            {
                //createLaundryRequest(int roomId, int guestId, List<string> laundryItems, 
                //double laundryPrice)
                GeneralRequest newGeneralRequest = new GeneralRequest(roomId, guestId,
                    requestDetails);
                return newGeneralRequest;
            }

            else if (requestId != default && roomId == default && requestState != "closed")
            {
                //updateLaundryRequest(int laundryId, List<string> laundryItems,string laundryState, 
                //double laundryPrice)
                /*LaundryService editLaundryService = new LaundryService(requestId, getRoomId(),
                    getGuestId(), getRequestDate(), requestState, getSameDay(), laundryItems,
                    laundryPrice, getRequestResolvedDate());*/

                setRequestState(requestState);
                setRequestDetails(requestDetails);


                return this;
            }
            else if (requestId != default && roomId == default && requestState == "closed")
            {
                //update plus closed case
                /*LaundryService closedLaundryService = new LaundryService(requestId, getRoomId(),
                    getGuestId(), getRequestDate(), requestState, getSameDay(), laundryItems,
                    laundryPrice, DateTime.Now);*/

                
                setRequestState(requestState);
                setRequestDetails(requestDetails);
                setRequestResolvedDate(DateTime.Now);
                Console.WriteLine("Closed Edit");

                return this;
            }

            /*else if(requestId != default && roomId != default && requestDate != default && requestResolvedDate!=default)
            {
                
            }*/

            else
            {
                GeneralRequest oldGeneralRequest = new GeneralRequest(requestId, roomId, guestId, requestDate,
                    requestState, requestDetails, requestResolvedDate);

                return oldGeneralRequest;
            }
        }
        public Dictionary<string, string> getGeneralRequest()
        {
            Dictionary<string, string> allGeneralRequest = new Dictionary<string, string>();
            allGeneralRequest.Add("requestId", getRequestId().ToString());
            allGeneralRequest.Add("roomId", getRoomId().ToString());
            allGeneralRequest.Add("guestNo", getGuestId().ToString());
            allGeneralRequest.Add("requestDate", getRequestDate().ToString());
            allGeneralRequest.Add("requestState", getRequestState());
            allGeneralRequest.Add("requestResolvedDate", getRequestResolvedDate().ToString());
            allGeneralRequest.Add("requestDetails", getrequestDetails());


            return allGeneralRequest;
        }

        ///// <summary>
        ///// <para>creates new GuestRequest if roomId is provided</para>
        ///// <para>updates GuestRequest if requestId is provided and requestState 
        ///// is not "closed"</para>
        ///// <para>updates and closed GuestRequest if requestId is provided and 
        ///// requestState is "closed"</para>
        ///// </summary>
        ///// <returns>list of GeneralRequest</returns>
        //public GeneralRequest editGeneralRequest(int requestId, int roomId, int guestId,
        //    string requestDetails, string requestState)
        //{
        //    if (requestId == default && roomId != default)
        //    {
        //        //createGuestRequest(int roomId, int guestId, string requestDetails)
        //        GeneralRequest newGeneralRequest = new GeneralRequest(roomId, guestId, requestDetails);
        //        return newGeneralRequest;
        //    }
        //    else if (requestId != default && roomId == default && requestState != "closed")
        //    {
        //        //updateGuestRequest(int requestId, string requestDetails, string requestState)
        //        GeneralRequest editGeneralRequest = new GeneralRequest(requestId,
        //            getRoomId(), getGuestId(), getRequestDate(), requestState,
        //            requestDetails, getRequestResolvedDate());

        //        return editGeneralRequest;
        //    }
        //    else if (requestId != default && roomId == default && requestState == "closed")
        //    {
        //        //update plus closed case
        //        GeneralRequest closedGeneralRequest = new GeneralRequest(requestId,
        //            getRoomId(), getGuestId(), getRequestDate(), requestState,
        //            requestDetails, DateTime.Now);

        //        return closedGeneralRequest;
        //    }
        //    else
        //    {
        //        return default;
        //    }
        //}

        ///// <summary>
        ///// <para>get a list of GeneralRequest that is not closed for a particular 
        ///// room If roomId is provided</para>
        ///// <para>else, get all GeneralRequest</para>
        ///// </summary>
        ///// <returns>list of GeneralRequest</returns>
        //public List<GeneralRequest> getGeneralRequest(int roomId = default)
        //{
        //    if (roomId == default)
        //    {
        //        //getAllGuestRequest()
        //        List<GeneralRequest> allGeneralRequest = new List<GeneralRequest>();
        //        // where to loop through all roomId?
        //        allGeneralRequest.Add(new GeneralRequest(getRequestId(), getRoomId(),
        //            getGuestId(), getRequestDate(), getRequestState(), getRequestDetails(),
        //            getRequestResolvedDate()));

        //        return allGeneralRequest;
        //    }
        //    else
        //    {
        //        //getGuestRequest()
        //        //should this handles only getbyRequestId and not roomId?
        //        List<GeneralRequest> existingRequest = new List<GeneralRequest>();
        //        existingRequest.Add(new GeneralRequest(getRequestId(), roomId,
        //            getGuestId(), getRequestDate(), getRequestState(), getRequestDetails(),
        //            getRequestResolvedDate()));

        //        // foreach (var item in existingRequest)
        //        // {
        //        //     if(item.getRequestState() == "closed")
        //        //     {
        //        //         existingRequest.Remove(item);
        //        //     }
        //        // }

        //        return existingRequest;
        //    }
        //}
    }
}
