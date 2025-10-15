using System;
using System.Collections.Generic;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Requests
{
    public interface ILostAndFound
    {
        public void createLostAndFoundItem(LostAndFound lostAndFound);

        public void updateLostAndFoundItem(LostAndFound lostAndFound);

        public List<LostAndFound> getAllLostItems();

        public List<LostAndFound> getAllFoundItems();

        public LostAndFound getLostItem(int foundItemId);
    }
}