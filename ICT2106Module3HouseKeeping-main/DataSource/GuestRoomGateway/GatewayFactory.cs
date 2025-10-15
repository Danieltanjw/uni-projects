using ICT2106Module3.DataSource.PublicAreaGateway;
using ICT2106Module3.Models;

namespace ICT2106Module3.DataSource.GuestRoomGateway
{
    public class GatewayFactory
    {
        private static IGateway guestRoomGateway;
        private static IGateway publicAreaGateway;

        public static IGateway GatewayCreator(string type, IHouseKeepingDB context)
        {
            if (type == "Public Area")
            {
                publicAreaGateway = new PublicAreaGatewayImp(context);
                return publicAreaGateway;
            }
            if(type == "Guest Room")
            {
                guestRoomGateway = new GuestRoomGatewayImp(context);
                return guestRoomGateway;
            }
            return null;
        }
    }
}
