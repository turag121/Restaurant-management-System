using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace FoodDeliverySystem.Model
{
    public class SqlDbDataAccess
    {
        private const string connectionString = @"Data Source = ASUS; Initial Catalog=Food Delivery Management System; Trusted_Connection=True";

        public SqlCommand GetQuery(string query)
        {
            var connection = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query, connection);
            return cmd;
        }


    }
}
