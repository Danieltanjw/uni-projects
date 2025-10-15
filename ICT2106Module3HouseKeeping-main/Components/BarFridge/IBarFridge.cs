
using System;
using System.Collections.Generic;

namespace ICT2106Module3.Components.BarFridge
{
    public interface IBarFridge
    {

        public Dictionary<string, Dictionary<string, string>> barfridgeList();
        public bool sendConsumeDrink(Dictionary<string, int> drinkDetails, int roomNumber);

    }
}
