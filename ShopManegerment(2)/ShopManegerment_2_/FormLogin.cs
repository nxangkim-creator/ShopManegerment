using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShopManegerment_2_.ShopManegerment_2_
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        { }


        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (txtUsername.Text == "Admin" && txtPassword.Text == "1234")
            {
                FormMain frm = new FormMain();

                frm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
