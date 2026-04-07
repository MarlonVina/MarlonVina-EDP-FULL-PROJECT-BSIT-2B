using LoginForm3;
using System;
using System.Windows.Forms;

namespace LoginForm
{
    public partial class Login : Form
    {
        // Username | Password | Role/Name
        string[,] userCredentials =
        {
            {"admin","1234","admin"},
            {"Cafe","1234","Cafe"}
        };

        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (tbUsername.Text == "")
            {
                MessageBox.Show("Please enter username");
                tbUsername.Focus();
            }

            else if (tbPassword.Text == "")
            {
                MessageBox.Show("Please enter password");
                tbPassword.Focus();
            }

            else
            {
                for (int x = 0; x < userCredentials.Length; x++)
                {
                    if (userCredentials[0, x] == tbUsername.Text)
                    {
                        if (userCredentials[1, x] == tbPassword.Text)
                        {
                            MessageBox.Show("Welcome " + userCredentials[0, x] + " from " + userCredentials[1, x]);
                            frmHome home = new frmHome();
                            this.Hide();
                            home.Show();


                            break;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid username/password");
                        break;
                    }
                }
            }

        }
    }
}