using ICT2106Module3.Models;
using System.Collections.Generic;

namespace ICT2106Module3.DataSource.RequestMapper
{
    public interface IPricedItemMapper
    {
        public void create(ItemsForRequest pricedItem);

        public List<ItemsForRequest> readAll();

        public List<ItemsForRequest> readAllByType(string type);

        public void update(ItemsForRequest pricedItem);

        public void findByID(string itemID);
    }
}