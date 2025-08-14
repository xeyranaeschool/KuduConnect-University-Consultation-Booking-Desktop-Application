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
    public partial class Student_Profile : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Student_Profile()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
            PopulateFacultyComboBox();
            PopulateSchoolComboBox();
            PopulateStudentInformation();
        }
        private void PopulateStudentInformation()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string studentNumber = UserData.StudentNumber;

                    // Query to fetch student information from STUDENT table
                    string studentQuery = "SELECT Student_Fname, Student_Lname, Faculty, Student_Email, School, Phone_Number, Date_of_Birth, YOS,DegreeType FROM STUDENT WHERE Student_No = @studentNumber";
                    OleDbCommand studentCommand = new OleDbCommand(studentQuery, connection);
                    studentCommand.Parameters.AddWithValue("@studentNumber", studentNumber);
                    OleDbDataReader studentReader = studentCommand.ExecuteReader();

                    if (studentReader.Read())
                    {
                        // Populate text boxes, masked text box, and date time picker
                        txtFirstName.Text = studentReader["Student_Fname"].ToString();
                        txtLastName.Text = studentReader["Student_Lname"].ToString();
                        txtStudentNumber.Text = studentNumber;
                        txtEmailAddress.Text = studentReader["Student_Email"].ToString();
                        mskPhoneNumber.Text = studentReader["Phone_Number"].ToString();

                        if (studentReader["DegreeType"].ToString() == "undergraduate")
                        {
                            radUndergraduate.Checked = true;
                        }
                        else if (studentReader["DegreeType"].ToString() == "postgraduate")
                        {
                            radPostgraduate.Checked = true;
                        }

                        // Check for NULL value in Date_of_Birth column
                        if (studentReader["Date_of_Birth"] != DBNull.Value)
                        {
                            dtpDateOfBirth.Value = Convert.ToDateTime(studentReader["Date_of_Birth"]);
                        }
                        else
                        {
                            // Handle NULL value case, e.g., set a default date or show a message
                            dtpDateOfBirth.Value = DateTime.Now;
                        }
                        nudYearOfStudy.Value = Convert.ToInt32(studentReader["YOS"]);
                        cmbFaculty.Text = GetFacultyNameByCode(studentReader["Faculty"].ToString());
                        cmbSchool.Text = GetSchoolNameByCode(studentReader["School"].ToString());
                    }
                    studentReader.Close();

                    // Query to fetch faculty and school information from STUDENT_COURSE_REGISTRATION table
                    string courseQuery = "SELECT Module_Code FROM STUDENT_COURSE_REGISTRATION WHERE Student_Number = @studentNumber";
                    OleDbCommand courseCommand = new OleDbCommand(courseQuery, connection);
                    courseCommand.Parameters.AddWithValue("@studentNumber", studentNumber);
                    OleDbDataReader courseReader = courseCommand.ExecuteReader();
                    List<string> enrolledCourses = new List<string>();
                    while (courseReader.Read())
                    {
                        enrolledCourses.Add(courseReader["Module_Code"].ToString());
                    }

                    foreach (string itemToCheck in enrolledCourses)
                    {
                        listBoxModules.Items.Add(itemToCheck);
                    }
                    courseReader.Close();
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
        // Method to populate the Faculty combo box
        private void PopulateFacultyComboBox()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Query to fetch faculty information from the FACULTY table
                    string facultyQuery = "SELECT Faculty_Name,Faculty_Code FROM FACULTY";
                    OleDbCommand facultyCommand = new OleDbCommand(facultyQuery, connection);
                    OleDbDataReader facultyReader = facultyCommand.ExecuteReader();

                    while (facultyReader.Read())
                    {
                        string facultyName = facultyReader["Faculty_Name"].ToString();
                        string facultyCode = facultyReader["Faculty_Code"].ToString();

                        string concatenatedFaculty = $"{facultyName} ({facultyCode})";

                        cmbFaculty.Items.Add(concatenatedFaculty);
                    }

                    facultyReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving faculty information: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private string GetFacultyNameByCode(string facultyCode)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Query to fetch faculty information from FACULTY table
                    string facultyQuery = "SELECT Faculty_Name FROM FACULTY WHERE Faculty_Code = @facultyCode";
                    OleDbCommand facultyCommand = new OleDbCommand(facultyQuery, connection);
                    facultyCommand.Parameters.AddWithValue("@facultyCode", facultyCode);
                    object result = facultyCommand.ExecuteScalar();

                    if (result != null)
                    {
                        string facultyName = result.ToString();

                        // Format the faculty name and code
                        string formattedFaculty = $"{facultyName} ({facultyCode})";

                        return formattedFaculty;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving faculty information: " + ex.Message);
            }

            return null; // Return null if an error occurs or if faculty is not found
        }
        private string GetSchoolNameByCode(string schoolCode)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Query to fetch school information from school table
                    string schoolQuery = "SELECT School_Name FROM SCHOOL WHERE School_Code = @schoolCode";
                    OleDbCommand schoolCommand = new OleDbCommand(schoolQuery, connection);
                    schoolCommand.Parameters.AddWithValue("@schoolCode", schoolCode);
                    object result = schoolCommand.ExecuteScalar();

                    if (result != null)
                    {
                        string schoolName = result.ToString();

                        // Format the School name and code
                        string formattedSchool = $"{schoolName} ({schoolCode})";

                        return formattedSchool;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving School information: " + ex.Message);
            }

            return null; // Return null if an error occurs or if School is not found
        }
        // Method to populate the School combo box
        private void PopulateSchoolComboBox()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Query to fetch school information from the SCHOOL table
                    string schoolQuery = "SELECT School_Name,School_Code FROM SCHOOL";
                    OleDbCommand schoolCommand = new OleDbCommand(schoolQuery, connection);
                    OleDbDataReader schoolReader = schoolCommand.ExecuteReader();

                    while (schoolReader.Read())
                    {
                        string schoolName = schoolReader["School_Name"].ToString();
                        string schoolCode = schoolReader["School_Code"].ToString();

                        // Concatenate the module name and course code
                        string concatenatedSchool = $"{schoolName} ({schoolCode})";

                        // Populate the Modules checked list box
                        cmbSchool.Items.Add(concatenatedSchool);
                    }

                    schoolReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving school information: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Student_Home studenthome = new Student_Home();
            this.Visible = false;
            studenthome.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Display a custom MessageBox with three buttons
            DialogResult result = MessageBox.Show("Are you sure you save the updated details?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            // Check the user's choice
            if (result == DialogResult.OK)
            {
                // User clicked "OK," perform the desired action
                MessageBox.Show("YOUR DETAILS HAVE BEEN UPDATED");
            }
            else if (result == DialogResult.Cancel)
            {
                // User clicked "Cancel," handle accordingly or do nothing
            }
            else
            {
                // User closed the dialog without choosing any option (e.g., clicked the "X" button)
                // Handle as needed
            }
        }
    }
}
