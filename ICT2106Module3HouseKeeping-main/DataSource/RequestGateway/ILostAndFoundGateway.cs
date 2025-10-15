using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.RequestGateway
{
    public interface ILostAndFoundGateway
    {
        public void create(LostAndFound lostAndFound);
        public LostAndFound read(int lostAndFoundId);
        public List<LostAndFound> readAll();
        public List<LostAndFound> readReportedMissing();
        public List<LostAndFound> readFoundItem();
        public void update();
    }
}

