using ICT2106Module3.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ICT2106Module3.Models
{
    public class LaundryService : Request
    {
        private bool sameDay;
        private Dictionary<string, int> laundryItems;
        private double laundryPrice;

        /// <summary>
        /// to allow instantiation of LaundryService object
        /// </summary>
        public LaundryService()
        {
            // empty
        }

        /// <summary>
        /// creates a new LaundryService object
        /// </summary>
        private LaundryService(int roomId, int guestId, bool sameDay,
            Dictionary<string, int> laundryItems, double laundryPrice) : base(roomId, guestId)
        {
            this.sameDay = sameDay;
            this.laundryItems = laundryItems;
            this.laundryPrice = laundryPrice;
        }

        /// <summary>
        /// updates LaundryService object
        /// </summary>
        private LaundryService(int requestId, int roomId, int guestId, DateTime requestDate,
            string requestState, bool sameDay, Dictionary<string, int> laundryItems,
            double laundryPrice, DateTime requestResolvedDate) : base(requestId, roomId,
            guestId, requestDate, requestState, requestResolvedDate)
        {
            this.sameDay = sameDay;
            this.laundryItems = laundryItems;
            this.laundryPrice = laundryPrice;
            //Console.Write("Constructor is called");
        }


        private bool getSameDay()
        {
            return sameDay;
        }

        private Dictionary<string, int> getLaundryItems()
        {
            Debug.Write("Getting laundry items");
            foreach (var item in laundryItems)
            {
                Debug.Write("\n haiss" + item.Key + item.Value);
            }
            return laundryItems;
        }

        private double getLaundryPrice()
        {
            return laundryPrice;
        }

        private void setSameDay(bool sameDay)
        {
            this.sameDay = sameDay;
        }

        private void setLaundryItems(Dictionary<string, int> laundryItems)
        {
            Console.WriteLine("Setting laundry items");
            foreach (var item in laundryItems)
            {
                Console.WriteLine("LaundryService: " + item.Key + " " + item.Value);
            }
            this.laundryItems = laundryItems;
        }

        private void setLaundryPrice(double laundryPrice)
        {
            this.laundryPrice = laundryPrice;
        }

        /// <summary>
        /// <para>creates new LaundryService if roomId is provided</para>
        /// <para>updates LaundryService if requestId is provided and requestState 
        /// is not "closed"</para>
        /// <para>updates and closed LaundryService if requestId is provided and 
        /// requestState is "closed"</para>
        /// </summary>
        /// <returns>list of LaundryService</returns>
        public LaundryService editLaundryService(int requestId, int roomId, int guestId,
            bool sameDay, Dictionary<string, int> laundryItems, double laundryPrice, string requestState,DateTime requestDate, DateTime requestResolvedDate)
        {
            if (requestId == default && roomId != default)
            {
                Console.WriteLine("Case 1");
                //createLaundryRequest(int roomId, int guestId, List<string> laundryItems, 
                //double laundryPrice)
                LaundryService newLaundryService = new LaundryService(roomId, guestId,
                    sameDay, laundryItems, laundryPrice);
                return newLaundryService;
            }

            else if (requestId != default && roomId == default && requestState != "closed")
            {
                //updateLaundryRequest(int laundryId, List<string> laundryItems,string laundryState, 
                //double laundryPrice)
                /*LaundryService editLaundryService = new LaundryService(requestId, getRoomId(),
                    getGuestId(), getRequestDate(), requestState, getSameDay(), laundryItems,
                    laundryPrice, getRequestResolvedDate());*/

                Console.WriteLine("Case 2 HERE WE GO");
                Console.WriteLine(requestId);
                setLaundryItems(laundryItems);
                setLaundryPrice(laundryPrice);
                setRequestState(requestState);
                setSameDay(sameDay);

                return this;
            }
            else if (requestId != default && roomId == default && requestState == "closed")
            {
                //update plus closed case
                /*LaundryService closedLaundryService = new LaundryService(requestId, getRoomId(),
                    getGuestId(), getRequestDate(), requestState, getSameDay(), laundryItems,
                    laundryPrice, DateTime.Now);*/
                Console.WriteLine("Case 3");

                setLaundryItems(laundryItems);
                setLaundryPrice(laundryPrice);
                setRequestState(requestState);
                setSameDay(sameDay);
                setRequestResolvedDate(DateTime.Now);
                Console.WriteLine("Closed Edit");

                return this;
            }

            /*else if(requestId != default && roomId != default && requestDate != default && requestResolvedDate!=default)
            {
                
            }*/

            else
            {
                //Console.WriteLine("Case 4");

                LaundryService oldLaundryService = new LaundryService(requestId, roomId, guestId, requestDate,
                    requestState, sameDay, laundryItems, laundryPrice, requestResolvedDate);

                return oldLaundryService;
            }
        }

        /// <summary>
        /// <para>get a list of LaundryService that is not closed for a particular 
        /// room If roomId is provided</para>
        /// <para>else, get all LaundryService</para>
        /// </summary>
        /// <returns>list of LaundryService</returns>
        public Dictionary<string, string> getLaundryService()
        {
            /*if (roomId == default)
            {
                //getAllLaundryRequest()
                List<LaundryService> allLaundryService = new List<LaundryService>();
                // where to loop through all roomId?
                allLaundryService.Add(new LaundryService(getRequestId(), getRoomId(),
                    getGuestId(), getRequestDate(), getRequestState(), getSameDay(),
                    getLaundryItems(), getLaundryPrice(), getRequestResolvedDate()));

                return allLaundryService;
            }
            else
            {
                //getRoomLaundryRequest(int roomId)
                List<LaundryService> existingLaundryService = new List<LaundryService>();
                existingLaundryService.Add(new LaundryService(getRequestId(), roomId,
                    getGuestId(), getRequestDate(), getRequestState(), getSameDay(),
                    getLaundryItems(), getLaundryPrice(), getRequestResolvedDate()));

                return existingLaundryService;
            }*/
            Dictionary<string, string> allLaundryService = new Dictionary<string, string>();
            allLaundryService.Add("requestId", getRequestId().ToString());
            allLaundryService.Add("roomId", getRoomId().ToString());
            allLaundryService.Add("guestNo", getGuestId().ToString());
            allLaundryService.Add("requestDate", getRequestDate().ToString());
            allLaundryService.Add("requestState",getRequestState());
            allLaundryService.Add("requestResolvedDate",getRequestResolvedDate().ToString());
            allLaundryService.Add("sameDay",getSameDay().ToString());
            allLaundryService.Add("laundryItems", JsonConvert.SerializeObject(getLaundryItems()));
            allLaundryService.Add("laundryPrice",getLaundryPrice().ToString());


            return allLaundryService;
        }

        
    }
}