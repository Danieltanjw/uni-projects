using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.Components.Requests;
using ICT2106Module3.Components.Payment;
using ICT2106Module3.Models;
using System;
using ICT2106Module3.DataSource.RequestMapper;

namespace ICT2106Module3.Components.BarFridge
{
    //This control class shall carry all the drink lists for all 200 rooms
    public class BarFridgeControl : IBarFridge
    {
        private readonly IPricedItem _pricedItem;
        private readonly iPostCharge _postCharge;
        Dictionary<string, Dictionary<string, string>> drinkList;
        public BarFridgeControl(IPricedItem pricedItem, iPostCharge postCharge) {
            _pricedItem = pricedItem;
            _postCharge = postCharge;
        }
        public Dictionary<string, Dictionary<string, string>> barfridgeList()
        {
            drinkList = new Dictionary<string, Dictionary<string, string>>();
            // This is where we call the item from Team 3's interface~
            List<ItemsForRequest> barFridgeItems = _pricedItem.getAllProductDetailsByType("BarFridge");
            for (int i = 0; i < barFridgeItems.Count; i++)
            {
                Dictionary<string, string> tmpDictionary = new Dictionary<string, string>();
                tmpDictionary.Add("Drink Name", barFridgeItems[i].itemName);
                tmpDictionary.Add("Drink Description", barFridgeItems[i].itemName);
                tmpDictionary.Add("Drink Price", barFridgeItems[i].itemPrice.ToString());
                drinkList.Add(barFridgeItems[i].itemName, tmpDictionary);
            }

            /*Dictionary<string, string> tmpDictionary1 = new Dictionary<string, string>();
            Dictionary<string, string> tmpDictionary2 = new Dictionary<string, string>();
            Dictionary<string, string> tmpDictionary3 = new Dictionary<string, string>();
            Dictionary<string, string> tmpDictionary4 = new Dictionary<string, string>();

            tmpDictionary1.Add("Drink Name", "Coke");
            tmpDictionary1.Add("Drink Description", "Coke is a popular drink.");
            tmpDictionary1.Add("Drink Price", "8.00");
            drinkList.Add("Coke", tmpDictionary1);

            tmpDictionary2.Add("Drink Name", "Sprite");
            tmpDictionary2.Add("Drink Description", "Sprite is a fuzzy lemon drink.");
            tmpDictionary2.Add("Drink Price", "8.00");
            drinkList.Add("Sprite", tmpDictionary2);

            tmpDictionary3.Add("Drink Name", "Soju");
            tmpDictionary3.Add("Drink Description", "Drink that make you drunk.");
            tmpDictionary3.Add("Drink Price", "19.90");
            drinkList.Add("Soju", tmpDictionary3);

            tmpDictionary4.Add("Drink Name", "Heineken");
            tmpDictionary4.Add("Drink Description", "Expensive beer, don't buy it!");
            tmpDictionary4.Add("Drink Price", "14.90");
            drinkList.Add("Heineken", tmpDictionary4);*/
            return drinkList;
        }

        //Brandon side (GUI) can be able to call
        public bool sendConsumeDrink(Dictionary<string, int> consumedDrinks, int roomNumber)
        {
            bool isSuccessful = calculateConsume(consumedDrinks, roomNumber);
            return isSuccessful;
        }

        //Internal method to calculate consume drink
        private bool calculateConsume(Dictionary<string, int> consumedDrinks, int roomNumber)
        {
            foreach (var drink in consumedDrinks)
            {
                Dictionary<string, string> tmpDic = drinkList[drink.Key];
                string price = tmpDic["Drink Price"];
                decimal priceValue = decimal.Parse(price);

                string item_name = drink.Key;
                string item_description = tmpDic["Drink Description"];
                int item_quantity = drink.Value;
                decimal subtotal = priceValue * item_quantity;

                //team 7 codes return boolean
                bool isSuccessful = _postCharge.addItem(roomNumber, item_name, item_description, item_quantity, subtotal);
                if (!isSuccessful) {
                    return false;
                }
            }
            return true;
        }
    }
}
