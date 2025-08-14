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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace KuduConnect
{
    public partial class Admin_Student_Profile : Form
    {
        private OleDbConnection connection;
        private string studentNumber = "";
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Admin_Student_Profile(string studentNum)
        {
            InitializeComponent();
            studentNumber = studentNum;
            PopulateFacultyComboBox();
            PopulateSchoolComboBox();
            PopulateModulesCheckedListBox();
            PopulateStudentInformation();
        }
        private void PopulateStudentInformation()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    // Query to fetch student information from STUDENT table
                    string studentQuery = "SELECT Student_Fname, Student_Lname, Faculty, Student_Email, School, Phone_Number, Date_of_Birth, YOS FROM STUDENT WHERE Student_No = @studentNumber";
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
                        for (int i = 0; i < clbModules.Items.Count; i++)
                        {
                            string itemName = clbModules.Items[i].ToString();
                            if (itemName.Contains(itemToCheck))
                            {
                                clbModules.SetItemChecked(i, true);
                            }
                        }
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

        // Method to populate the Modules checked list box
        private void PopulateModulesCheckedListBox()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    clbModules.Items.Clear();
                    // Query to fetch module information from the MODULE table
                    string moduleQuery = "SELECT * FROM `MODULE`";
                    OleDbCommand moduleCommand = new OleDbCommand(moduleQuery, connection);
                    OleDbDataReader moduleReader = moduleCommand.ExecuteReader();

                    while (moduleReader.Read())
                    {
                        string moduleName = moduleReader["Module_Name"].ToString();
                        string moduleCode = moduleReader["Course_Code"].ToString();

                        // Concatenate the module name and course code
                        string concatenatedModule = $"{moduleName} ({moduleCode})";

                        // Populate the Modules checked list box
                        clbModules.Items.Add(concatenatedModule);
                    }

                    moduleReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving module information: " + ex.Message);
                Console.WriteLine("SQL Query: " + "SELECT Module_Name,Course_Code FROM MODULE"); // Print the SQL query
            }
            finally
            {
                connection.Close();
            }
        }
        //Method to Update Student Information(Update) with Modules:
        private bool UpdateStudentInformationWithModules(string studentNumber, string firstName, string lastName, string faculty, string email, string school, string phone, string yearOfStudy, DateTime dateOfBirth, List<string> selectedModules)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Delete the existing student information
                    string deleteStudentQuery = "DELETE FROM STUDENT WHERE Student_No = @Student_Number";
                    using (OleDbCommand deleteStudentCommand = new OleDbCommand(deleteStudentQuery, connection))
                    {
                        deleteStudentCommand.Parameters.AddWithValue("Student_Number", studentNumber);
                        deleteStudentCommand.ExecuteNonQuery();
                    }

                    // Delete the student's module registrations
                    string deleteModulesQuery = "DELETE FROM STUDENT_COURSE_REGISTRATION WHERE Student_Number = @Student_Number";
                    using (OleDbCommand deleteModulesCommand = new OleDbCommand(deleteModulesQuery, connection))
                    {
                        deleteModulesCommand.Parameters.AddWithValue("Student_Number", studentNumber);
                        deleteModulesCommand.ExecuteNonQuery();
                    }

                    // Insert data into the STUDENT table for the updated information
                    string insertStudentQuery = "INSERT INTO STUDENT (Student_No, Student_Fname, Student_Lname, Faculty, Student_Email, School, Phone_Number, Date_of_Birth) VALUES (@Student_No, @Student_Fname, @Student_Lname, @Faculty, @Student_Email, @School, @Phone_Number, @DOB)";
                    using (OleDbCommand insertStudentCommand = new OleDbCommand(insertStudentQuery, connection))
                    {
                        insertStudentCommand.Parameters.AddWithValue("Student_No", studentNumber);
                        insertStudentCommand.Parameters.AddWithValue("Student_Fname", firstName);
                        insertStudentCommand.Parameters.AddWithValue("Student_Lname", lastName);
                        insertStudentCommand.Parameters.AddWithValue("Faculty", faculty);
                        insertStudentCommand.Parameters.AddWithValue("Student_Email", email);
                        insertStudentCommand.Parameters.AddWithValue("School", school);
                        insertStudentCommand.Parameters.AddWithValue("Phone_Number", phone);
                        insertStudentCommand.Parameters.AddWithValue("YOS", yearOfStudy);
                        insertStudentCommand.Parameters.AddWithValue("DOB", dateOfBirth);

                        int studentInsertResult = insertStudentCommand.ExecuteNonQuery();

                        if (studentInsertResult <= 0)
                            return false; // Insertion of student info failed
                    }

                    // Insert module registrations for selected modules
                    foreach (var selectedModule in selectedModules)
                    {
                        string insertModuleQuery = "INSERT INTO STUDENT_COURSE_REGISTRATION (Student_Number, Module_Code) VALUES (@Student_Number, @Module_Code)";
                        using (OleDbCommand insertModuleCommand = new OleDbCommand(insertModuleQuery, connection))
                        {
                            insertModuleCommand.Parameters.AddWithValue("Student_Number", studentNumber);
                            insertModuleCommand.Parameters.AddWithValue("Module_Code", selectedModule);

                            insertModuleCommand.ExecuteNonQuery();
                        }
                    }

                    // Update the username in the LOGIN table
                    string updateUsernameQuery = "UPDATE LOGIN SET Username = @Username WHERE Username = @OldUsername";
                    using (OleDbCommand updateUsernameCommand = new OleDbCommand(updateUsernameQuery, connection))
                    {
                        updateUsernameCommand.Parameters.AddWithValue("Username", studentNumber);
                        updateUsernameCommand.Parameters.AddWithValue("OldUsername", studentNumber);

                        int usernameUpdateResult = updateUsernameCommand.ExecuteNonQuery();

                        if (usernameUpdateResult <= 0)
                            return false; // Username update failed
                    }

                    return true; // Update successful
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student information: " + ex.Message);
                return false; // Update failed
            }
        }

        //Method to Delete Student Information
        private bool DeleteStudentInformation(string studentNumber)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    // Remove module registrations for the student
                    string deleteModulesQuery = "DELETE FROM STUDENT_COURSE_REGISTRATION WHERE Student_Number = @Student_Number";
                    using (OleDbCommand deleteModulesCommand = new OleDbCommand(deleteModulesQuery, connection))
                    {
                        deleteModulesCommand.Parameters.AddWithValue("Student_Number", studentNumber);
                        deleteModulesCommand.ExecuteNonQuery();
                    }
                    // Remove login data
                    string deleteLoginQuery = "DELETE FROM LOGIN WHERE Username = @Student_No";
                    using (OleDbCommand deleteLoginCommand = new OleDbCommand(deleteLoginQuery, connection))
                    {
                        deleteLoginCommand.Parameters.AddWithValue("Student_No", studentNumber);

                        int rowsAffected = deleteLoginCommand.ExecuteNonQuery();
                    }
                    // Delete data from the STUDENT table
                    string deleteStudentQuery = "DELETE FROM STUDENT WHERE Student_No = @Student_No";
                    using (OleDbCommand deleteStudentCommand = new OleDbCommand(deleteStudentQuery, connection))
                    {
                        deleteStudentCommand.Parameters.AddWithValue("Student_No", studentNumber);

                        int rowsAffected = deleteStudentCommand.ExecuteNonQuery();

                        return rowsAffected > 0; // Return true if at least one row was deleted
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting student information: " + ex.Message);
                return false; // Deletion failed
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this student's account?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                if (DeleteStudentInformation(studentNumber) == true)
                {
                    MessageBox.Show("STUDENT ACCOUNT HAS BEEN DELETED", "SUCCESS");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("DELETION FAILED");
                }
            }
            else if (result == DialogResult.Cancel)
            {
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to update the student's information?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                List<string> selectedModules = new List<string>();

                foreach (var item in clbModules.CheckedItems)
                {
                    selectedModules.Add(item.ToString());
                }

                UpdateStudentInformationWithModules(txtStudentNumber.Text, txtFirstName.Text, txtLastName.Text, cmbFaculty.Text, txtEmailAddress.Text, cmbSchool.Text, mskPhoneNumber.Text, nudYearOfStudy.Value.ToString(), dtpDateOfBirth.Value, selectedModules);
                MessageBox.Show("STUDENT INFORMATION HAS BEEN UPDATED", "SUCCESS");
                this.Close();
            }
            else if (result == DialogResult.Cancel)
            {

            }
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            this.Close();
            Admin_Home admin_Home = new Admin_Home();
            admin_Home.ShowDialog();
        }
    }
}