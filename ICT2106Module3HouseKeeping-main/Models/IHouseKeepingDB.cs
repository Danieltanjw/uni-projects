using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.DataSource.PublicAreaGateway;
using ICT2106Module3.DataSource.RequestGateWay;
using Microsoft.EntityFrameworkCore;

namespace ICT2106Module3.Models
{
    public interface IHouseKeepingDB
    {
        public DbSet<RoomAssignment> RoomAssignmentDB();
        public DbSet<CommonAreaAssignment> CommonAreaAssignmentDB();


        public DbSet<Staff> StaffDB();
        int SaveChanges();
        public DbSet<GuestRoomDTO> GuestRooms();
        public DbSet<PublicAreaDTO> PublicAreas();
        public DbSet<StaffShift> StaffShiftDB();
        public DbSet<StaffSchedule> StaffScheduleDB();
        public DbSet<RequestDTO> RequestDB();
        public DbSet<LaundryRequestDTO> LaundryRequestDB();
        public DbSet<RoomServiceDTO> RoomServiceDB();
        public DbSet<GeneralRequestDTO> GeneralRequestDB();
        public DbSet<ItemsRequestedLog> ItemsRequestedLogsDB();
        public DbSet<ItemsForRequest> ItemsForRequestDB();
        public DbSet<MaintenanceIssue> MaintenanceIssueDB();
        public DbSet<LostAndFound> LostAndFoundDB();

    }
}