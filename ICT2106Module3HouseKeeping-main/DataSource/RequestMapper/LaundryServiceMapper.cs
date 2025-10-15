using ICT2106Module3.Models;
using System;
using System.Linq;
using System.Collections.Generic;
using ICT2106Module3.DataSource.RequestGateWay;
using Newtonsoft.Json;
using System.Diagnostics;

namespace ICT2106Module3.DataSource.RequestMapper
{
    public class LaundryServiceMapper:ILaundryServiceMapper
    {
        private readonly IHouseKeepingDB _context;

        private const string LAUNDRY_TAG = "laundry";

        List<LaundryService> laundryList = new List<LaundryService>();
        //private List<RequestDTO> requestsDTOs;
        private List<LaundryRequestDTO> laundryDTO;
        private List<ItemsForRequest> itemRequestDTOs;

        public LaundryServiceMapper(IHouseKeepingDB context)
        {
            _context = context;
            laundryDTO = _context.LaundryRequestDB().ToList();
            Console.WriteLine("DTO COUNT: {0}", laundryDTO.Count());
            /*foreach (RequestDTO request in requestsDTOs)
            {
                laundryDTO.Add((LaundryRequestDTO)request);
            }*/
            //itemRequestDTOs = _context.ItemsForRequestDB().ToList();
            //Console.WriteLine("Item DTO COUNT: {0}", itemRequestDTOs.Count());
        }

        public void create(LaundryService laundryService)
        {
            /* var newLaundry = (LaundryService) RequestFactory.createNewRequest(LAUNDRY_TAG);
             var laundryItem = newLaundry.editLaundryService(default, roomId, guestId, sameDay, laundryItems, laundryPrice, requestState);*/

            var item = laundryService.getLaundryService();
            LaundryRequestDTO newLaundry = new LaundryRequestDTO();
            newLaundry.roomNo = int.Parse(item["roomId"]);
            newLaundry.guestNo = int.Parse(item["guestNo"]);
            newLaundry.requestDate = DateTime.Parse(item["requestDate"]);
            newLaundry.requestState = item["requestState"];
            newLaundry.requestResolvedDate = DateTime.Parse(item["requestResolvedDate"]);
            newLaundry.Discriminator = "request_laundry";
            newLaundry.sameDayCollection = Boolean.Parse(item["sameDay"]);

            var laundryItems = item["laundryItems"].ToString().Replace("{", "").Replace("}", "").Replace("\"", "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split(':'))
                .ToDictionary(split => split[0], split => int.Parse(split[1]));
            foreach (var keyvalue in laundryItems)
            {
                ItemsRequestedLog forRequest = new ItemsRequestedLog();
                forRequest.requestId = _context.LaundryRequestDB().OrderByDescending(u => u.requestId).FirstOrDefault().requestId+1;
                forRequest.itemId = keyvalue.Key;
                forRequest.count = keyvalue.Value;
                Console.Write("\nAdding: " + forRequest.requestId +" "+ forRequest.itemId + " " + forRequest.count);
                _context.ItemsRequestedLogsDB().Add(forRequest);
            }
            _context.LaundryRequestDB().Add(newLaundry);
            _context.SaveChanges();
        }

        public List<LaundryService> readAll()
        {
            if (laundryDTO != null)
            {
                foreach (LaundryRequestDTO laundryItem in laundryDTO)
                {
                    var item = (LaundryService)RequestFactory.createNewRequest("laundry");
                    //Console.WriteLine("reqID: {0} roomid: {1} guessNo: {2}", laundryItem.requestId, laundryItem.roomNo, laundryItem.guestNo);
                    var priceList = _context.ItemsRequestedLogsDB().Where(item => item.requestId == laundryItem.requestId).ToList();
                    double totalPrice = 0;
                    Dictionary<string, int> tempDict = new Dictionary<string, int>();
                    foreach (var tempItem in priceList)
                    {
                        tempDict[tempItem.itemId] = tempItem.count;
                        //Console.WriteLine("Item Passed: {0}, {1}", tempItem.itemId, tempItem.count);
                        totalPrice += _context.ItemsForRequestDB().Where(item => item.itemsForRequestId == tempItem.itemId).FirstOrDefault().itemPrice * tempItem.count;
                    }

                    if (laundryItem.sameDayCollection == true)
                    {
                        double sameDayPrice = totalPrice * 2;

                        laundryList.Add(item.editLaundryService(laundryItem.requestId, laundryItem.roomNo, laundryItem.guestNo, laundryItem.sameDayCollection, tempDict, sameDayPrice,
                        laundryItem.requestState, laundryItem.requestDate, laundryItem.requestResolvedDate));
                    }
                    else
                    {
                        laundryList.Add(item.editLaundryService(laundryItem.requestId, laundryItem.roomNo, laundryItem.guestNo, laundryItem.sameDayCollection, tempDict, totalPrice,
                        laundryItem.requestState, laundryItem.requestDate, laundryItem.requestResolvedDate));
                    }

                }
                Console.WriteLine("GOT DATABASE ENTRY");
            }
            else
            {
                Console.WriteLine("NO DATABASE ENTRY AT ALL");
            }
            return laundryList;
        }

        public void update(LaundryService editLaundry)
        {
            Dictionary<string, string> templaundryObj = editLaundry.getLaundryService();
            var laundryDTO = _context.LaundryRequestDB().Find(int.Parse(templaundryObj["requestId"]));
            if(laundryDTO != null)
            {
                if(templaundryObj["requestState"] == "closed")
                {
                    laundryDTO.requestState = templaundryObj["requestState"];
                    laundryDTO.sameDayCollection = bool.Parse(templaundryObj["sameDay"]);
                    laundryDTO.requestResolvedDate = DateTime.Parse(templaundryObj["requestResolvedDate"]);
                }
                else
                {
                    laundryDTO.requestState = templaundryObj["requestState"];
                    laundryDTO.sameDayCollection = bool.Parse(templaundryObj["sameDay"]);

                    var laundryItems = templaundryObj["laundryItems"].ToString().Replace("{", "").Replace("}", "").Replace("\"", "")
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(part => part.Split(':'))
                        .ToDictionary(split => split[0], split => int.Parse(split[1]));

                    foreach (var keyvalue in laundryItems)
                    {
                        Console.WriteLine("Reading new values......................");

                        var tempFilter = _context.ItemsRequestedLogsDB().Where(item => item.requestId == int.Parse(templaundryObj["requestId"]))
                            .Where(item => item.itemId == keyvalue.Key);
                            //Update if different (if reqID, itemId, count exists)
                        if (tempFilter.Count() != 0)
                        {
                            var tempDTO = tempFilter.FirstOrDefault();
                            Console.WriteLine("Original: " + tempDTO.requestId + " Original: " + tempDTO.count);
                            Console.WriteLine("Intended: " + tempDTO.requestId + " Intended: " + keyvalue.Value);

                            if (tempDTO.count != keyvalue.Value) {
                                Console.WriteLine("New: " + keyvalue.Key + " New: " + keyvalue.Value);
                                tempDTO.count = keyvalue.Value;

                            }
                        }
                        else //Add if new (if does not exist)
                        {
                            Console.WriteLine("Updating, totally new values: " + keyvalue.Key + " " + keyvalue.Value);
                            ItemsRequestedLog forRequest = new ItemsRequestedLog();
                            forRequest.requestId = int.Parse(templaundryObj["requestId"]);
                            forRequest.itemId = keyvalue.Key;
                            forRequest.count = keyvalue.Value;
                            _context.ItemsRequestedLogsDB().Add(forRequest);
                        }
                    }
                }
            }
            _context.SaveChanges();
        }

        public LaundryService find(int requestId)
        {
            LaundryService laundryItem = (LaundryService)RequestFactory.createNewRequest("laundry");
            Console.WriteLine("Laundry Request ID in mapper: {0},sdsd", requestId);
            var requestDetail = _context.LaundryRequestDB().Find(requestId);
            var requestDetail2 = _context.ItemsRequestedLogsDB().Where(item => item.requestId == requestId).ToList();
            if (requestDetail != null)
            {
                double totalPrice = 0;
                Dictionary<string, int> tempDict = new Dictionary<string, int>();
                foreach (var tempItem in requestDetail2)
                {
                    tempDict[tempItem.itemId] = tempItem.count;
                    //Console.WriteLine("Item Passed: {0}, {1}", tempItem.itemId, tempItem.count);
                    totalPrice += _context.ItemsForRequestDB().Where(item => item.itemsForRequestId == tempItem.itemId).FirstOrDefault().itemPrice * tempItem.count;
                }
                return laundryItem.editLaundryService(requestDetail.requestId, requestDetail.roomNo, requestDetail.guestNo, requestDetail.sameDayCollection, tempDict, totalPrice, requestDetail.requestState,
                requestDetail.requestDate, requestDetail.requestResolvedDate);
            }
            else
            {
                Console.WriteLine("No Results Found");
                return laundryItem;
            }
            

        }

        public void remove(int requestId)
        {
            var laundryToRemove = _context.LaundryRequestDB().Find(requestId);
            _context.LaundryRequestDB().Attach(laundryToRemove);
            laundryToRemove.requestState = "Cancelled";
            //_context.LaundryRequestDB().Remove(laundryToRemove);
            _context.SaveChanges();
        }
    }
}