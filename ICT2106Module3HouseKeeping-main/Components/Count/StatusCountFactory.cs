using ICT2106Module3.Components.PublicAreas;
using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.DataSource.PublicAreaGateway;
using System;
using System.Collections.Generic;

namespace ICT2106Module3.Components.Count
{
    public class StatusCountFactory
    {
        public static IStatusCount StatusCreator(String type)
        {
            IStatusCount statusCount = null;
            if (type == "Public Area")
            {
                statusCount = new PublicAreaStatusCount();
            }
            if(type == "Guest Room")
            {
                statusCount = new GuestRoomStatusCount();
            }
            return statusCount;
        }
    }
}
