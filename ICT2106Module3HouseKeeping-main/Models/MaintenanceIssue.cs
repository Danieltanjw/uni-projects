using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ICT2106Module3.Models
{
    public class MaintenanceIssue
    {
        [Key]
        private int faultId { get; set; }
        private DateTime faultDate { get; set; }
        private string faultLocation { get; set; }
        private string faultState { get; set; }
        private string faultDescription { get; set; }
        private string faultPriority { get; set; }
        private DateTime faultResolvedDate { get; set; }

        //instantiation
        public MaintenanceIssue(){}

        //creating object
        private MaintenanceIssue(int faultId, DateTime faultDate, string faultLocation, string faultState, 
            string faultDescription, string faultPriority, DateTime faultResolvedDate)
        {
            this.faultId = faultId;
            this.faultDate = faultDate;
            this.faultLocation = faultLocation;
            this.faultState = faultState;
            this.faultDescription = faultDescription;
            this.faultPriority = faultPriority;
            this.faultResolvedDate = faultResolvedDate;
        }

        /// <summary>
        /// handles per attributes update so that EF core .update can track
        /// </summary>
        /// <param name="cmd">attributeName</param>
        /// <param name="newData">new attributeValue</param>
        private void updateMaintenanceIssue(string cmd, string newData)
        {
            switch(cmd)
            {
                case "faultDate":
                    this.faultDate = DateTime.Parse(newData);
                    break;
                case "faultLocation":
                    this.faultLocation = newData;
                    break;
                case "faultState":
                    this.faultState = newData;
                    break;
                case "faultDescription":
                    this.faultDescription = newData;
                    break;
                case "faultPriority":
                    this.faultPriority = newData;
                    break;
                case "faultResolvedDate":
                    this.faultResolvedDate = DateTime.Parse(newData);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// option 1: creates new MaintenanceIssue
        /// option 2: updates MaintenanceIssue if faultId is provided
        /// option 3: updates and closed MaintenanceIssue if faultId is provided
        /// and faultState is "Closed"
        /// option 4: cancel MaintenanceIssue if faultId is provided
        /// and faultState is "Cancelled"
        /// </summary>
        /// <param name="faultId">Id not required for create new Maintenance, else: default</param>
        /// <param name="faultLocation">used for create maintenance request only, else: default</param>
        /// <param name="faultState">state of the request</param>
        /// <param name="faultDescription">updates the description field of the maintenance request</param>
        /// <param name="faultPriority">pirority of maintenance request for new Maintenace request, else: default</param>
        /// <returns>MaintenanceIssue object</returns>
        public MaintenanceIssue editMaintenanceIssue(int faultId, string faultLocation,
            string faultState, string faultDescription, string faultPriority)
        {
            if (faultId != default && faultState == "Cancelled" && faultLocation == default)
            {
                updateMaintenanceIssue("faultState", faultState);
                return this;
            }
            else if (faultId != default && faultState != "Closed")
            {
                //+ updateMaintenance(int faultId, string faultState, string faultDescription)
                updateMaintenanceIssue("faultState", faultState);
                updateMaintenanceIssue("faultDescription", faultDescription);

                return this;
            }
            else if (faultId != default && faultState == "Closed")
            {
                updateMaintenanceIssue("faultState", faultState);
                updateMaintenanceIssue("faultDescription", faultDescription);
                updateMaintenanceIssue("faultResolvedDate", DateTime.Now.ToString());

                return this;
            }
            else
            {
                //+ createFaultyItem(string faultLocation, string faultDescription, string faultPriority)
                MaintenanceIssue newMaintenance = new MaintenanceIssue(default,
                    DateTime.Now, faultLocation, "Open", faultDescription,
                    faultPriority, default);
                return newMaintenance;
            }
        }

        /// <summary>
        /// get a particular MaintenanceIssue according to filter at EF core db context
        /// </summary>
        /// <returns>Dictionary<attributeName, attributeValue></returns>
        public Dictionary<string, string> getMaintenanceIssue()
        {
            Dictionary<string, string> allMaintenanceIssue = new Dictionary<string, string>();
            allMaintenanceIssue.Add("faultId", this.faultId.ToString());
            allMaintenanceIssue.Add("faultDate", this.faultDate.ToString());
            allMaintenanceIssue.Add("faultLocation", this.faultLocation.ToString());
            allMaintenanceIssue.Add("faultState", this.faultState.ToString());
            allMaintenanceIssue.Add("faultDescription", this.faultDescription.ToString());
            allMaintenanceIssue.Add("faultPriority", this.faultPriority.ToString());
            allMaintenanceIssue.Add("faultResolvedDate", this.faultResolvedDate.ToString());

            return allMaintenanceIssue;
        }
    }
}
