using System.Dynamic;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.Net.Http.Headers;

namespace ICT2106Module3.Models
{
    /* Base class from all staffs
    * Implemented by Manager/Room Attendent/Houseman
    * Deals with Open-closed Principle for staff
    * Done by Yue Heng
    */
    public abstract class Staff
    {
        private int staff_id { get; set; }
        private string username { get; set; }
        private string password { get; set; }
        private string email { get; set; }
        private string staff_name { get; set; }
        public string staff_role { get; set; }

        private Staff()
        {

        }
        public Staff(int id, string username, string email, string pw, string name, string role)
        {
            this.staff_id = id;
            this.username = username;
            this.password = pw;
            this.email = email;
            this.staff_name = name;
            this.staff_role = role;
        }
        public Staff(string username, string email, string pw,  string name, string role)
        {
            this.username = username;
            this.password = pw;
            this.email = email;
            this.staff_name = name;
            this.staff_role = role;
        }
        public bool updateStaffDetails(string cmd, string newdetails)
        {
            switch (cmd)
            {
                case "staff_name":
                    this.staff_name = newdetails;
                    return true;
                case "staff_role":
                    this.staff_role = newdetails;
                    return true;
                case "username":
                    this.username = newdetails;
                    return true;
                case "password":
                    this.password = newdetails;
                    return true;
                case "email":
                    this.email = newdetails;
                    return true;
                default:
                    return false;
            }

        }
        public string retrieveStaffDetails(string cmd)
        {

            switch (cmd)
            {
                case "staff_id":
                    return this.staff_id.ToString();
                case "staff_name":
                    return this.staff_name;
                case "staff_role":
                    return this.staff_role;
                case "username":
                    return this.username;
                case "password":
                    return this.password;
                case "email":
                    return this.email;
                default:
                    return "";
            }
        }
    }
}