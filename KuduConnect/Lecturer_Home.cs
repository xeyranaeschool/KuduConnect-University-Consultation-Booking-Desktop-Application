using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KuduConnect
{
    public partial class Lecturer_Home : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Lecturer_Home()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
            GetLecturerNameByNumber();
        }
        private void GetLecturerNameByNumber()
        {
            string firstName = string.Empty;
            try
            {
                connection.Open();

                // Query to retrieve the student's first name based on the student number
                string query = "SELECT Lect_Fname FROM LECTURER WHERE Lect_No = @Lect_No";

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Lect_No", UserData.LecturerNumber);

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
        private void button1_Click(object sender, EventArgs e)
        {
            Lecturer_Profile lecturer_Profile = new Lecturer_Profile();
            this.Visible = false;
            lecturer_Profile.ShowDialog();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Lecturer_Consultations lconsultations = new Lecturer_Consultations();
            this.Visible = false;
            lconsultations.ShowDialog();
        }
        
        private void button3_Click(object sender, EventArgs e)
        {
            Lecturer_Timeslots lecturer_timeslots = new Lecturer_Timeslots();
            this.Visible = false;
            lecturer_timeslots.ShowDialog();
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
    }
}
