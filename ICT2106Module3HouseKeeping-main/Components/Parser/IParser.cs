using ICT2106Module3.Models;
using System.Collections.Generic;


namespace ICT2106Module3.Components.Parser
{
    public interface IParser
    {
        public object search(string name);
        public bool updateCleaningStatus(string name, string status);
        public Dictionary<string, Dictionary<string, string>> getAllDetails();
        public int countStatus(string cleaningStatus);
    }
}
