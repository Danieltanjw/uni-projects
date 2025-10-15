using ICT2106Module3.Models;
using System.Collections.Generic;


namespace ICT2106Module3.Components.Count
{
    public interface IStatusCount
    {
        public int countStatus(string cleaningStatus, Dictionary<string, Dictionary<string, string>> allRooms);
    }
}
