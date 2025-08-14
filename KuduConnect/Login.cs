using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace KuduConnect
{
    public partial class Login : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Login()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("PLEASE ENTER A USERNAME AND PASSWORD");
            }
            if (radStudent.Checked == false && radLecturer.Checked == false && radAdmin.Checked == false)
            {
                MessageBox.Show("PLEASE SELECT A USER TYPE");
            }
            else
            {
                string GetUserType()
                {
                    if (radStudent.Checked)
                        return "student";
                    else if (radLecturer.Checked)
                        return "lecturer";
                    else if (radAdmin.Checked)
                        return "admin";
                    else
                        return string.Empty; // Handle this case as needed
                }

                string usertype = GetUserType();
                string username = txtUsername.Text;
                string password = txtPassword.Text;

                // Query to check if the username, password, and userType match in the LOGIN table
                string query = "SELECT COUNT(*) FROM LOGIN WHERE Username = @Username AND Password = @Password AND User_Type = @UserType";

                try
                {
                    connection.Open();
                    using (OleDbCommand command = new OleDbCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@UserType", usertype);

                        int count = (int)command.ExecuteScalar();

                        if (count > 0)
                        {
                            if (usertype == "student")
                            {
                                UserData.StudentNumber = txtUsername.Text;
                                // Successful login
                                MessageBox.Show("Login successful!");
                                // Proceed to student main menu
                                Student_Home studenthome = new Student_Home();
                                this.Visible = false;
                                studenthome.ShowDialog();
                            }
                            else if (usertype == "lecturer")
                            {
                                UserData.LecturerNumber = txtUsername.Text;
                                // Successful login
                                MessageBox.Show("Login successful!");
                                // Proceed to student main menu
                                Lecturer_Home lecturerthome = new Lecturer_Home();
                                this.Visible = false;
                                lecturerthome.ShowDialog();
                            }
                            else if (usertype == "admin")
                            {
                                UserData.AdminNumber = txtUsername.Text;
                                // Successful login
                                MessageBox.Show("Login successful!");
                                // Proceed to student main menu
                                Admin_Home adminhome = new Admin_Home();
                                this.Visible = false;
                                adminhome.ShowDialog();
                            }
                        }
                        else
                        {
                            // Invalid credentials
                            MessageBox.Show("Invalid username, password, or user type. Please try again.");
                        }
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
                
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Visible = false;
            home.ShowDialog();
        }
        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !checkBoxShowPassword.Checked;
        }
    }
}
