using System;


namespace ICT2106Module3.Components.Payment
{
    public class PostCharge : iPostCharge
    {
        bool iPostCharge.addItem(int roomID, string itemName, string itemDesc, int itemQnty, decimal itemPrice)
        {
            Console.WriteLine("RoomID : " + roomID);
            Console.WriteLine("itemName : " + itemName);
            Console.WriteLine("itemDesc : " + itemDesc);
            Console.WriteLine("itemQnty : " + itemQnty);
            Console.WriteLine("itemPrice : " + itemPrice);
            return true;
        }

        decimal iPostCharge.calculateTotal()
        {
            throw new NotImplementedException();
        }

        void iPostCharge.removeItem(int id, int itemID)
        {
            throw new NotImplementedException();
        }
    }
}
