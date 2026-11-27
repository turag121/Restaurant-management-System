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
    public partial class LogInForm : Form
    {
       
        public LogInForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            ForgetPassword f = new ForgetPassword();
            f.Show();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegisterForm rf = new RegisterForm();
            rf.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminLogIn ad = new AdminLogIn();
            ad.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string logId = textBox1.Text;
                string password = textBox2.Text;
                 

                if (string.IsNullOrEmpty(logId) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please fill in all fields!");
                    return;
                }
                

                LogInController lc = new LogInController();
                LogIn lg = lc.SearchLogIn(logId);

                if (lg == null)
                {
                    MessageBox.Show("Login ID not found!");
                    return;
                }

                if (lg != null)
                {
                    CustomerController cc = new CustomerController();
                    Customer customer = cc.SearchCustomer(logId);

                    EmployeeController em = new EmployeeController();
                    Employee employee = em.SearchEmployee(logId);

                     
                        if ( lg.LogId.Equals(logId) && lg.Password.Equals(password)&& lg.Role == "Customer")
                        {
                            if (customer.Status != "Active")
                            {
                                MessageBox.Show("You are Deactiaved by Manager", "Information", MessageBoxButtons.OK);
                                return;
                            }
                           else
                            { 
                                this.Hide();
                                CustomerDashBoard cdb = new CustomerDashBoard(customer);
                                cdb.Show();     
                            }
                            
                        }
                
                        else if (lg.LogId.Equals(logId) && lg.Password.Equals(password)&& lg.Role == "Employee")
                        {
                            this.Hide();
                            EmployeeDashBoard edb = new EmployeeDashBoard(employee);
                            edb.Show();
                            
                        }
                        else
                        {
                            MessageBox.Show("Please Inset Correct Password", "Information", MessageBoxButtons.OK);
                        }

                    

                }

                else
                {
                    MessageBox.Show("Invalid User !!!");
                    return;
                }
            }
            catch(Exception exp)
            {
                MessageBox.Show(exp.Message, "Information", MessageBoxButtons.OK); 
            }
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            if (textBox2.PasswordChar =='\0')
            {
                textBox2.PasswordChar = '*';     
                button6.BringToFront();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox2.PasswordChar == '*')
            {
                textBox2.PasswordChar = '\0';
                button5.BringToFront();
            }
        }
    }
}
