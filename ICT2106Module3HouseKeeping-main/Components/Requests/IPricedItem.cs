using ICT2106Module3.Models;
using System.Collections.Generic;

namespace ICT2106Module3.Components.Requests
{
    public interface IPricedItem
    {
        public double calculateLaundryPrice(string itemName, int itemCount);

        public double calculateBarFridge(string itemName, int itemCount);

        public Dictionary<string,double> getProductDetails(int productId);

        public List<ItemsForRequest> getAllProductDetails();
        public List<ItemsForRequest> getAllProductDetailsByType(string type);

    }
}