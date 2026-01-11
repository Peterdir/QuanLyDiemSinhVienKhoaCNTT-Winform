using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALLib
{
    public class DatabaseHelper
    {
        private static readonly string connectionString = "Data Source=LAPTOP-0F6S33U4;Initial Catalog=QUANLYDIEM;Integrated Security=True;TrustServerCertificate=True";
        public static SqlConnection GetConnection()
        {
            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                return new SqlConnection(connectionString);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                throw ex;
            }
        }
    }
}
