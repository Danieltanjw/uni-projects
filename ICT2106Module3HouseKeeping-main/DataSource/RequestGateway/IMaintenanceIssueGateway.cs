using System.Collections.Generic;
using ICT2106Module3.Models;

namespace ICT2106Module3.DataSource.RequestGateway
{
    public interface IMaintenanceIssueGateway
    {
        /// <summary>
        /// calls to create a row in db context
        /// </summary>
        /// <param name="maintenanceIssue">entity object</param>
        public void create(MaintenanceIssue maintenanceIssue);

        /// <summary>
        /// fetch a row of record from db context
        /// </summary>
        /// <param name="faultId">Id</param>
        /// <returns>MaintenanceIssue object</returns>
        public MaintenanceIssue read(int faultId);

        /// <summary>
        /// read all rows from db context
        /// </summary>
        /// <returns>List<MaintenanceIssue></returns>
        public List<MaintenanceIssue> readAll();

        /// <summary>
        /// read all rows from db context if the location is met
        /// </summary>
        /// <param name="faultLocation">location</param>
        /// <returns>List<MaintenanceIssue></returns>
        public List<MaintenanceIssue> readAllByLocation(string faultLocation);

        /// <summary>
        /// db is update by tracking the different in the object before this method is called
        /// </summary>
        public void update();
    }
}