using System;
using System.Collections;
using Microsoft.EntityFrameworkCore;
using ICT2106Module3.Models;
using Microsoft.Extensions.WebEncoders.Testing;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Linq;
using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.DataSource.PublicAreaGateway;
using ICT2106Module3.DataSource.RequestGateWay;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.ComponentModel.DataAnnotations.Schema;

namespace ICT2106Module3.Models
{
    public class HouseKeepingDB : DbContext, IHouseKeepingDB
    {
        public DbSet<StaffSchedule> StaffSchedules { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        private DbSet<GuestRoomDTO> GuestRoom { get; set; }
        private DbSet<PublicAreaDTO> PublicArea { get; set; }
        private DbSet<RoomAssignment> RoomAssignments { get; set; }
        private DbSet<CommonAreaAssignment> CommonAreaAssignments { get; set; }
        private DbSet<StaffShift> StaffShifts { get; set; }
        public DbSet<RequestDTO> Request { get; set; }
        public DbSet<ItemsRequestedLog> ItemsRequestedLog { get; set; }
        public DbSet<MaintenanceIssue> MaintenanceIssue { get; set; }
        public DbSet<LostAndFound> LostAndFound { get; set; }
        public DbSet<ItemsForRequest> ItemsForRequest { get; set; }
        public DbSet<LaundryRequestDTO> Laundry { get; set; }
        public DbSet<RoomServiceDTO> RoomService { get; set; }
        public DbSet<GeneralRequestDTO> GeneralRequest { get; set; }

        public HouseKeepingDB(DbContextOptions<HouseKeepingDB> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            

             modelBuilder.Entity<Assignment>(e =>
             {
                 e.HasKey("assignment_id");
                 e.Property("status");
                 e.HasOne(a => a.staff_schedule).WithMany(b => b.assignment_list);
             });

            modelBuilder.Entity<RoomAssignment>(e =>
            {
                e.Property("roomid");
            });

            modelBuilder.Entity<CommonAreaAssignment>(e =>
            {
                e.Property("area_name");
            });

            modelBuilder.Entity<Staff>(e =>
            {
                e.HasKey("staff_id");
                e.Property("username");
                e.Property("email");
                e.Property("password");
                e.Property("staff_name");
                e.Property("staff_role");
            });

            modelBuilder.Entity<Manager>(e =>
            {
               
            });

            modelBuilder.Entity<Houseman>(e =>
            {
               
            });

            modelBuilder.Entity<RoomAttendant>(e =>
            {
               
            });
			
			modelBuilder.Entity<GuestRoomDTO>(e =>
			{
				e.HasKey("guest_room_id");
				e.Property("guest_room_name");
				e.Property("guest_room_floor");
				e.Property("guest_room_status");
			});
			

            var converter = new ValueConverter<List<int>, string>(
                v => string.Join(";", v),
                v => v.Split(";", StringSplitOptions.RemoveEmptyEntries).Select(Int32.Parse).ToList());

           

            modelBuilder.Entity<StaffShift>(e =>
            {
                e.HasKey("shiftid");

                e.Property("roomAttendantList")
                .HasConversion(converter);

                e.Property("housemanList")
                 .HasConversion(converter);

                e.Property("date")
                    .HasColumnType("Date");
                e.Property("shiftslot");
            });


           
            modelBuilder.Entity<PublicAreaDTO>(e =>
            {
                e.HasKey("public_area_id");
                e.Property("public_area_name");
                e.Property("public_area_floor");
                e.Property("public_area_status");
                e.Property("is_facility");
                e.Property("max_pax");
            });



            modelBuilder.Entity<StaffSchedule>(e =>
            {
                e.HasKey("schedule_id");
                e.Property("staff_id");
                e.Property("staff_role");
                e.Property("date")
                .HasColumnType("Date");
                //e.Property("assignment_list");
                e.HasMany(b => b.assignment_list).WithOne(a=>a.staff_schedule);

            });

            modelBuilder.Entity<ItemsRequestedLog>(e =>
            {
                e.HasKey("itemRequestedLogId");
                e.Property("requestId");
                e.Property("itemId");
                e.Property("count");
            });

            modelBuilder.Entity<ItemsForRequest>(e =>
            {
                e.HasKey("itemsForRequestId");
                e.Property("itemName");
                e.Property("itemType");
                e.Property("itemPrice");
            });

            modelBuilder.Entity<MaintenanceIssue>(e =>
            {
                e.HasKey("faultId");
                e.Property("faultDate");
                e.Property("faultLocation");
                e.Property("faultState");
                e.Property("faultDescription");
                e.Property("faultPriority");
                e.Property("faultResolvedDate");
            });

            modelBuilder.Entity<LostAndFound>(e =>
            {
                e.HasKey("lostAndFoundID");
                e.Property("foundDate");
                e.Property("foundLocation");
                e.Property("foundItemState");
                e.Property("foundItemDetails");
                e.Property("foundItemResolvedDate");
                e.Property("guestNo");

            });

            modelBuilder.Entity<RequestDTO>(e =>
            {
                e.HasKey("requestId");
                e.Property("roomNo");
                e.Property("guestNo");
                e.Property("requestDate");
                e.Property("requestState");
                e.Property("requestResolvedDate");
                
            });

            modelBuilder.Entity<LaundryRequestDTO>(e =>
            {
                e.Property("sameDayCollection");
            });

            modelBuilder.Entity<RoomServiceDTO>(e =>
            {
                e.Property("srNotes");
            });

            modelBuilder.Entity<GeneralRequestDTO>(e =>
            {
                e.Property("requestDetails");
            });

            //Seed Data Here to initialise Guest Room table
            modelBuilder.Entity<GuestRoomDTO>().HasData(new GuestRoomDTO(1,101,"Cleaned",1)); //First Row for GuestRoom
			//Seed Data Here to initialise Public Area table
			modelBuilder.Entity<PublicAreaDTO>().HasData(new PublicAreaDTO(1,"Swimming Pool","Cleaned",1,true,10)); //First Row for PublicArea

            //modelBuilder.Entity<RoomAssignment>().ToTable("RoomAssignmentTable");

            //modelBuilder.Entity<Manager>().ToTable("ManagerTable");

            //modelBuilder.Entity<Houseman>().ToTable("HousemanTable");

            //modelBuilder.Entity<RoomAttendant>().ToTable("RoomAttendantTable");

            //Seed Data Here to initialise table
            //Password is 123
            modelBuilder.Entity<Manager>().HasData(new Manager(1,"abc", "abc@abc.com","26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Yue Heng","Manager"));
            modelBuilder.Entity<Manager>().HasData(new Manager(20, "sysadmin", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Yue Heng", "sysadmin"));

            modelBuilder.Entity<Houseman>().HasData(new Houseman(19, "housemantest", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Yue Heng", "Housemen"));

            modelBuilder.Entity<Houseman>().HasData(new Houseman(2, "housemantest2", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Alex", "Housemen"));
            modelBuilder.Entity<Houseman>().HasData(new Houseman(3, "housemantest3", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Nisha", "Housemen"));
            modelBuilder.Entity<Houseman>().HasData(new Houseman(4, "housemantest4", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Karen", "Housemen"));

            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(5, "roomattendenttest", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Yue Heng", "Room Attendant"));

            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(6, "roomattendenttest2", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "James", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(7, "roomattendenttest3", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Caren", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(8, "roomattendenttest4", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Jon", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(9, "roomattendenttest5", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Brian", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(10, "roomattendenttest6", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Thomas", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(11, "roomattendenttest7", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Ahmad", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(12, "roomattendenttest8", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Lam", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(13, "roomattendenttest9", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Ramsey", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(14, "roomattendenttest10", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Kloop", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(15, "roomattendenttest11", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Ole", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(16, "roomattendenttest12", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Jose", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(17, "roomattendenttest13", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Lamar", "Room Attendant"));
            modelBuilder.Entity<RoomAttendant>().HasData(new RoomAttendant(18, "roomattendenttest14", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Franklin", "Room Attendant"));

            modelBuilder.Entity<RoomAssignment>().HasData(new RoomAssignment(1, "complete", 200,1));
            var assignment = new CommonAreaAssignment(2, "complete", "Spa",1);
            modelBuilder.Entity<CommonAreaAssignment>().HasData(assignment);

            var list1 = new List<int>();
            list1.Add(1);
            var list2 = new List<int>();
            list2.Add(1);
            modelBuilder.Entity<StaffShift>().HasData(new StaffShift(1,
				list1, list2, new DateTime(1997, 03, 02).Date,"morning"));

            var xd = new List<Assignment>();
            //xd.Add(assignment);
            var xd1 = new List<int>();
            xd1.Add(1);
            
            var xdd = new StaffSchedule(1, 2, "Housemen", new DateTime(1997, 03, 02).Date, xd);

			modelBuilder.Entity<StaffSchedule>().HasData(xdd);


            modelBuilder.Entity<ItemsRequestedLog>().ToTable("ItemsRequestedLogTable");
            modelBuilder.Entity<ItemsForRequest>().ToTable("ItemsForRequestTable");
            modelBuilder.Entity<LostAndFound>().ToTable("LostAndFoundTable");
            modelBuilder.Entity<MaintenanceIssue>().ToTable("MaintenanceIssueTable");
            modelBuilder.Entity<GeneralRequestDTO>();
            modelBuilder.Entity<LaundryRequestDTO>();
            modelBuilder.Entity<RoomServiceDTO>();
            modelBuilder.Entity<RequestDTO>().HasDiscriminator<string>("Discriminator")
                .HasValue<LaundryRequestDTO>("request_laundry")
                .HasValue<RoomServiceDTO>("request_room")
                .HasValue<GeneralRequestDTO>("request_general");
            modelBuilder.Entity<RequestDTO>().ToTable("RequestTable");
            base.OnModelCreating(modelBuilder);
            //modelBuilder.Entity<LaundryRequestDTO>().HasData(new LaundryRequestDTO(1, 1, 1, System.DateTime.Now, "Open", System.DateTime.Now, true)); //First Row for GuestRoom
            modelBuilder.Entity<LostAndFound>().HasData(new LostAndFound(999, System.DateTime.Now, "301", "Open", "Umbrella"));
            modelBuilder.Entity<LostAndFound>().HasData(new LostAndFound(998, System.DateTime.Now, "201", "Open", "Wallet")); 
            modelBuilder.Entity<LostAndFound>().HasData(new LostAndFound(997, System.DateTime.Now, "101", "Open", "Phone")); 

        }

        public DbSet<PublicAreaDTO> PublicAreas()
        {
            return PublicArea;
        }
        public DbSet<GuestRoomDTO> GuestRooms()
        {
            return GuestRoom;
        }
        public DbSet<CommonAreaAssignment> CommonAreaAssignmentDB()
        {
            return CommonAreaAssignments;
        }
        public DbSet<RoomAssignment> RoomAssignmentDB()
        {
            return RoomAssignments;
        }

        public DbSet<Staff> StaffDB()
        {
            return Staffs;
        }
        public DbSet<StaffShift> StaffShiftDB()
        {
            return StaffShifts;
        }

        public DbSet<StaffSchedule> StaffScheduleDB()
        {
            return StaffSchedules;
        }


        public DbSet<RequestDTO> RequestDB()
        {
            return Request;
        }
        public DbSet<ItemsRequestedLog> ItemsRequestedLogsDB()
        {
            return ItemsRequestedLog;
        }
        public DbSet<MaintenanceIssue> MaintenanceIssueDB()
        {
            return MaintenanceIssue;
        }
        public DbSet<LostAndFound> LostAndFoundDB()
        {
            return LostAndFound;
        }
        public DbSet<ItemsForRequest> ItemsForRequestDB()
        {
            return ItemsForRequest;
        }

        public DbSet<LaundryRequestDTO> LaundryRequestDB()
        {
            return Laundry;
        }

        public DbSet<RoomServiceDTO> RoomServiceDB()
        {
            return RoomService;
        }

        public DbSet<GeneralRequestDTO> GeneralRequestDB()
        {
            return GeneralRequest;
        }
    }
}
