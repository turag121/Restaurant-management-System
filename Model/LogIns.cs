using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using FoodDeliverySystem.Model;
using FoodDeliverySystem.Controller;

namespace FoodDeliverySystem.Model
{
    public class LogIns
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddLogIn(LogIn logIn)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO LogIn VALUES (@LogId,@Password,@Security,@Role);");
            cmd.Parameters.AddWithValue("@LogId", logIn.LogId);
            cmd.Parameters.AddWithValue("@Password",logIn.Password);
            cmd.Parameters.AddWithValue("@Security", logIn.Security);
            cmd.Parameters.AddWithValue("@Role",logIn.Role);

            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateLogIn(LogIn l)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE LogIn SET password=@Password, security=@Security, role=@Role WHERE logId=@LogId;");
            cmd.Parameters.AddWithValue("@LogId", l.LogId);
            cmd.Parameters.AddWithValue("@Password", l.Password);
            cmd.Parameters.AddWithValue("@Security", l.Security);
            cmd.Parameters.AddWithValue("@Role", l.Role);

            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public List<LogIn> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<LogIn> logInList = new List<LogIn>();

            using (reader)
            {
                while (reader.Read())
                {
                    LogIn logIn = new LogIn();
                    logIn.LogId = reader.GetString(0);
                    logIn.Password = reader.GetString(1);
                    logIn.Security = reader.GetString(2);
                    logIn.Role = reader.GetString(3);

                    logInList.Add(logIn);
                }

                reader.Close();
            }
            cmd.Connection.Close();
            return logInList;
        }

        public LogIn SearchLogIn(string logId )
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM LogIn WHERE logId=@LogId;");
            cmd.Parameters.AddWithValue("@LogId", logId);
    
            cmd.CommandType = CommandType.Text;

            List<LogIn> logInList = GetData(cmd);

            if(logInList.Count > 0)
            {
                return logInList[0];
            }
            else
            {
                return null;
            }
        }
         


        public void DeleteLogIn(string logId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE From LogIn WHERE logId=@LogId;");
            cmd.Parameters.AddWithValue("@LogId", logId);

            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();

        }

    }
}
