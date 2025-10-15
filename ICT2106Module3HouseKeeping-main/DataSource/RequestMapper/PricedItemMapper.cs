using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ICT2106Module3.DataSource.RequestMapper
{
    public class PricedItemMapper : IPricedItemMapper
    {
        private readonly IHouseKeepingDB _context;
        private List<ItemsForRequest> itemRequestDTOs;

        public PricedItemMapper(IHouseKeepingDB context)
        {
            _context = context;
            // For testing
            itemRequestDTOs = _context.ItemsForRequestDB().ToList();
            Console.WriteLine("Item DTO COUNT: {0}", itemRequestDTOs.Count());

        }
        void IPricedItemMapper.create(ItemsForRequest pricedItem)
        {
            throw new System.NotImplementedException();
        }

        List<ItemsForRequest> IPricedItemMapper.readAll()
        {
            return _context.ItemsForRequestDB().ToList(); ;
        }

        public List<ItemsForRequest> readAllByType(string type)
        {
            return _context.ItemsForRequestDB().Where(s => s.itemType == type).ToList();
        }

        void IPricedItemMapper.update(ItemsForRequest pricedItem)
        {
            throw new System.NotImplementedException();
        }

        void IPricedItemMapper.findByID(string itemID)
        {
            throw new System.NotImplementedException();
        }
    }
}