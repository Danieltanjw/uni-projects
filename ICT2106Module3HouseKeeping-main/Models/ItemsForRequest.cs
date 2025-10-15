using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    public class ItemsForRequest
    {
        [Key]
        public string itemsForRequestId { get; private set; }
        public string itemName { get; private set; }
        public string itemType { get; private set; }
        public double itemPrice { get; private set; }

        public ItemsForRequest() { }

        public ItemsForRequest(string items_for_request_id, string item_name, string item_type, double item_price)
        {
            this.itemsForRequestId = items_for_request_id;
            this.itemName = item_name;
            this.itemType = item_type;
            this.itemPrice = item_price;
        }
    }
}
