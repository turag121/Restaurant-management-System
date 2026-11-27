using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDeliverySystem.Model;

namespace FoodDeliverySystem.Controller
{
    public class EmployeeController
    {
        private Employees employeeService = new Employees();
        public void AddEmployee(Employee employee)
        {
            Employees e= new Employees();
            e.AddEmployee(employee);
        }
        public void UpdateByAmdin(Employee employee)
        {
            Employees e = new Employees();
            e.UpdateByAdmin(employee);
        }

        public void DeleteEmployee(string employeeId)
        {
            Employees e = new Employees();
            e.DeleteEmployee(employeeId);
        }

        public Employee SearchEmployee(string employeeId)
        {
            Employees es = new Employees();
            Employee e= es.SearchEmployee(employeeId);
            return e;
        }

        public List<Employee> GetAllEmployee()
        {
            Employees em = new Employees();
            List<Employee> employeeList = em.GetAllEmployee();
            return employeeList;
        }

        public int ShowTotalEmployees()
        {
            EmployeeController ec = new EmployeeController();
            return ec.GetEmployeeCount();
        }
        public int GetEmployeeCount()
        {
            return employeeService.GetEmployeeCount();
        }

        public string GenerateNewEmployeeId()
        {
            int count = GetEmployeeCount() + 1;
            return "E-" + count.ToString("D4");
        }
    }
}
