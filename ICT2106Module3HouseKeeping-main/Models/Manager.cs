namespace ICT2106Module3.Models
{
    public class Manager : Staff
    {
        /* Derived class from Staff
        * Class to represent Managers
        * Deals with Open-closed Principle for staff for further expansion if needed for Manager
        * Done by Yue Heng
        */
        public Manager(int staff_id, string username, string email, string password, string staff_name, string staff_role) 
            : base(staff_id, username, email, password, staff_name, staff_role)
        {

        }
        public Manager(string username, string email, string password, string staff_name, string staff_role) 
            : base(username, email, password,  staff_name, staff_role)
        {

        }
       
    }
}