using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.VisualBasic.CompilerServices;

namespace ICT2106Module3.Models
{
    public class StaffSchedule
    {
        public int schedule_id { get; set; }
        public int staff_id { get; set; }
        public string staff_role { get; set; }
        public DateTime date { get; set; }
        public List<Assignment> assignment_list { get; set; }

        public StaffSchedule()
        {

        }
        public StaffSchedule(int schedule_id, int staff_id, string staff_role, DateTime date, List<Assignment> assignment_list)
        {
            this.schedule_id = schedule_id;
            this.staff_id = staff_id;
            this.staff_role = staff_role;
            this.date = date;
            this.assignment_list = assignment_list;
        }
        public StaffSchedule(int staff_id, string staff_role, DateTime date, List<Assignment> assignment_list)
        {
            this.staff_id = staff_id;
            this.staff_role = staff_role;
            this.date = date;
            this.assignment_list = assignment_list;
        }

        public bool addAssignment(Assignment assignment)
        {
            assignment_list.Add(assignment);
            return true;
        }
        public bool delAssignmentfromList(int assignment_id)
        {
            return true;
        }
        public List<Assignment> retrieveAssignments()
        {
            return assignment_list;
        }
        public int retrieveWorkload()
        {
            return assignment_list.Count();
        }

    }
}