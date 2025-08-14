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
    public partial class Lecturer_Signup : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Lecturer_Signup()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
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
            if (DateOfBirth.Value >= currentDate)
            {
                MessageBox.Show("Please enter a valid Date of Birth.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DateOfBirth.Focus();
                return false;
            }

            // Check if Lecturer Number is empty
            if (string.IsNullOrWhiteSpace(txtLecturerNumber.Text))
            {
                MessageBox.Show("Please enter your Student Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLecturerNumber.Focus();
                return false;
            }

            // Check if Email Address is empty or in an invalid format (basic check)
            if (string.IsNullOrWhiteSpace(txtEmailAddress.Text) || !txtEmailAddress.Text.Contains("@wits.ac.za"))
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

        private void ClearFields()
        {
            //clear all fields
            txtFname.Clear();
            txtLname.Clear();
            DateOfBirth.Value = DateTime.Now;
            txtLecturerNumber.Clear();
            txtEmailAddress.Clear();
            txtPhoneNumber.Clear();
            clbModules.ClearSelected();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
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
        private void InsertLecturerInformation(string lecturerNumber, string firstName, string lastName, DateTime dob, string email, string phone, string password, string officeInfo)
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Insert data into the LECTURER table
                    string insertStudentQuery = "INSERT INTO LECTURER (Lect_No,Lect_Fname,Lect_Lname,DateOfBirth,Office_Info,EmailAddress,Phone_Number) VALUES (@Lect_No,@Lect_Fname,@Lect_Lname, @DateOfBirth,@Office_Info,@EmailAddress,@Phone_Number)";
                    using (OleDbCommand insertStudentCommand = new OleDbCommand(insertStudentQuery, connection))
                    {
                        insertStudentCommand.Parameters.AddWithValue("Lect_No", lecturerNumber);
                        insertStudentCommand.Parameters.AddWithValue("Lect_Fname", firstName);
                        insertStudentCommand.Parameters.AddWithValue("Lect_Lname", lastName);
                        insertStudentCommand.Parameters.AddWithValue("DateOfBirth", dob);
                        insertStudentCommand.Parameters.AddWithValue("Office_Info", officeInfo);
                        insertStudentCommand.Parameters.AddWithValue("EmailAddress", email);
                        insertStudentCommand.Parameters.AddWithValue("Phone_Number", phone);

                        insertStudentCommand.ExecuteNonQuery();
                    }
                    connection.Close();
                    connection.Open();
                    // Insert into the LOGIN table
                    string loginInsertQuery = "INSERT INTO LOGIN (Username, [Password], User_Type) VALUES (@Username, @Password, @UserType)";
                    using (OleDbCommand loginCommand = new OleDbCommand(loginInsertQuery, connection))
                    {
                        loginCommand.Parameters.AddWithValue("Username", lecturerNumber);
                        loginCommand.Parameters.AddWithValue("Password", password);
                        loginCommand.Parameters.AddWithValue("UserType", "lecturer");

                        loginCommand.ExecuteNonQuery();
                    }
                    connection.Close();
                    connection.Open();
                    // Insert module taught
                    foreach (var selectedModule in clbModules.CheckedItems)
                    {
                        string moduleCode = ExtractCodeFromConcatenatedString(selectedModule.ToString());
                        string insertModuleQuery = "INSERT INTO LECTURER_COURSES (Lect_No, Module_Code) VALUES (@Lect_No, @Module_Code)";
                        using (OleDbCommand insertModuleCommand = new OleDbCommand(insertModuleQuery, connection))
                        {
                            insertModuleCommand.Parameters.AddWithValue("Lect_No", lecturerNumber);
                            insertModuleCommand.Parameters.AddWithValue("Module_Code", moduleCode);

                            insertModuleCommand.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("You are registered!", "Signup successful");
                    UserData.LecturerNumber = lecturerNumber;
                    Lecturer_Home lecturerHome = new Lecturer_Home();
                    this.Visible = false;
                    lecturerHome.ShowDialog();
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
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Visible = false;
            home.ShowDialog();
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (ValidateSignupForm() == true)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to register?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if (result == DialogResult.OK)
                {
                    string firstName = txtFname.Text.Trim();
                    string lastName = txtLname.Text.Trim();
                    DateTime dob = DateOfBirth.Value;
                    string lecturerNumber = txtLecturerNumber.Text.Trim();
                    string email = txtEmailAddress.Text.Trim();
                    string phone = txtPhoneNumber.Text.Trim();
                    string officeInfo = txtOfficeInfo.Text.Trim();
                    string password = txtConfirmPassword.Text.Trim();

                    InsertLecturerInformation(lecturerNumber, firstName, lastName, dob, email, phone,password, officeInfo);
                }
                else if (result == DialogResult.Cancel)
                {
                    MessageBox.Show("Registration cancelled");
                }
            }
        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !checkBoxShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !checkBoxShowPassword.Checked;
        }
    }
}
