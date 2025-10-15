using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.DataSource.PublicAreaGateway;
using System;
using System.Collections.Generic;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.Components.PublicAreas;

namespace ICT2106Module3.Components.Parser
{
    public class ParserFactory
    {
        public static IParser ParserCreator(String type, List<object> list)
        {
            IParser parser = null;
            if (type == "Public Area")
            {
                parser = PublicAreaParser.getInstance(list);
            }
            if(type == "Guest Room")
            {
                parser = GuestRoomParser.getInstance(list);
            }
            return parser;
        }
    }
}
