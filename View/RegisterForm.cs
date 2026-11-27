using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FoodDeliverySystem.Controller;
using FoodDeliverySystem.Model;
 


namespace FoodDeliverySystem.View
{
    public partial class RegisterForm : Form
    {

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void Reg2Log_Click(object sender, EventArgs e)
        {
            this.Hide(); ;
            LogInForm lg = new LogInForm();
            lg.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

            string status = "Active";
            try
            {
                string id  ;
                string name = textBox2.Text;
                string email = textBox5.Text;
                string gender = comboBox1.SelectedItem.ToString();
                string security = textBox6.Text;
                string address = textBox7.Text;
                string number= textBox8.Text;
                int salary = 0;

                if (textBox3.Text == textBox4.Text)
                {
                    string role = "";
                    if (radioButton1.Checked)
                    {
                        role = radioButton1.Text;
                    }

                    else if (radioButton2.Checked)
                    {
                        role = radioButton2.Text;
                    }

                    else
                    {
                        MessageBox.Show("Please select a role.");
                    }

                    string password = textBox3.Text;

                    if (role == "Customer")
                    {

                        CustomerController cc = new CustomerController();
                        id = cc.GenerateNewCustomerId();
                         

                        Customer c = new Customer(id, name, password, email, gender, security, status, address, number);
                        cc.AddCustomer(c);

                        LogIn l = new LogIn(id, password, security, role);
                        LogInController lc = new LogInController();
                        lc.AddLogIn(l);

                       

                      
                        MessageBox.Show("Your Customer Id: " + id + "\n" + "Your Password: " + password, "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);


                        this.Hide();
                        LogInForm lg = new LogInForm();
                        lg.Show();
                    }

                    else if (role == "Employee")
                    {
                        EmployeeController ec = new EmployeeController();
                        id = ec.GenerateNewEmployeeId();

                        LogIn l = new LogIn(id, password, security, role);
                        LogInController lc = new LogInController();
                        lc.AddLogIn(l);

                        Employee em = new Employee(id,password,name,address,number,salary,security);
                    
                        ec.AddEmployee(em);


                        
                        MessageBox.Show("Your Employee Id: "+id+"\n"+"Your Password: "+password, "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Hide();
                        LogInForm lg = new LogInForm();
                        lg.Show();

                    }
                }
                else
                {
                    MessageBox.Show("Passwords do not match.");
                }

            }
            catch (Exception exp)
            { 
                MessageBox.Show(exp.Message);


            }
        }
    }
}
