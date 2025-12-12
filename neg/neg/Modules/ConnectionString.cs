using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace neg.Modules
{
    public class ConnectionString
    {
        private static string _sqlConnection = @"Server=(localdb)\MSSQLLocalDB; Database=product; Integrated Security=true;";
        //Public Connection String
        public static readonly string connectionString = _sqlConnection;
    }
}
