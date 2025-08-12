using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccess.SQLData
{
    public static class SqlServerConnection
    {
        public static readonly string DbName = "INSERT_DB_NAME";

        public static SqlConnection ProcAutomationDataConnection()
        {
            string _connString;
#if DEBUG
            _connString = "Server=INSERT_SERVER;Trusted_Connection=True;Database=INSERT_DB;TrustServerCertificate=True";
#else
			_connString = "Server=INSERT_SERVER;Trusted_Connection=True;Database=INSERT_DB";
#endif

            return new Microsoft.Data.SqlClient.SqlConnection(_connString);
        }
    }
}
