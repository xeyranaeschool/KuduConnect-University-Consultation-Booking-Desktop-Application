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
    public partial class Student_Signup : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Student_Signup()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
            PopulateFacultyComboBox();
            PopulateSchoolComboBox();
            PopulateModulesCheckedListBox();
        }
        private bool ValidateSignupForm()
        {
            // Check if First Name is empty
            if (string.IsNullOrWhiteSpace(txtFname.Text))
            {
                MessageBox.Show("Please enter your First Name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFname.Focus();
                return false;
            }

            // Check if Last Name is empty
            if (string.IsNullOrWhiteSpace(txtLname.Text))
            {
                MessageBox.Show("Please enter your Last Name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLname.Focus();
                return false;
            }

            // Check if Date of Birth is empty or in the future
            DateTime currentDate = DateTime.Now;
            if (DateOfBirth.Value > currentDate)
            {
                MessageBox.Show("Please enter a valid Date of Birth.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DateOfBirth.Focus();
                return false;
            }

            // Check if Student Number is empty
            if (string.IsNullOrWhiteSpace(txtStudentNumber.Text))
            {
                MessageBox.Show("Please enter your Student Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtStudentNumber.Focus();
                return false;
            }

            // Check if Email Address is empty or in an invalid format (basic check)
            if (string.IsNullOrWhiteSpace(txtEmailAddress.Text) || !txtEmailAddress.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid Email Address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmailAddress.Focus();
                return false;
            }

            // Check if Phone Number is empty or incomplete (basic check)
            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text) || txtPhoneNumber.MaskFull == false)
            {
                MessageBox.Show("Please enter a valid Phone Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhoneNumber.Focus();
                return false;
            }

            // Check if Faculty and School are selected
            if (cmbFaculty.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Faculty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbFaculty.Focus();
                return false;
            }

            if (cmbSchool.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a School.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbSchool.Focus();
                return false;
            }

            if (radioButton1.Checked == false && radioButton2.Checked == false)
            {
                MessageBox.Show("Please select a degree type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbSchool.Focus();
                return false;
            }

            // Check if at least one module is selected in the ListBox
            if (clbModules.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one Module.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clbModules.Focus();
                return false;
            }

            // Check if Password and Confirm Password match
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (password != confirmPassword)
            {
                MessageBox.Show("Password and Confirm Password do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return false;
            }

            // Validation passed
            return true;
        }
        string GetDegreeType()
        {
            if (radioButton1.Checked)
                return "undergraduate";
            else if (radioButton2.Checked)
                return "postgraduate";
            else
                return string.Empty; // Handle this case as needed
        }
        private void ClearFields()
        {
            //clear all fields
            txtFname.Clear();
            txtLname.Clear();
            DateOfBirth.Value = DateTime.Now;
            txtStudentNumber.Clear();
            txtEmailAddress.Clear();
            txtPhoneNumber.Clear();
            cmbFaculty.SelectedIndex = -1;
            cmbSchool.SelectedIndex = -1;
            clbModules.ClearSelected();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            radioButton1 .Checked = false;
            radioButton2.Checked = false;
        }
        private void PopulateFacultyComboBox()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    cmbFaculty.Items.Clear();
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

        // Method to populate the School combo box
        private void PopulateSchoolComboBox()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    cmbSchool.Items.Clear();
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
                    clbModules.Items.Clear();
                    connection.Open();
                    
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
        private void InsertStudentInformation(string studentNumber, string firstName, string lastName, DateTime dob, string email, string phone, string facultyCode, string schoolCode, string password, string yos, string degree)
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Insert data into the STUDENT table
                    string insertStudentQuery = "INSERT INTO STUDENT (Student_No, Student_Fname, Student_Lname, Faculty, Student_Email, School, Phone_Number, YOS, Date_of_Birth,DegreeType) VALUES (@Student_No, @Student_Fname, @Student_Lname, @Faculty, @Student_Email, @School, @Phone_Number, @YOS, @DOB, @DegreeType)";
                    using (OleDbCommand insertStudentCommand = new OleDbCommand(insertStudentQuery, connection))
                    {
                        insertStudentCommand.Parameters.AddWithValue("Student_No", studentNumber);
                        insertStudentCommand.Parameters.AddWithValue("Student_Fname", firstName);
                        insertStudentCommand.Parameters.AddWithValue("Student_Lname", lastName);
                        insertStudentCommand.Parameters.AddWithValue("Faculty", facultyCode);
                        insertStudentCommand.Parameters.AddWithValue("Student_Email", email);
                        insertStudentCommand.Parameters.AddWithValue("School", schoolCode);
                        insertStudentCommand.Parameters.AddWithValue("Phone_Number", phone);
                        insertStudentCommand.Parameters.AddWithValue("YOS", yos);
                        insertStudentCommand.Parameters.AddWithValue("DOB", dob);
                        insertStudentCommand.Parameters.AddWithValue("DegreeType", degree);

                        insertStudentCommand.ExecuteNonQuery();
                    }
                    connection.Close();
                    connection.Open();
                    // Insert into the LOGIN table
                    string loginInsertQuery = "INSERT INTO LOGIN (Username, [Password], User_Type) VALUES (@Username, @Password, @UserType)";
                    using (OleDbCommand loginCommand = new OleDbCommand(loginInsertQuery, connection))
                    {
                        loginCommand.Parameters.AddWithValue("Username", studentNumber);
                        loginCommand.Parameters.AddWithValue("Password", password);
                        loginCommand.Parameters.AddWithValue("UserType", "student");

                        loginCommand.ExecuteNonQuery();
                    }
                    connection.Close();
                    connection.Open();
                    // Insert module registrations
                    foreach (var selectedModule in clbModules.CheckedItems)
                    {
                        string moduleCode = ExtractCodeFromConcatenatedString(selectedModule.ToString());
                        string insertModuleQuery = "INSERT INTO STUDENT_COURSE_REGISTRATION (Student_Number, Module_Code) VALUES (@Student_Number, @Module_Code)";
                        using (OleDbCommand insertModuleCommand = new OleDbCommand(insertModuleQuery, connection))
                        {
                            insertModuleCommand.Parameters.AddWithValue("Student_Number", studentNumber);
                            insertModuleCommand.Parameters.AddWithValue("Module_Code", moduleCode);

                            insertModuleCommand.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("You are registered!", "Signup successful");
                    UserData.StudentNumber = studentNumber;
                    Student_Home studenthome = new Student_Home();
                    this.Visible = false;
                    studenthome.ShowDialog();
                }
            }
            catch (OleDbException ex)
            {
                string errorMessage = "Database error: " + ex.Message;

                // Optionally, you can also include the SQL statement that caused the error
                if (ex.Errors.Count > 0)
                {
                    for (int i = 0; i < ex.Errors.Count; i++)
                    {
                        errorMessage += $"\nError {i + 1} - SQL State: {ex.Errors[i].SQLState}, Message: {ex.Errors[i].Message}";
                    }
                }

                MessageBox.Show(errorMessage, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }
        private string ExtractCodeFromConcatenatedString(string concatenatedString)
        {
            int startIndex = concatenatedString.IndexOf("(");
            int endIndex = concatenatedString.IndexOf(")");

            if (startIndex != -1 && endIndex != -1 && startIndex < endIndex)
            {
                return concatenatedString.Substring(startIndex + 1, endIndex - startIndex - 1).Trim();
            }

            return concatenatedString; // Return the original string if no code is found
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidateSignupForm() == true)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to register?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if (result == DialogResult.OK)
                {
                    string firstName = txtFname.Text.Trim();
                    string lastName = txtLname.Text.Trim();
                    DateTime dob = DateOfBirth.Value;
                    string studentNumber = txtStudentNumber.Text.Trim();
                    string email = txtEmailAddress.Text.Trim();
                    string phone = txtPhoneNumber.Text.Trim();

                    // Extract faculty code from the selected item
                    string facultySelectedItem = cmbFaculty.SelectedItem.ToString();
                    string facultyCode = ExtractCodeFromConcatenatedString(facultySelectedItem);

                    // Extract school code from the selected item
                    string schoolSelectedItem = cmbSchool.SelectedItem.ToString();
                    string schoolCode = ExtractCodeFromConcatenatedString(schoolSelectedItem);

                    string password = txtConfirmPassword.Text.Trim();
                    string yos = numericUpDownYOS.Value.ToString();

                    InsertStudentInformation(studentNumber, firstName, lastName, dob, email, phone, facultyCode, schoolCode, password, yos, GetDegreeType());
                }
                else if (result == DialogResult.Cancel)
                {
                    MessageBox.Show("Registration cancelled");
                    Home home = new Home();
                    this.Visible = false;
                    home.ShowDialog();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Visible = false;
            home.ShowDialog();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !checkBoxShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !checkBoxShowPassword.Checked;
        }
    }
}