using System;
using System.Collections.Generic;
using System.Linq;
using ICT2106Module3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.DependencyInjection;

namespace ICT2106Module3.DataSource.RequestGateway
{
    public class MaintenanceIssueGateway: IMaintenanceIssueGateway
    {
        private readonly IHouseKeepingDB _appContext;

        public MaintenanceIssueGateway(IHouseKeepingDB appContext)
        {
            _appContext = appContext;
        }

        /// <summary>
        /// calls to create a row in db context
        /// </summary>
        /// <param name="maintenanceIssue">entity object</param>
        public void create(MaintenanceIssue maintenanceIssue)
        {
            _appContext.MaintenanceIssueDB().Add(maintenanceIssue);
            _appContext.SaveChanges();
        }

        /// <summary>
        /// fetch a row of record from db context
        /// </summary>
        /// <param name="faultId">Id</param>
        /// <returns>MaintenanceIssue object</returns>
        public MaintenanceIssue read(int faultId)
        {
            return _appContext.MaintenanceIssueDB().Find(faultId);
        }

        /// <summary>
        /// read all rows from db context
        /// </summary>
        /// <returns>List<MaintenanceIssue></returns>
        public List<MaintenanceIssue> readAll()
        {
            return _appContext.MaintenanceIssueDB().ToList();
        }

        /// <summary>
        /// read all rows from db context if the location is met
        /// </summary>
        /// <param name="faultLocation">location</param>
        /// <returns>List<MaintenanceIssue></returns>
        public List<MaintenanceIssue> readAllByLocation(string faultLocation)
        {
            return _appContext.MaintenanceIssueDB()
                .FromSqlRaw<MaintenanceIssue>($"SELECT * from Maintenance WHERE faultLocation = '{faultLocation}'")
                .ToList();
        }

        /// <summary>
        /// db is update by tracking the different in the object before this method is called
        /// </summary>
        public void update()
        {
            _appContext.SaveChanges();
        }
    }
}