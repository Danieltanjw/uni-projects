using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.GuestRoomGateway
{
    public interface IGateway
    {
        public List<object> search(string public_area_name);
        public List<object> getAllResults();
        public bool updateCleaningStatus(string public_area_name, string status);
    }
}
