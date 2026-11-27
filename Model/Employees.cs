using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace FoodDeliverySystem.Model
{
    public class Employees
    {
        SqlDbDataAccess sda= new SqlDbDataAccess();
         
       public void AddEmployee(Employee employee)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Employee VALUES(@EmployeeId,@Password,@Name,@Address,@Number,@Salary,@Security);");
            cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
            cmd.Parameters.AddWithValue("@Password", employee.Password);
            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Address", employee.Address);
            cmd.Parameters.AddWithValue("@Number", employee.Number);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);
            cmd.Parameters.AddWithValue("@Security", employee.Security);

            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();

        }

        public void UpdateByAdmin(Employee employee)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Employee SET password=@Password, name=@Name, address=@Address, number=@Number, salary=@Salary, security=@Security WHERE employeeId=@EmployeeId;");
            cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
            cmd.Parameters.AddWithValue("@Password", employee.Password);
            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Address", employee.Address);
            cmd.Parameters.AddWithValue("@Number", employee.Number);
            cmd.Parameters.AddWithValue("@Security", employee.Security);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);

            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }


        public void DeleteEmployee(string employeeId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Employee WHERE employeeId=@EmployeeId;");
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }


        public List<Employee> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Employee> employeeList = new List<Employee>();

            using (reader)
            {
                while (reader.Read()) 
                {
                    Employee e = new Employee();
                    e.EmployeeId = reader.GetString(0);
                    e.Password = reader.GetString(1);
                    e.Name= reader.GetString(2);
                    e.Address = reader.GetString(3);
                    e.Number = reader.GetString(4);
                    e.Salary= reader.GetInt32(5);
                    e.Security=reader.GetString(6);
                    employeeList.Add(e);
                }
                
                reader.Close();
            }

            cmd.Connection.Close();
            return employeeList;
        }

        public Employee SearchEmployee(string employeeId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Employee WHERE employeeId=@EmployeeId;");
            cmd.Parameters.AddWithValue("@EmployeeId",employeeId);

            cmd.CommandType = CommandType.Text;

            List<Employee> employeeList = GetData(cmd);

            if (employeeList.Count > 0)
            {
                return employeeList[0];
            }

            else
            {
                return null;
            }
        }

        public List<Employee> GetAllEmployee()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Employee;");
            cmd.CommandType = CommandType.Text;
            List<Employee> employeeList = GetData(cmd);

            return employeeList;
        }

        public int GetEmployeeCount()
        {
            SqlCommand cmd = sda.GetQuery("SELECT COUNT(*) FROM Employee");
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int count = (int)cmd.ExecuteScalar();
            cmd.Connection.Close();
            return count;
        }


    }
}
