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
    public partial class User_Type : Form
    {
        public User_Type()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (radStudent.Checked == false && radLecturer.Checked == false)
            {
                MessageBox.Show("PLEASE SELECT A USER TYPE");
            }
            else
            {
                if (radStudent.Checked)
                {
                    
                    Student_Signup ssignup = new Student_Signup();
                    this.Visible = false;
                    ssignup.ShowDialog();
                }
                else if (radLecturer.Checked)
                {
                    Lecturer_Signup lsignup = new Lecturer_Signup();
                    this.Visible = false;
                    lsignup.ShowDialog();
                }
            }
        }
    }
}
