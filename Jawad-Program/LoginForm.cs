using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void Login()
        {
            string username;
            string password;

            username = txtBoxUsername.Text;
            password = txtBoxPassword.Text;

            if(LoginCorrect(username, password))
            {
                MessageBox.Show("Login successful. Welcome to Mobile Phone App");
                
                //Hides login form upon successful login
                this.Hide();

                //Opens Main Mobile Form
                MainForm main = new MainForm();
                main.Show();
                
                

            }
            else
            {
                MessageBox.Show("Invalid login credentials. Please try again");
            }

            

        }

        private bool LoginCorrect(string username, string password)
        {

            return username == "admin" && password == "admin01";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }
    }
}
