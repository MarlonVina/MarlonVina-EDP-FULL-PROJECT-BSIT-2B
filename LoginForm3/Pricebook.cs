using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginForm3
{
    public partial class frmPricebook : Form
    {
        private Form _home;
        public frmPricebook(Form home)
        {
            InitializeComponent();
            _home = home;
        }

        private void frmPricebook_FormClosing(object sender, FormClosingEventArgs e)
        {
            _home.Show();
        }
    }
}
