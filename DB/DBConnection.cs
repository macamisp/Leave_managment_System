using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leave_Management_System.DB
{
    internal class DBConnection
    {
        private static DBConnection instance;

        private readonly string connectionString =
       "Data Source=.\\SQLEXPRESS;Initial Catalog=Leave_Management_System;Integrated Security=True;TrustServerCertificate=True";


        private DBConnection() {
                   
        }

        public SqlConnection getConnection() {
       
                return new SqlConnection(connectionString);

        }

        public static DBConnection getInstance() {
              return instance==null?instance=new DBConnection() : instance;
        }
    }
}
