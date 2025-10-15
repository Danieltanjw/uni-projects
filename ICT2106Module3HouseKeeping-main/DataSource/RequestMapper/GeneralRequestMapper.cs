
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Models;
using ICT2106Module3.DataSource.RequestGateWay;

namespace ICT2106Module3.DataSource.RequestMapper
{
    public class GeneralRequestMapper : IGeneralRequestMapper
    {
        private readonly IHouseKeepingDB _context;

        private const string GENERAL_TAG = "general";

        List<GeneralRequest> generalList = new List<GeneralRequest>();
        private List<GeneralRequestDTO> generalDTO;
       


        public GeneralRequestMapper(IHouseKeepingDB context)
        {
            _context = context;
            generalDTO = _context.GeneralRequestDB().ToList();
            Console.WriteLine("DTO COUNT: {0}", generalDTO.Count());
            /*foreach (RequestDTO request in requestsDTOs)
            {
                laundryDTO.Add((LaundryRequestDTO)request);
            }*/
           
        }

        public void create(GeneralRequest generalRequest)
        {
            /* var newLaundry = (LaundryService) RequestFactory.createNewRequest(LAUNDRY_TAG);
             var laundryItem = newLaundry.editLaundryService(default, roomId, guestId, sameDay, laundryItems, laundryPrice, requestState);*/

            var item = generalRequest.getGeneralRequest();
            GeneralRequestDTO newGeneral = new GeneralRequestDTO();

            newGeneral.roomNo = int.Parse(item["roomId"]);
            newGeneral.guestNo = int.Parse(item["guestNo"]);
            newGeneral.requestDate = DateTime.Parse(item["requestDate"]);
            newGeneral.requestState = item["requestState"];
            newGeneral.requestResolvedDate = DateTime.Parse(item["requestResolvedDate"]);
            newGeneral.Discriminator = "request_general";
            newGeneral.requestDetails = item["requestDetails"];

            /* ItemsForRequest forRequest = new ItemsForRequest();
             forRequest.*/


            _context.GeneralRequestDB().Add(newGeneral);
            _context.SaveChanges();

        }

        public List<GeneralRequest> readAll()
        {
            //var laundryList = _context.RequestDB()
           
            if (generalDTO != null)
            {
                foreach (GeneralRequestDTO generalItem in generalDTO)
                {
                    var item = (GeneralRequest)RequestFactory.createNewRequest("general");
                    generalList.Add(item.editGuestRequest(generalItem.requestId, generalItem.roomNo, generalItem.guestNo, generalItem.requestDetails, generalItem.requestState, generalItem.requestDate, generalItem.requestResolvedDate));
                   

                }
                Console.WriteLine("GOT DATABASE ENTRY");
            }
            else
            {
                Console.WriteLine("NO DATABASE ENTRY AT ALL");
            }

            return generalList;
        }

        public void update(GeneralRequest editGeneral)
        {
            Dictionary<string, string> tempgeneralObj = editGeneral.getGeneralRequest();

            var generalDTO = _context.GeneralRequestDB().Find(int.Parse(tempgeneralObj["requestId"]));

            if (generalDTO != null)
            {
                if (tempgeneralObj["requestState"] == "closed")
                {
                    generalDTO.requestState = tempgeneralObj["requestState"];
                    generalDTO.requestDetails = tempgeneralObj["requestDetails"];
                    generalDTO.requestResolvedDate = DateTime.Parse(tempgeneralObj["requestResolvedDate"]);
                }
                else
                {
                    generalDTO.requestState = tempgeneralObj["requestState"];
                    generalDTO.requestDetails = tempgeneralObj["requestDetails"];
                }
            }

            _context.SaveChanges();
        }

        public GeneralRequest find(int requestId)

        {
            GeneralRequest generalItem = (GeneralRequest)RequestFactory.createNewRequest("general");
            Console.WriteLine("General Request ID in mapper: {0},sdsd", requestId);
            var requestDetail = _context.GeneralRequestDB().Find(requestId);
            if (requestDetail != null)
            {
                return generalItem.editGuestRequest(requestDetail.requestId, requestDetail.roomNo, requestDetail.guestNo, requestDetail.requestDetails, requestDetail.requestState, requestDetail.requestDate, requestDetail.requestResolvedDate);
                
            }
            else
            {
                Console.WriteLine("No Results Found");
                return generalItem;
            }

        }
        public void remove(int requestId)
        {
            var generalToRemove = _context.GeneralRequestDB().Find(requestId);
            _context.GeneralRequestDB().Attach(generalToRemove);
            generalToRemove.requestState = "Cancelled";
            //_context.LaundryRequestDB().Remove(laundryToRemove);
            _context.SaveChanges();
        }

    }
}