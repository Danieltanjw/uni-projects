using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.Components.PublicAreas
{
    public interface IFacility { 
        public Dictionary<string, Dictionary<string, string>> getAllFacilityResults();
    }
}
