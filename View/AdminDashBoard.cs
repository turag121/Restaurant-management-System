using FoodDeliverySystem.Controller;
using FoodDeliverySystem.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FoodDeliverySystem.View
{
   
    public partial class AdminDashBoard : Form
    {
       

        Admin admin;
        public AdminDashBoard(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
             
        }

        public void LoadForm(Form Form)
        {

            panel2.Controls.Clear();
            Form.TopLevel = false;
            Form.Dock = DockStyle.Fill;
            panel2.Controls.Add(Form);
            Form.Show();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadForm(new AdminCustomers());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadForm(new AdminEmployees());
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            OrderController o = new OrderController();
            FoodController f = new FoodController();
            EmployeeController ec = new EmployeeController();
            CustomerController c = new CustomerController();
            label2.Text = " Total Customer : " + c.ShowTotalCustomers();
            label3.Text = " Total Order : " + o.ShowTotalOrders();
            label4.Text = " Total Food : " + f.ShowTotalFood();
            label5.Text = "Total Employee : " + ec.ShowTotalEmployees();
        }

        public void ShowInfo()
        {
            OrderController o = new OrderController();
            FoodController f = new FoodController();
            CustomerController c = new CustomerController();
            EmployeeController e = new EmployeeController();
            panel2.Controls.Clear();
            label2.Text = " Total Customer : " + c.ShowTotalCustomers();
            label3.Text = " Total Order : " + o.ShowTotalOrders();
            label4.Text = " Total Food : " + f.ShowTotalFood();
            label5.Text = "Total Employee :"+e.ShowTotalEmployees();

            panel2.Controls.Add(label2);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label5);


        }
        private void AdminDashBoard_Load(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            LogInForm lg = new LogInForm();
            lg.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadForm(new FoodAdminForm(admin));
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ShowInfo();
        }
    }
}
