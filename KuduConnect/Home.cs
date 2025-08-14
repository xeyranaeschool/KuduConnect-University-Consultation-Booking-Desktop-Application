using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KuduConnect
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            // declares a new instance of the Admin form (which, by default, is not visible)
            Login login = new Login();
            // makes the current form “invisible”
            this.Visible = false;
            // shows the new instance of the Admin form
            login.ShowDialog();
        }

        private void btnSignup_Click_1(object sender, EventArgs e)
        {
            User_Type user_type = new User_Type();
            user_type.Show();
        }
    }
}
