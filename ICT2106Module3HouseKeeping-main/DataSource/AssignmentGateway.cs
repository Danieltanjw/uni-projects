using ICT2106Module3.Models;
using System.Collections.Generic;
using System.Linq;

namespace ICT2106Module3.DataSource
{
    /* Assignment Gateway
    * Uses HousekeepingDB to connect to database
    * Helps to retrieve the assignments data for the Assignment factory to instantiate
    * Done by Yue Heng
    */
    public class AssignmentGateway : IAssignmentGateway
    {
        private readonly IHouseKeepingDB _appContext;

        public AssignmentGateway(IHouseKeepingDB appContext)
        {
            _appContext = appContext;
        }
        public RoomAssignment insert(string status, int roomid)
        {
            var roomassignment = new RoomAssignment(status, roomid);
            _appContext.RoomAssignmentDB().Add(roomassignment);
            _appContext.SaveChanges();
            return roomassignment;
        }
        public CommonAreaAssignment insert(string status, string areaname)
        {
            var commonareaassignment = new CommonAreaAssignment(status, areaname);
            _appContext.CommonAreaAssignmentDB().Add(commonareaassignment);
            _appContext.SaveChanges();
            return commonareaassignment;
        }

        public List<Assignment> find(int scheduleid)
        {
            var CAAssignment = _appContext.CommonAreaAssignmentDB()
               .Where(x => x.schedule_id == scheduleid).ToList();

            var RoomAssignments = _appContext.RoomAssignmentDB()
               .Where(x => x.schedule_id == scheduleid).ToList();

            var castedCAAssigment = CAAssignment.Cast<Assignment>().ToList();
            var castedRoomAssignments = RoomAssignments.Cast<Assignment>().ToList();

            castedCAAssigment.AddRange(castedRoomAssignments);
            return castedCAAssigment;
        }

        public bool update()
        {
            _appContext.SaveChanges();
            return true;
        }
    }
}