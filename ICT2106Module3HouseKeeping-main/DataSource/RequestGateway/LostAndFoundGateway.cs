using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.RequestGateway
{
    public class LostAndFoundGateway:ILostAndFoundGateway
    {
        private readonly IHouseKeepingDB _appContext;

        public LostAndFoundGateway(IHouseKeepingDB appContext)
        {
            _appContext = appContext;
        }

        public void create(LostAndFound lostAndFound)
        {
            _appContext.LostAndFoundDB().Add(lostAndFound);
            _appContext.SaveChanges();
            Console.WriteLine("new item entry created");
        }

        public LostAndFound read(int lostAndFoundId)
        {
            return _appContext.LostAndFoundDB().Find(lostAndFoundId);
        }

        public List<LostAndFound> readAll()
        {
            return _appContext.LostAndFoundDB().ToList();
        }
        
        public List<LostAndFound> readReportedMissing()
        {
            return _appContext.LostAndFoundDB().Where(b => b.guestNo.HasValue).ToList();
        }

        public List<LostAndFound> readFoundItem()
        {
            return _appContext.LostAndFoundDB().Where(b => b.guestNo == null).ToList();
        }

        public void update()
        {
            // db is update by tracking the diff in the obj before this method is called
            _appContext.SaveChanges();
        }
    }
}
