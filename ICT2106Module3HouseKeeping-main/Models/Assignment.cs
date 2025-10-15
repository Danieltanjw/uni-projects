using System.ComponentModel.DataAnnotations.Schema;

namespace ICT2106Module3.Models
{
    /* Base class for assignments such as
    * Room Assignments and Common Area Assignments
    * All assignments must be mapped to a staffschedule
    * Done by Yue Heng
    */
    public abstract class Assignment
    {
        private int assignment_id { get; set; }
        private string status { get; set; }

        [ForeignKey("StaffSchedule")]
        public int schedule_id { get; set; }
        public StaffSchedule staff_schedule { get; set; }
        public Assignment()
        {

        }
        public Assignment(int assignment_id, string status, int schedule_id)
        {
            this.assignment_id = assignment_id;
            this.status = status;
            this.schedule_id = schedule_id;
        }
        public Assignment(string status)
        {
            this.status = status;
        }
        public bool updatestatus()
        {
            if (this.status == "assigned")
            {
                this.status = "pending";
            }
            else if (this.status == "pending")
            {
                this.status = "complete";
            }
            else
            {
                return false;
            }
            return true;
        }
        public string retrieveAssignmentDetails(string cmd)
        {
            if (cmd == "id")
            {
                return this.assignment_id.ToString();
            }
            else if (cmd == "status")
            {
                return this.status;
            }
            else
            {
                return null;
            }
        }
        public abstract string retrieveIdentifier();
    }
}