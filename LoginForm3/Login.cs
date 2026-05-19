using LoginForm3;
using MySql.Data.MySqlClient;
using System;
using System.Data;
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

        database db = new database();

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
                DataTable dt = db.ExecuteReturnQuery("SELECT * FROM tbllogin_credentials WHERE user_username = @uname AND user_password = @pword AND is_active = 1;",
                    new MySqlParameter("@uname", tbUsername.Text),
                    new MySqlParameter("@pword", tbPassword.Text));

                if (dt.Rows.Count == 1)
                {
                    frmHome frm = new frmHome();
                    this.Hide();
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password!");
                }
            }

        }

        private void Login_Load(object sender, EventArgs e)
        {
            if (db.TestConnection() == true)
            {
                MessageBox.Show("Connected to Database");
            }
            else
            {
                MessageBox.Show("Database Connection Failed!");
            }
        }
    }
}