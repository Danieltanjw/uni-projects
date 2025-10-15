using System;
using System.Linq;
using ICT2106Module3.Models;
using Microsoft.EntityFrameworkCore;

namespace ICT2106Module3.DataSource
{
    /* StaffShift Gateway
    * Uses HousekeepingDB to connect to database
    * Helps to retrieve all staffshifts data to be instantiated by Schedulebuilder
    * Done by Yue Heng
    */
    public class StaffShiftGateway:IStaffShiftGateway
    {
        private readonly IHouseKeepingDB _appContext;

        public StaffShiftGateway(IHouseKeepingDB appContext)
        {
            _appContext = appContext;
        }
        public bool insert(StaffShift staffShift)
        {
            _appContext.StaffShiftDB().Add(staffShift);
            _appContext.SaveChanges();
            return true;
        }

        public StaffShift find(DateTime date, string shiftslot)
        {
            var staffshift = _appContext.StaffShiftDB().
               FirstOrDefault(shift => shift.shiftslot == shiftslot && shift.date == date);

            return staffshift;
        }

        public bool update()
        {
            _appContext.SaveChanges();
            return true;
        }

        public void delete(DateTime date, string shiftslot)
        {
            var staffshift = _appContext.StaffShiftDB()
                .FromSqlRaw<StaffShift>($"Select * from StaffShifts WHERE date = '{date}' AND shiftslot = '{shiftslot}'")
                .FirstOrDefault();

            _appContext.StaffShiftDB().Attach(staffshift);
            _appContext.StaffShiftDB().Remove(staffshift);
            _appContext.SaveChanges();
        }
    }
}