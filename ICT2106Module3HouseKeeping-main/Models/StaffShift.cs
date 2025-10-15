using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace ICT2106Module3.Models
{
    public class StaffShift
    {
        private int shiftid;
        private List<int> roomAttendantList;
        private List<int> housemanList;
        public DateTime date;
        public string shiftslot;


        public StaffShift()
        {

        }
        public StaffShift(int shiftid, List<int> roomAttendantList, List<int> housemanList, DateTime date, string shiftslot)
        {
            this.shiftid = shiftid;
            this.roomAttendantList = roomAttendantList;
            this.housemanList = housemanList;
            this.date = date;
            this.shiftslot = shiftslot;

        }
        public StaffShift(List<int> roomAttendantList, List<int> housemanList, DateTime date, string shiftslot)
        {
            this.roomAttendantList = roomAttendantList;
            this.housemanList = housemanList;
            this.date = date;
            this.shiftslot = shiftslot;

        }

        private void addStaff(int staff_id,string staff_role)
        {
            switch (staff_role)
            {
                case ("Housemen"):
                    housemanList.Add(staff_id);
                    break;
                case ("RoomAttendant"):
                    roomAttendantList.Add(staff_id);
                    break;
            }
        }
        private List<int> getStaffList(string staff_role)
        {
            switch (staff_role)
            {
                case ("Housemen"):
                    return housemanList;

                case ("RoomAttendant"):
                    return roomAttendantList;

            }
            return housemanList;
        }
        private void removeStaff(int staff_id)
        {
            //not implemented yet
        }
        private void setDate(DateTime date_input)
        {
            date = date_input;
        }
        private DateTime getDate()
        {
            return date;
        }
        private void setShiftSlot(string shift)
        {
            shiftslot = shift;
        }
        private string getShiftSlot()
        {
            return shiftslot;
        }
        public List<int> retreiveStaffonDuty(string cmd)
        {
            var staffOnDuty = new List<int>();
            switch (cmd)
            {
                case ("Housemen"):
                    staffOnDuty = getStaffList("Housemen");
                    break;
                case ("RoomAttendant"):
                    staffOnDuty = getStaffList("RoomAttendant");
                    break;
                default:
                    return null;
            }
            return staffOnDuty;
        }
    }
}