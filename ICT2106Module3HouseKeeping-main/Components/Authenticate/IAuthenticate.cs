using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Authenticate
{
    public interface IAuthenticate
    {
        Staff authenticateLogin(string username, string password);
    }
}
