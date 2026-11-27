using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;


namespace FoodDeliverySystem.Model
{
    public class Admins
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public List<Admin> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Admin> adminList = new List<Admin>();

            using (reader)
            {
                while (reader.Read())
                {
                    Admin admin = new Admin();
                    admin.AdminId = reader.GetString(0);
                    admin.Password = reader.GetString(1);
                    admin.Name = reader.GetString(2);
                    admin.Number = reader.GetString(3);

                    adminList.Add(admin);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return adminList;
        }

        public Admin SearchAdmin(string adminId, string password)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Admin WHERE adminId=@AdminId AND password=@Password;");
            cmd.Parameters.AddWithValue("@AdminId", adminId);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.CommandType = CommandType.Text;

            List<Admin> adminList = GetData(cmd);

            if (adminList.Count > 0)
            {
                return adminList[0];
            }

            else
            {
                return null;
            }
        }


    }
}
