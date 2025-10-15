using System;
using System.Collections.Generic;
using System.Linq;
using ICT2106Module3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.DependencyInjection;

namespace ICT2106Module3.DataSource
{
    /* Staff Gateway
    * Uses HousekeepingDB to connect to database
    * Helps to retrieve the Staff data for the Staff factory to instantiate
    * Done by Yue Heng
    */
    public class StaffGateway : IStaffGateway
    {
        private readonly IHouseKeepingDB _appContext;

        public StaffGateway(IHouseKeepingDB appContext)
        {
            _appContext = appContext;
        }

        public bool insert(Staff staff)
        {
            try
            {
                _appContext.StaffDB().Add(staff);
                _appContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Staff find(int id)
        {
            try
            {
                return _appContext.StaffDB().Find(id);
            }
            catch{
                return null;
            }
           
        }
        public List<Staff> findall()
        {
            var stafflist = _appContext.StaffDB().ToList();
            return stafflist;
        }
        public List<Staff> findAllHousemen()
        {
            return _appContext.StaffDB().Where(p => p.staff_role == "Housemen").ToList();
        }
        public List<Staff> findAllRoomAttendant()
        {
           return _appContext.StaffDB().Where(p => p.staff_role == "Room Attendant").ToList();
        }
        public bool update()
        {
            _appContext.SaveChanges();
            return true;
        }

        public bool delete(Staff staff)
        {
            try
            {
                _appContext.StaffDB().Attach(staff);
                _appContext.StaffDB().Remove(staff);
                _appContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
            
          
        }
    }
}