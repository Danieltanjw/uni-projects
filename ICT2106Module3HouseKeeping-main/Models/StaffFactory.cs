using System.Collections.Generic;
using ICT2106Module3.DataSource;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace ICT2106Module3.Models
{
    /* Factory Creational Pattern Mainly Instantiates Staffs such as:
    * Manager/Houseman/Room Attendents
    * Used by StaffManagement to help construct staff which manipulates staff entity
    * Done by Yue Heng
    */
    public class StaffFactory
    {
        private readonly IStaffGateway _staffGateway;

        public StaffFactory(IStaffGateway staffGateway)
        {
            _staffGateway = staffGateway;
        }
        public Staff createStaff(string username, string email, string password, string Staff_name, string Staff_role)
        {
           
            if (Staff_role == "Manager")
            {
                var staff = new Manager(username, email,password, Staff_name, Staff_role);
                 _staffGateway.insert(staff);
                return staff;
            }
            else if (Staff_role == "Housemen")
            {
                var staff = new Houseman(username, email,password, Staff_name, Staff_role);
                _staffGateway.insert(staff);
                return staff;
            }
            else if (Staff_role == "Room Attendant")
            {
                var staff = new RoomAttendant(username, email,password, Staff_name, Staff_role);
                _staffGateway.insert(staff);
                return staff;
            }
            else
            {
                return null;
            }
        }
        public Staff findStaffbyid(int id)
        {
            return _staffGateway.find(id);
        }
        public List<Staff> findallstaff()
        {
            return _staffGateway.findall();
        }
    }
}