using ICT2106Module3.Models;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;

namespace ICT2106Module3.DataSource
{
    public interface IAssignmentGateway
    {
        public RoomAssignment insert(string status, int roomid);
        public CommonAreaAssignment insert(string status, string areaname);
        public List<Assignment> find(int scheduleid);
        public bool update();
      
    }
}