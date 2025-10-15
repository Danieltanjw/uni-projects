using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Models;

namespace ICT2106Module3.DataSource.RequestMapper
{
    public interface IGeneralRequestMapper
    {
        public void create(GeneralRequest generalRequest);

        public List<GeneralRequest> readAll();

        public void update(GeneralRequest editGeneral);

        public GeneralRequest find(int requestId);

        public void remove(int requstId);


    }
}
