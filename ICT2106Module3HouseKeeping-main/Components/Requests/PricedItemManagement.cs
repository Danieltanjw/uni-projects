using ICT2106Module3.DataSource.RequestMapper;
using ICT2106Module3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ICT2106Module3.Components.Requests
{
    public class PricedItemManagement:IPricedItem
    {
        private readonly IPricedItemMapper _pricedItemMapper;
        private readonly IHouseKeepingDB _context;


        public PricedItemManagement(IPricedItemMapper pricedItemMapper, IHouseKeepingDB context)
        {
            _context = context;
            _pricedItemMapper = pricedItemMapper;
        }

        public double calculateLaundryPrice(string itemName, int itemCount)
        {
            throw new NotImplementedException();
        }

         public double calculateBarFridge(string itemName, int itemCount)
         {
             throw new NotImplementedException();
         }

         public Dictionary<string,double> getProductDetails(int productId)
         {
             
            throw new NotImplementedException();
         }

        public List<ItemsForRequest> getAllProductDetails()
        {
            return _pricedItemMapper.readAll();
        }

        public List<ItemsForRequest> getAllProductDetailsByType(string type)
        {
            /*List<ItemsForRequest> priceList = new List<ItemsForRequest>();
            priceList = _context.ItemsForRequestDB().Where(s=> s.itemType==type).ToList();
            return priceList;*/
            return _pricedItemMapper.readAllByType(type);
        }

    }
}