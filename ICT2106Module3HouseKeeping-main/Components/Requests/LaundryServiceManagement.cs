using System;
using System.Collections.Generic;
using ICT2106Module3.Models;
using ICT2106Module3.DataSource.RequestMapper;

namespace ICT2106Module3.Components.Requests
{
    public class LaundryServiceManagement:ILaundryService
    {
        private readonly ILaundryServiceMapper _laundryMapper;

        public LaundryServiceManagement(ILaundryServiceMapper laundryMapper)
        {
            _laundryMapper = laundryMapper;
        }

        public Dictionary<string, Dictionary<string, string>> getAllLaundryRequest()
        {
            List<LaundryService> allLaundryServiceObject = _laundryMapper.readAll();

            Dictionary<string, Dictionary<string, string>> allLaundry = new Dictionary<string, Dictionary<string, string>>();

            foreach (var laundryServiceObject in allLaundryServiceObject)
            {
                Dictionary<string, string> laundryServiceKeyVal = laundryServiceObject.getLaundryService();

                allLaundry.Add(laundryServiceKeyVal["requestId"], laundryServiceKeyVal);
            }

            return allLaundry;
        }

        public Dictionary<string,string> getRoomLaundryRequest(int requestId)
        {
            LaundryService laundryItemObject = _laundryMapper.find(requestId);
            Dictionary<string, string> laundryItem = laundryItemObject.getLaundryService();

            return laundryItem;
        }

        public void createLaundryRequest(int roomId, int guestId, bool sameDay , Dictionary<string, int> laundryItems, double laundryPrice)
        {
            
            LaundryService newLaundry = (LaundryService)RequestFactory.createNewRequest("laundry");
            _laundryMapper.create(newLaundry.editLaundryService(default, roomId, guestId, sameDay, laundryItems, laundryPrice, "open",default,default));
        }

        public void updateLaundryRequest(int laundryId, Dictionary<string, int> laundryItems, string laundryState, double laundryPrice,bool sameDay)
        {
            
            var editLaundry = _laundryMapper.find(laundryId);

            if(editLaundry != null)
            {
                _laundryMapper.update(editLaundry.editLaundryService(laundryId, default, default, sameDay, laundryItems, laundryPrice, laundryState, default, default));
               
            }

        }

        public void cancelLaundryRequest(int requestId)
        {
            _laundryMapper.remove(requestId);
        }
    }
}