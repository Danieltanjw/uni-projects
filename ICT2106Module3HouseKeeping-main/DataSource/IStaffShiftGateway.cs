using System;
using ICT2106Module3.Models;

namespace ICT2106Module3.DataSource
{
    public interface IStaffShiftGateway
    {
        public bool insert(StaffShift staffShift);
        public StaffShift find(DateTime date, string shiftslot);
        public bool update();
        public void delete(DateTime date, string shiftslot);

    }
}