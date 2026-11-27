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
    public partial class AdminLogIn : Form
    {
        Admin admin;
        public AdminLogIn( )
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            LogInForm lg = new LogInForm();
            lg.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string adminId =textBox1.Text;
            string password =textBox2.Text;

            AdminController adc = new AdminController();
            Admin admin =adc.SearchAdmin(adminId, password);

            if (admin != null) 
            {
                if (admin.AdminId.Equals(adminId) && admin.Password.Equals(password))
                {
                    this.Hide() ;
                    AdminDashBoard ads = new AdminDashBoard(admin);
                    ads.Show();
                }

                else
                {
                    MessageBox.Show("Invalid Id and Password");
                }
            }
            else
            {
                MessageBox.Show("Invalid Id and Password");
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
