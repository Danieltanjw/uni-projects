namespace ICT2106Module3.Models
{
    /* Derived class from Staff
    * Class to represent Room Attendents
    * Deals with Open-closed Principle for staff for further expansion if needed for Room Attendents
    * Done by Yue Heng
    */
    public class RoomAttendant:Staff
    {

        public RoomAttendant(int staff_id, string username, string email,string password, string staff_name, string staff_role)
            : base(staff_id, username, email,password, staff_name, staff_role)
        {

        }
        public RoomAttendant(string username, string email,string password, string staff_name, string staff_role) 
            : base(username, email, password, staff_name, staff_role)
        {

        }
    }
}