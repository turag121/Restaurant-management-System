using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FoodDeliverySystem.Model;
using FoodDeliverySystem.Controller;

namespace FoodDeliverySystem.View
{
    public partial class AdminEmployees : Form
    {
        public AdminEmployees()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string employeeId = textBox1.Text;
                EmployeeController ee = new EmployeeController();
                Employee em = ee.SearchEmployee(employeeId);

                if (em != null)
                {
                    MessageBox.Show("Employee Found", "Information", MessageBoxButtons.OK);
                    textBox1.Text = em.EmployeeId;
                    textBox2.Text = em.Salary.ToString();
                    textBox7.Text = em.Password;
                    textBox3.Text = em.Name;
                    textBox5.Text = em.Address;
                    textBox6.Text = em.Number;
                    textBox4.Text = em.Security;

                    textBox1.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Employee not Found", "Information", MessageBoxButtons.OK);
                }

                List<Employee> searchResult = new List<Employee> { em };
                dataGridView1.DataSource = searchResult;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message) ;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string employeeId = textBox1.Text;
                int salary = Convert.ToInt32(textBox2.Text);
                string name = textBox3.Text;
                string security = textBox4.Text;
                string address = textBox5.Text;
                string number = textBox6.Text;
                string password = textBox7.Text;
                

                Employee em = new Employee(employeeId,password,name,address,number,salary,security);
                EmployeeController ee = new EmployeeController();
                LogIn l = new LogIn(employeeId, password, security, "Employee");
                LogInController lg = new LogInController();

                lg.UpdateLogIn(l);
                
                ee.UpdateByAmdin(em);

                MessageBox.Show("Employee Updated Sucessfully","Information",MessageBoxButtons.OK);

                textBox1.Enabled = false;

                dataGridView1.DataSource = ee.GetAllEmployee();
                dataGridView1.Refresh();
            }
            catch(Exception exp)
            {
                MessageBox.Show(exp.Message) ;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string employeeId = textBox1.Text;

                FoodController fc = new FoodController();
                fc.DeleteFoodId(employeeId);
                EmployeeController ee = new EmployeeController();
                ee.DeleteEmployee(employeeId);

                LogInController lg = new LogInController();
                lg.DeleteLogIn(employeeId);

                MessageBox.Show("Employee Delete Sucessfully","Information", MessageBoxButtons.OK);


                dataGridView1.DataSource = ee.GetAllEmployee();
                dataGridView1.Refresh();
            }

            catch( Exception exp)
            {
                MessageBox.Show(exp.Message) ;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = dvr.Cells[0].Value.ToString();
                textBox7.Text = dvr.Cells[1].Value.ToString();
                textBox3.Text = dvr.Cells[2].Value.ToString();
                textBox5.Text = dvr.Cells[3].Value.ToString();
                textBox6.Text = dvr.Cells[4].Value.ToString();
                textBox2.Text = dvr.Cells[5].Value.ToString();
                textBox4.Text = dvr.Cells[6].Value.ToString();

                textBox1.Enabled=false;


            }
        }

        private void AdminEmployees_Load(object sender, EventArgs e)
        {
            EmployeeController ec = new EmployeeController();
            dataGridView1.DataSource = ec.GetAllEmployee();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();

                textBox1.Enabled = true;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {

            string employeeId = textBox1.Text;
            int salary = Convert.ToInt32(textBox2.Text);
            string name = textBox3.Text;
            string security = textBox4.Text;
            string address = textBox5.Text;
            string number = textBox6.Text;
            string password = textBox7.Text;

            EmployeeController ee = new EmployeeController();
            employeeId = ee.GenerateNewEmployeeId();
            Employee em = new Employee(employeeId, password, name, address, number, salary, security);

            LogIn l = new LogIn(employeeId, password, security, "Employee");
            LogInController lc = new LogInController();
            lc.AddLogIn(l);
            ee.AddEmployee(em);

            MessageBox.Show("Employee added Sucessfully","Information", MessageBoxButtons.OK);

            textBox1.Enabled = false;

            dataGridView1.DataSource = ee.GetAllEmployee();
            dataGridView1.Refresh();
        }
    }
}
