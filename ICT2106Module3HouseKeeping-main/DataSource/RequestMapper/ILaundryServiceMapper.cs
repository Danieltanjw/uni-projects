using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Models;

namespace ICT2106Module3.DataSource.RequestMapper
{
    public interface ILaundryServiceMapper
    {
        public void create(LaundryService laundryService);

        public List<LaundryService> readAll();

        public void update(LaundryService editLaundry);

        public LaundryService find(int requestId);

        public void remove(int requstId);
    }
}
