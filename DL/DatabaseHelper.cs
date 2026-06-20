using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ECAT_Management_System.DL
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
            "server=localhost;database=ecat_management_system;uid=root;pwd=Hadia0809.;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
