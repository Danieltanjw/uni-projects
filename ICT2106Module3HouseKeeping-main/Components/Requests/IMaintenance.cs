using System;
using System.Collections.Generic;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Requests
{
    public interface IMaintenance
    {
        /// <summary>
        /// get all maintenance through db context and convert to a dictionary when values is 
        /// fetched from entity class
        /// </summary>
        /// <returns>Dictionary<faultId, Dictionary<attibuteName, attributeValue>></returns>
        public Dictionary<string, Dictionary<string, string>> getAllMaintenance();

        /// <summary>
        /// get a single maintenance request through db context and convert to a dictionary when values is 
        /// fetched from entity class
        /// </summary>
        /// <param name="faultId">required</param>
        /// <returns>Dictionary<attributeName, attributeValue></returns>
        public Dictionary<string, string> getMaintenance(int faultId);

        /// <summary>
        /// get all maintenance by location through db context and convert to a dictionary when values is 
        /// fetched from entity class
        /// </summary>
        /// <returns>Dictionary<faultId, Dictionary<attibuteName, attributeValue>></returns>
        public Dictionary<string, Dictionary<string, string>> getLocationMaintenance(string faultLocation);

        /// <summary>
        /// calls when user creates a new maintenance request
        /// </summary>
        /// <param name="faultLocation">Location</param>
        /// <param name="faultDescription">Description</param>
        /// <param name="faultPriority">Priority</param>
        public void createFaultyItem(string faultLocation, string faultDescription, string faultPriority);

        /// <summary>
        /// calls when user updates a maintenance request
        /// </summary>
        /// <param name="faultId">Id</param>
        /// <param name="faultState">updated request state</param>
        /// <param name="faultDescription">updated description</param>
        public void updateMaintenance(int faultId, string faultState, string faultDescription);
    }
}