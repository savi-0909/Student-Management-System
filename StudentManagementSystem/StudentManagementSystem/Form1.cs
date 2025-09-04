using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void login_showPass_CheckedChanged(object sender, EventArgs e)
        {
            login_password.PasswordChar = login_showPass.Checked ? '\0' : '*';
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            if(login_username.Text==" " || login_password.Text==" ")
            {
                MessageBox.Show("MISSING INFORMATION");
            }
            else if(login_username.Text == "Admin" || login_password.Text == "Password")
            {
                Form2 obj = new Form2();
                obj.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Enter the Correct Information");
            }
        }

        private void reset_btn_Click(object sender, EventArgs e)
        {
            login_username.Text = " ";
            login_password.Text = " ";

        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
