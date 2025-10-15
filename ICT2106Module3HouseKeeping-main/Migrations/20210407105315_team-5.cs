using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ICT2106Module3.Migrations
{
    public partial class team5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GuestRoom",
                columns: table => new
                {
                    guest_room_id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    guest_room_name = table.Column<int>(nullable: false),
                    guest_room_status = table.Column<string>(nullable: true),
                    guest_room_floor = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuestRoom", x => x.guest_room_id);
                });

            migrationBuilder.CreateTable(
                name: "ItemsForRequestTable",
                columns: table => new
                {
                    itemsForRequestId = table.Column<string>(nullable: false),
                    itemName = table.Column<string>(nullable: true),
                    itemType = table.Column<string>(nullable: true),
                    itemPrice = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsForRequestTable", x => x.itemsForRequestId);
                });

            migrationBuilder.CreateTable(
                name: "ItemsRequestedLogTable",
                columns: table => new
                {
                    itemRequestedLogId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    requestId = table.Column<int>(nullable: false),
                    itemId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsRequestedLogTable", x => x.itemRequestedLogId);
                });

            migrationBuilder.CreateTable(
                name: "LostAndFoundTable",
                columns: table => new
                {
                    lostAndFoundID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    foundDate = table.Column<DateTime>(nullable: false),
                    foundLocation = table.Column<string>(nullable: true),
                    foundItemState = table.Column<string>(nullable: true),
                    foundItemDetails = table.Column<string>(nullable: true),
                    foundItemResolvedDate = table.Column<DateTime>(nullable: false),
                    guestNo = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LostAndFoundTable", x => x.lostAndFoundID);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceIssueTable",
                columns: table => new
                {
                    faultId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    faultDate = table.Column<DateTime>(nullable: false),
                    faultLocation = table.Column<string>(nullable: true),
                    faultState = table.Column<string>(nullable: true),
                    faultDescription = table.Column<string>(nullable: true),
                    faultPriority = table.Column<string>(nullable: true),
                    faultResolvedDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceIssueTable", x => x.faultId);
                });

            migrationBuilder.CreateTable(
                name: "PublicArea",
                columns: table => new
                {
                    public_area_id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    public_area_name = table.Column<string>(nullable: true),
                    public_area_floor = table.Column<int>(nullable: false),
                    public_area_status = table.Column<string>(nullable: true),
                    is_facility = table.Column<bool>(nullable: false),
                    max_pax = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicArea", x => x.public_area_id);
                });

            migrationBuilder.CreateTable(
                name: "RequestTable",
                columns: table => new
                {
                    requestId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    roomNo = table.Column<int>(nullable: false),
                    guestNo = table.Column<int>(nullable: false),
                    requestDate = table.Column<DateTime>(nullable: false),
                    requestState = table.Column<string>(nullable: true),
                    requestResolvedDate = table.Column<DateTime>(nullable: false),
                    Discriminator = table.Column<string>(nullable: false),
                    requestDetails = table.Column<string>(nullable: true),
                    sameDayCollection = table.Column<bool>(nullable: true),
                    srNotes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTable", x => x.requestId);
                });

            migrationBuilder.CreateTable(
                name: "Staffs",
                columns: table => new
                {
                    staff_id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    username = table.Column<string>(nullable: true),
                    password = table.Column<string>(nullable: true),
                    email = table.Column<string>(nullable: true),
                    staff_name = table.Column<string>(nullable: true),
                    staff_role = table.Column<string>(nullable: true),
                    Discriminator = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staffs", x => x.staff_id);
                });

            migrationBuilder.CreateTable(
                name: "StaffSchedules",
                columns: table => new
                {
                    schedule_id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    staff_id = table.Column<int>(nullable: false),
                    staff_role = table.Column<string>(nullable: true),
                    date = table.Column<DateTime>(type: "Date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffSchedules", x => x.schedule_id);
                });

            migrationBuilder.CreateTable(
                name: "StaffShifts",
                columns: table => new
                {
                    shiftid = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    date = table.Column<DateTime>(type: "Date", nullable: false),
                    housemanList = table.Column<string>(nullable: true),
                    roomAttendantList = table.Column<string>(nullable: true),
                    shiftslot = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffShifts", x => x.shiftid);
                });

            migrationBuilder.CreateTable(
                name: "Assignment",
                columns: table => new
                {
                    assignment_id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status = table.Column<string>(nullable: true),
                    schedule_id = table.Column<int>(nullable: false),
                    staff_scheduleschedule_id = table.Column<int>(nullable: true),
                    Discriminator = table.Column<string>(nullable: false),
                    area_name = table.Column<string>(nullable: true),
                    roomid = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assignment", x => x.assignment_id);
                    table.ForeignKey(
                        name: "FK_Assignment_StaffSchedules_staff_scheduleschedule_id",
                        column: x => x.staff_scheduleschedule_id,
                        principalTable: "StaffSchedules",
                        principalColumn: "schedule_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Assignment",
                columns: new[] { "assignment_id", "Discriminator", "schedule_id", "staff_scheduleschedule_id", "status", "area_name" },
                values: new object[] { 2, "CommonAreaAssignment", 1, null, "complete", "Spa" });

            migrationBuilder.InsertData(
                table: "Assignment",
                columns: new[] { "assignment_id", "Discriminator", "schedule_id", "staff_scheduleschedule_id", "status", "roomid" },
                values: new object[] { 1, "RoomAssignment", 1, null, "complete", 200 });

            migrationBuilder.InsertData(
                table: "GuestRoom",
                columns: new[] { "guest_room_id", "guest_room_floor", "guest_room_name", "guest_room_status" },
                values: new object[] { 1, 1, 101, "Cleaned" });

            migrationBuilder.InsertData(
                table: "PublicArea",
                columns: new[] { "public_area_id", "is_facility", "max_pax", "public_area_floor", "public_area_name", "public_area_status" },
                values: new object[] { 1, true, 10, 1, "Swimming Pool", "Cleaned" });

            migrationBuilder.InsertData(
                table: "StaffSchedules",
                columns: new[] { "schedule_id", "date", "staff_id", "staff_role" },
                values: new object[] { 1, new DateTime(1997, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Housemen" });

            migrationBuilder.InsertData(
                table: "StaffShifts",
                columns: new[] { "shiftid", "date", "housemanList", "roomAttendantList", "shiftslot" },
                values: new object[] { 1, new DateTime(1997, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "1", "1", "morning" });

            migrationBuilder.InsertData(
                table: "Staffs",
                columns: new[] { "staff_id", "Discriminator", "email", "password", "staff_name", "staff_role", "username" },
                values: new object[,]
                {
                    { 4, "Houseman", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Karen", "Housemen", "housemantest4" },
                    { 18, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Franklin", "Room Attendant", "roomattendenttest14" },
                    { 17, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Lamar", "Room Attendant", "roomattendenttest13" },
                    { 16, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Jose", "Room Attendant", "roomattendenttest12" },
                    { 15, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Ole", "Room Attendant", "roomattendenttest11" },
                    { 14, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Kloop", "Room Attendant", "roomattendenttest10" },
                    { 13, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Ramsey", "Room Attendant", "roomattendenttest9" },
                    { 12, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Lam", "Room Attendant", "roomattendenttest8" },
                    { 11, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Ahmad", "Room Attendant", "roomattendenttest7" },
                    { 10, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Thomas", "Room Attendant", "roomattendenttest6" },
                    { 9, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Brian", "Room Attendant", "roomattendenttest5" },
                    { 8, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Jon", "Room Attendant", "roomattendenttest4" },
                    { 19, "Houseman", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Yue Heng", "Housemen", "housemantest" },
                    { 6, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "James", "Room Attendant", "roomattendenttest2" },
                    { 5, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Yue Heng", "Room Attendant", "roomattendenttest" },
                    { 2, "Houseman", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Alex", "Housemen", "housemantest2" },
                    { 20, "Manager", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Yue Heng", "sysadmin", "sysadmin" },
                    { 1, "Manager", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Yue Heng", "Manager", "abc" },
                    { 3, "Houseman", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Nisha", "Housemen", "housemantest3" },
                    { 7, "RoomAttendant", "abc@abc.com", "26d6a8ad97c75ffc548f6873e5e93ce475479e3e1a1097381e54221fb53ec1d2", "Caren", "Room Attendant", "roomattendenttest3" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Assignment_staff_scheduleschedule_id",
                table: "Assignment",
                column: "staff_scheduleschedule_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Assignment");

            migrationBuilder.DropTable(
                name: "GuestRoom");

            migrationBuilder.DropTable(
                name: "ItemsForRequestTable");

            migrationBuilder.DropTable(
                name: "ItemsRequestedLogTable");

            migrationBuilder.DropTable(
                name: "LostAndFoundTable");

            migrationBuilder.DropTable(
                name: "MaintenanceIssueTable");

            migrationBuilder.DropTable(
                name: "PublicArea");

            migrationBuilder.DropTable(
                name: "RequestTable");

            migrationBuilder.DropTable(
                name: "Staffs");

            migrationBuilder.DropTable(
                name: "StaffShifts");

            migrationBuilder.DropTable(
                name: "StaffSchedules");
        }
    }
}
