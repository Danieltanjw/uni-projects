using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Components.GuestRooms;
using System.ComponentModel.DataAnnotations;

namespace ICT2106Module3.ViewModels
{
    public class BarFridgeViewModel
    {
        public int drink_ID { get; set; }
        public string drink_name { get; set; }
        public string drink_description { get; set; }
      
        public string drink_price { get; set; }
        public int consumed_drink_quantity { get; set; }
     
        public string drink_total_price { get; set; }

        //  public ConsumedDrinks consumedDrinkList;
       
        /*  public BarFridgeViewModel(ConsumedDrinks consumedDrinkList){
              this.consumedDrinkList = consumedDrinkList;
          }*/
        public BarFridgeViewModel(int drink_ID, string drink_name, string drink_description, string drink_price, int consumed_drink_quantity , string drink_total_price)
        {
            this.drink_ID = drink_ID;
            this.drink_name = drink_name;
            this.drink_description = drink_description;
            this.drink_price = drink_price;
            this.consumed_drink_quantity = consumed_drink_quantity;
            this.drink_total_price = drink_total_price;
        }

    }
}