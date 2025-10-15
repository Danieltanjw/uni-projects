using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Models
{
    public class RequestFactory
    {
        public static Request createNewRequest(string requestType)
        {
            if(requestType.Equals("general"))
            {
                return new GeneralRequest();
            }
            else if(requestType.Equals("laundry"))
            {
                return new LaundryService();
            }
            else
            {
                return new RoomService();
            }
        }
    }
}
