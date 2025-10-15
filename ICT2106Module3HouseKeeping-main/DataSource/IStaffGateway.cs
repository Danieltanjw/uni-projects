using System;
using System.Collections.Generic;
using System.IO.Enumeration;
using ICT2106Module3.Models;
using Microsoft.EntityFrameworkCore;

namespace ICT2106Module3.DataSource
{
    public interface IStaffGateway
    {
        public bool insert(Staff staff);
        public Staff find(int id);
        public List<Staff> findall();
        public List<Staff> findAllHousemen();
        public List<Staff> findAllRoomAttendant();
        public bool update();
        public bool delete(Staff staff);
    }
}