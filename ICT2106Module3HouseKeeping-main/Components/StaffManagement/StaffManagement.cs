using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ICT2106Module3.DataSource;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.StaffManagement
{
    /* 
    * StaffManagement control class to help manipulate and encapsulate Staff entity
    * Done by Yue Heng
    */
    public class StaffManagement : IStaffManagement
    {
        private readonly StaffFactory _staffFactory;
        private readonly IStaffGateway _staffGateway;

        public StaffManagement(StaffFactory StaffFactory, IStaffGateway staffGateway)
        {
            _staffFactory = StaffFactory;
            _staffGateway = staffGateway;
        }


        public bool createStaff(string username, string email,string password, string Staff_name, string Staff_role)
        {
            //SHA256 Hashing for password
            byte[] bytes = Encoding.Unicode.GetBytes(password);
            SHA256Managed hashstring = new SHA256Managed();
            byte[] hash = hashstring.ComputeHash(bytes);
            string hashString = string.Empty;
            foreach (byte x in hash)
            {
                hashString += String.Format("{0:x2}", x);
            }
            try
            {
                _staffFactory.createStaff(username, email,hashString, Staff_name, Staff_role);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        public string retrieveStaffName(int StaffId)
        {
            var staff = _staffFactory.findStaffbyid(StaffId);
            if (staff != null)
            {
                return staff.retrieveStaffDetails("staff_name");
            }
            else
            {
                return null;
            }
        }

        public List<Staff> retrieveAllStaff()
        {
            //fetch from database and add to stafflist
            var result = _staffFactory.findallstaff();
            return result;
        }
        public bool updateStaff(int StaffId, string email, string password, string name, string role)
        {
            //Find Staff
            var staff = _staffFactory.findStaffbyid(StaffId);
            //If not null,
            if (staff != null)
            {

                //Update and tell appContext to update the details
                staff.updateStaffDetails("staff_name", name);
                staff.updateStaffDetails("staff_role", role);

                //SHA256 Hashing for password
                byte[] bytes = Encoding.Unicode.GetBytes(password);
                SHA256Managed hashstring = new SHA256Managed();
                byte[] hash = hashstring.ComputeHash(bytes);
                string hashString = string.Empty;
                foreach (byte x in hash)
                {
                    hashString += String.Format("{0:x2}", x);
                }

                staff.updateStaffDetails("password", hashString);
                staff.updateStaffDetails("email", email);
                return _staffGateway.update();
            }
            else
            {
                return false;
            }

        }

        public bool deleteStaff(int StaffId)
        {
            var staff = _staffFactory.findStaffbyid(StaffId);
            if (staff != null)
            {
                return _staffGateway.delete(staff);
            }
            else
            {
                return false;
            }
        }
    }
}