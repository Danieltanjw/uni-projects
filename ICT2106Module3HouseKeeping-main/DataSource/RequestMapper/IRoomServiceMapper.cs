using System.Collections.Generic;
using ICT2106Module3.Models;

namespace ICT2106Module3.DataSource.RequestMapper
{
    public interface IRoomServiceMapper
    {
        public void create(RoomService roomService);

        public List<RoomService> readAll();

        public void update(RoomService roomService);

        public RoomService find(int roomId);
    }
}
