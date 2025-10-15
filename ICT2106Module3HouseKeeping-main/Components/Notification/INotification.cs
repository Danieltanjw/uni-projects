using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Components.Notification
{
    public interface INotification
    {
        public bool roomUpdateStatus(int roomno, string status);
        public bool areaUpdateStatus(string areaname, string status);
    }
}
