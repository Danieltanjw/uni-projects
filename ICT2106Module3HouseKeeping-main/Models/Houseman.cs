namespace ICT2106Module3.Models
{
    /* Derived class from Staff
    * Class to represent houseman
    * Deals with Open-closed Principle for staff for further expansion if needed for houseman
    * Done by Yue Heng
    */
    public class Houseman : Staff
    {
        public Houseman(int staff_id, string username, string email, string password, string staff_name, string staff_role) 
            : base(staff_id, username, email, password, staff_name, staff_role)
        {

        }
        public Houseman(string username, string email, string password, string staff_name, string staff_role) : 
            base(username, email, password, staff_name, staff_role)
        {

        }
    }
}