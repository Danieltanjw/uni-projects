

namespace ICT2106Module3.Components.Payment
{
    public interface iPostCharge
    {
        bool addItem(int roomID, string itemName, string itemDesc, int itemQnty, decimal itemPrice);
        void removeItem(int id, int itemID);
        decimal calculateTotal();
    }
}
