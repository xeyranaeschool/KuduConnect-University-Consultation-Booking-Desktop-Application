using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuduConnect
{
    public static class ConnectionHelper
    {
        public static string GetConnectionString()
        {
            return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\"C:\\Users\\xeyra\\OneDrive - University of Witwatersrand\\KuduConnect\\KuduConnect.accdb\"; Persist Security Info=True;Jet OLEDB:Database Password=admin";
        }
    }

}
