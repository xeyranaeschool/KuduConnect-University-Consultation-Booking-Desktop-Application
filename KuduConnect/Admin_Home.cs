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
    public partial class Admin_Home : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Admin_Home()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
            GetAdminNameByNumber();
            fetchStudents();
            fetchLecturers();
        }
        private void GetAdminNameByNumber()
        {
            string firstName = string.Empty;
            try
            {
                connection.Open();

                // Query to retrieve the student's first name based on the student number
                string query = "SELECT Admin_FName FROM ADMINISTRATOR WHERE Admin_No = @Admin_No";

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Admin_No", UserData.AdminNumber);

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
        private string ExtractNumberFromConcatenatedString(string concatenatedString)
        {
            int startIndex = concatenatedString.IndexOf("(");
            int endIndex = concatenatedString.IndexOf(")");

            if (startIndex != -1 && endIndex != -1 && startIndex < endIndex)
            {
                return concatenatedString.Substring(startIndex + 1, endIndex - startIndex - 1).Trim();
            }

            return concatenatedString; // Return the original string if no code is found
        }
        private void fetchStudents()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string studentNumber = UserData.StudentNumber;

                    // Query to fetch student information from STUDENT table
                    string studentQuery = "SELECT * FROM STUDENT";
                    OleDbCommand studentCommand = new OleDbCommand(studentQuery, connection);
                    OleDbDataReader studentReader = studentCommand.ExecuteReader();
                    string studentinfo = "";

                    listboxStudents.Items.Clear();
                    while (studentReader.Read())
                    {
                        string studentFName = studentReader["Student_Fname"].ToString();
                        string studentLname = studentReader["Student_Lname"].ToString();
                        string studentNum = studentReader["Student_No"].ToString();
                        studentinfo = string.Concat(studentFName, " ", studentLname, " (", studentNum, ")");
                        listboxStudents.Items.Add(studentinfo);
                    }
                    studentReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving student information: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void fetchLecturers()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string Number = UserData.StudentNumber;

                    // Query to fetch student information from STUDENT table
                    string studentQuery = "SELECT * FROM LECTURER";
                    OleDbCommand studentCommand = new OleDbCommand(studentQuery, connection);
                    OleDbDataReader studentReader = studentCommand.ExecuteReader();
                    string lecturerinfo = "";
                     
                    listboxLecturers.Items.Clear();
                    while (studentReader.Read())
                    {
                        string lecturerFName = studentReader["Lect_Fname"].ToString();
                        string lecturerLname = studentReader["Lect_Lname"].ToString();
                        string lecturerNum = studentReader["Lect_No"].ToString();
                        lecturerinfo = string.Concat(lecturerFName, " ", lecturerLname, " (", lecturerNum, ")");
                        listboxLecturers.Items.Add(lecturerinfo);
                    }
                    studentReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving student information: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void ShowLecturerProfileInformationForm(string lecturerNumber)
        {
            using (Admin_Lecturer_Profile lecturerInformationForm = new Admin_Lecturer_Profile(lecturerNumber))
            {
                lecturerInformationForm.ShowDialog();
            }
        }
        private void ShowStudentProfileInformationForm(string studentNumber)
        {
            using (Admin_Student_Profile studentInformationForm = new Admin_Student_Profile(studentNumber))
            {
                studentInformationForm.ShowDialog();
            }
        }
        private void listboxStudents_DoubleClick(object sender, EventArgs e)
        {
            if (listboxStudents.SelectedItem.ToString() != "NO STUDENTS")
            {
                int selectedIndex = listboxStudents.SelectedIndex;
                if (selectedIndex >= 0)
                {
                    string selectedItemText = listboxStudents.Items[selectedIndex].ToString();
                    string studentNumber = ExtractNumberFromConcatenatedString(selectedItemText);
                    ShowStudentProfileInformationForm(studentNumber);
                }
            }
        }

        private void listboxLecturers_DoubleClick(object sender, EventArgs e)
        {
            if (listboxLecturers.SelectedItem.ToString() != "NO LECTURERS")
            {
                int selectedIndex = listboxLecturers.SelectedIndex;
                if (selectedIndex >= 0)
                {
                    string selectedItemText = listboxLecturers.Items[selectedIndex].ToString();
                    string lecturerNumber = ExtractNumberFromConcatenatedString(selectedItemText);
                    this.Close();
                    ShowLecturerProfileInformationForm(lecturerNumber);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Admin_Report admin_Report = new Admin_Report();
            admin_Report.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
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
