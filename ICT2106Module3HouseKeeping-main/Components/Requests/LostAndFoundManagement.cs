using System;
using System.Collections.Generic;
using ICT2106Module3.Models;
using ICT2106Module3.DataSource;
using ICT2106Module3.DataSource.RequestGateway;

namespace ICT2106Module3.Components.Requests
{
    public class LostAndFoundManagement:ILostAndFound
    {
        private readonly ILostAndFoundGateway iLostAndFoundGateway;

        public LostAndFoundManagement(ILostAndFoundGateway LostAndFoundGateway)
        {
            //services.AddScoped<IMaintenanceIssueGateway, MaintenanceIssueGateway>(); in Startup.cs
            iLostAndFoundGateway = LostAndFoundGateway;
        }


        public void createLostAndFoundItem(DateTime foundDate, string foundLocation, string foundItemState, string foundItemDetails,
            DateTime foundItemResolvedDate, int guestNo)
        {
            //create LostAndFound object
            LostAndFound lostAndFound = new LostAndFound(foundDate, foundLocation, foundItemState, foundItemDetails,
            foundItemResolvedDate, guestNo);

            //insert into db
            iLostAndFoundGateway.create(lostAndFound);
        }

         public List<LostAndFound> getAllLostItems()
         {
            //entity
            List<LostAndFound> allLostAndFound = iLostAndFoundGateway.readReportedMissing();
            return allLostAndFound;
        }

        public List<LostAndFound> getAllFoundItems()
        {
            List<LostAndFound> list = iLostAndFoundGateway.readFoundItem();
            return list;
        }

        public LostAndFound getLostItem(int foundItemId)
         {
             throw new NotImplementedException();
         }
        
        public void updateLostAndFoundItem(DateTime foundDate, string foundLocation, string foundItemState, string foundItemDetails, DateTime foundItemResolvedDate, int guestNo)
        {
            throw new NotImplementedException();
        }

        public void createLostAndFoundItem(LostAndFound lostAndFound)
        {
            iLostAndFoundGateway.create(lostAndFound);
        }

        public void updateLostAndFoundItem(LostAndFound lostAndFound)
        {
            throw new NotImplementedException();
        }

       
    }
}