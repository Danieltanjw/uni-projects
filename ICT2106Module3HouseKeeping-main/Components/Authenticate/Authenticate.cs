using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ICT2106Module3.Components.Authenticate
{
    /* 
    * Authenticate control class to authenticate a user
    * By right should be done by Module 1 but as Inter module integration is not possible
    * Tried to implement as close as to their design as possible
    * Uses the same hashing method as their Module 1
    * Done by Yue Heng
    */
    public class Authenticate : IAuthenticate
    {
        private readonly IHouseKeepingDB _appContext;

        public Authenticate(IHouseKeepingDB appContext)
        {
            _appContext = appContext;
        }
        Staff IAuthenticate.authenticateLogin(string username, string password)
        {
            //SHA256 Hashing for password
            byte[] bytes = Encoding.Unicode.GetBytes(password);
            SHA256Managed hashstring = new SHA256Managed();
            byte[] hash = hashstring.ComputeHash(bytes);
            string hashString = string.Empty;
            foreach (byte x in hash)
            {
                hashString += String.Format("{0:x2}", x);
            }

            Staff staff = null;

            staff = _appContext.StaffDB()
                        .FromSqlRaw<Staff>($"Select * from Staffs WHERE password = '{hashString}' AND username = '{username}'")
                        .FirstOrDefault();

            /*if (staff != null) return staff;

            staff = _appContext.RoomAttendantDB()
                .FromSqlRaw<RoomAttendant>($"Select * from RoomAttendantTable WHERE password = '{hashString}' AND username = '{username}'")
                .FirstOrDefault();

            if (staff != null) return staff;

            staff = _appContext.HousemanDB()
                .FromSqlRaw<Houseman>($"Select * from HousemanTable WHERE password = '{hashString}' AND username = '{username}'")
                .FirstOrDefault();

            if (staff != null) return staff;*/

            return staff;
        }
    }
}