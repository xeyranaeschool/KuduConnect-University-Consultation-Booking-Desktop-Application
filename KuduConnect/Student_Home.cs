using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KuduConnect.KuduConnectDataSet;

namespace KuduConnect
{
    public partial class Student_Home : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Student_Home()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);

            GetStudentNameByNumber();
        }
        void GetStudentNameByNumber()
        {
            string firstName = string.Empty;

            try
            {
                connection.Open();

                // Query to retrieve the student's first name based on the student number
                string query = "SELECT Student_Fname FROM STUDENT WHERE Student_No = @StudentNumber";

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentNumber", UserData.StudentNumber);

                    // Execute the query and retrieve the student's first name
                    object result = command.ExecuteScalar();
                    firstName = result.ToString();
                }
            }
            catch (OleDbException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            lblGreeting.Text = "Welcome, " + firstName.ToUpper() + "!";
        }
        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                Home home = new Home();
                this.Visible = false;
                home.ShowDialog();
            }

            else if (result == DialogResult.Cancel)
            {
                
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Student_Profile studentprofile = new Student_Profile();
            this.Visible = false;
            studentprofile.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Student_Consultations studentconsultations = new Student_Consultations();
            this.Visible = false;
            studentconsultations.ShowDialog();
        }
    }
}
