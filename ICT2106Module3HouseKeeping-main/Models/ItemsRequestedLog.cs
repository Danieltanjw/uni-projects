using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    public class ItemsRequestedLog
    {
        [Key, Column(Order = 1)]
        public int itemRequestedLogId { get; set; }
        public int requestId { get; set; }
        public string itemId { get; set; }
        public int count { get; set; }

        public ItemsRequestedLog() { }

        public ItemsRequestedLog(int requestId, string itemId, int count)
        {
            this.requestId = requestId;
            this.itemId = itemId;
            this.count = count;
        }

    }
}
