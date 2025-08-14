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

namespace KuduConnect
{
    public partial class Admin_Report : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Admin_Report()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
            GenerateReport();
        }
        public void GenerateReport()
        {
            lblCompletedConsulTotal.Text = CountCompletedConsultations().ToString();
            lblLecturerTotal.Text = CountLecturers().ToString();
            lblPendingConsulTotal.Text = CountPendingConsultations().ToString();
            lblStudentTotal.Text = CountStudents().ToString();
        }
        public int CountStudents()
        {
            int studentCount = 0;
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM STUDENT";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    studentCount = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error counting students: " + ex.Message);
            }

            return studentCount;
        }

        public int CountLecturers()
        {
            int lecturerCount = 0;
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM LECTURER";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    lecturerCount = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error counting lecturers: " + ex.Message);
            }

            return lecturerCount;
        }

        public int CountCompletedConsultations()
        {
            int completedConsultationsCount = 0;
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM CONSULTATION WHERE Status = 'completed'";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    completedConsultationsCount = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error counting completed consultations: " + ex.Message);
            }

            return completedConsultationsCount;
        }

        public int CountPendingConsultations()
        {
            int pendingConsultationsCount = 0;
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM CONSULTATION WHERE Status = 'pending'";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    pendingConsultationsCount = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error counting pending consultations: " + ex.Message);
            }

            return pendingConsultationsCount;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
