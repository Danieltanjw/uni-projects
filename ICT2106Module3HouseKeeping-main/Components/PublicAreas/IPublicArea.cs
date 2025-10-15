using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.DataSource.PublicAreaGateway;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.PublicAreas
{
    public interface IPublicArea
    {
        public Dictionary<string, string> searchPublicArea(string public_area_name);
        public Dictionary<string, Dictionary<string, string>> getAllPublicAreaDetail();
        public Dictionary<string, Dictionary<string, string>> getAllFacilityResults();
        public bool doAction(string public_area_name, string status);
    }
}
