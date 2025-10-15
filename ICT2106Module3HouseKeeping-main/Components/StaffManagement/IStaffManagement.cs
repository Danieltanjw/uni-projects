using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.StaffManagement
{
    public interface IStaffManagement
    {
        public bool  createStaff(string username, string email,string password,string Staff_name, string Staff_role);
        public string retrieveStaffName(int StaffId);
        public List<Staff> retrieveAllStaff();
        public bool updateStaff(int StaffId, string email, string password, string name, string role);
        public bool deleteStaff(int StaffId);

        
    }
}
