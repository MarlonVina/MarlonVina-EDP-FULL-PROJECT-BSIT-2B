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
    public partial class frmStoreStatus : Form
    {
        private Form _home;
        public frmStoreStatus(Form home)
        {
            InitializeComponent();
            _home = home;
        }

        private void frmStoreStatus_FormClosing(object sender, FormClosingEventArgs e)
        {
            _home.Show();
        }
    }
}
