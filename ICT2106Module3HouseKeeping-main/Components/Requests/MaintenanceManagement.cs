using System;
using System.Collections.Generic;
using ICT2106Module3.DataSource.RequestGateway;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Requests
{
    public class MaintenanceManagement : IMaintenance
    {
        private readonly IMaintenanceIssueGateway _MaintenanceIssueGateway;

        public MaintenanceManagement(IMaintenanceIssueGateway MaintenanceIssueGateway)
        {
            //services.AddScoped<IMaintenanceIssueGateway, MaintenanceIssueGateway>(); in Startup.cs
            _MaintenanceIssueGateway = MaintenanceIssueGateway;
        }

        /// <summary>
        /// get all maintenance through db context and convert to a dictionary when values is 
        /// fetched from entity class
        /// </summary>
        /// <returns>Dictionary<faultId, Dictionary<attibuteName, attributeValue>></returns>
        public Dictionary<string, Dictionary<string, string>> getAllMaintenance()
        {
            //entity object fetched from db context
            List<MaintenanceIssue> allMaintenanceIssueObject = _MaintenanceIssueGateway.readAll();

            Dictionary<string, Dictionary<string, string>> allMaintenance = new Dictionary<string, Dictionary<string, string>>();

            foreach (var maintenanceIssueObject in allMaintenanceIssueObject)
            {
                Dictionary<string, string> maintenanceIssueKeyVal = maintenanceIssueObject.getMaintenanceIssue();

                allMaintenance.Add(maintenanceIssueKeyVal["faultId"], maintenanceIssueKeyVal);
            }

            return allMaintenance;
        }

        /// <summary>
        /// get a single maintenance request through db context and convert to a dictionary when values is 
        /// fetched from entity class
        /// </summary>
        /// <param name="faultId">required</param>
        /// <returns>Dictionary<attributeName, attributeValue></returns>
        public Dictionary<string, string> getMaintenance(int faultId)
        {
            //entity
            MaintenanceIssue aMaintenanceObject = _MaintenanceIssueGateway.read(faultId);
            Dictionary<string, string> aMaintenance = aMaintenanceObject.getMaintenanceIssue();

            return aMaintenance;
        }

        /// <summary>
        /// get all maintenance by location through db context and convert to a dictionary when values is 
        /// fetched from entity class
        /// </summary>
        /// <returns>Dictionary<faultId, Dictionary<attibuteName, attributeValue>></returns>
        public Dictionary<string, Dictionary<string, string>> getLocationMaintenance(string faultLocation)
        {
            //entity
            List<MaintenanceIssue> maintenanceIssueByLocationObject = _MaintenanceIssueGateway.readAllByLocation(faultLocation);

            Dictionary<string, Dictionary<string, string>> maintenanceByLocation = new Dictionary<string, Dictionary<string, string>>();

            foreach (var maintenanceIssueObject in maintenanceIssueByLocationObject)
            {
                Dictionary<string, string> maintenanceIssueKeyVal = maintenanceIssueObject.getMaintenanceIssue();

                maintenanceByLocation.Add(maintenanceIssueKeyVal["faultId"], maintenanceIssueKeyVal);
            }

            return maintenanceByLocation;
        }

        /// <summary>
        /// calls when user creates a new maintenance request
        /// </summary>
        /// <param name="faultLocation">Location</param>
        /// <param name="faultDescription">Description</param>
        /// <param name="faultPriority">Priority</param>
        public void createFaultyItem(string faultLocation, string faultDescription, string faultPriority)
        {
            //create obj
            MaintenanceIssue newMaintenance = new MaintenanceIssue();
            newMaintenance = newMaintenance.editMaintenanceIssue(default, faultLocation, default, faultDescription, faultPriority);

            //insert to db
            _MaintenanceIssueGateway.create(newMaintenance);
        }

        /// <summary>
        /// calls when user updates a maintenance request
        /// </summary>
        /// <param name="faultId">Id</param>
        /// <param name="faultState">updated request state</param>
        /// <param name="faultDescription">updated description</param>
        public void updateMaintenance(int faultId, string faultState, string faultDescription)
        {
            //get obj from db
            var maintenanceIssue = _MaintenanceIssueGateway.read(faultId);
            if(maintenanceIssue != null)
            {
                //update obj
                maintenanceIssue.editMaintenanceIssue(faultId, default, faultState, faultDescription, default);

                //update db
                _MaintenanceIssueGateway.update();
            }
        }
    }
}