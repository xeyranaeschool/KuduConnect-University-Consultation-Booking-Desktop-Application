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
    public partial class Lecturer_Profile : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Lecturer_Profile()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
            PopulateLecturerInformation();
        }
        private void PopulateLecturerInformation()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string lecturerNumber = UserData.LecturerNumber;

                    // Query to fetch lecturer information from LECTURER table
                    string lecturerQuery = "SELECT Lect_Fname,Lect_Lname,DateOfBirth,Office_Info,EmailAddress,Phone_Number FROM LECTURER WHERE Lect_No = @lecturerNumber";
                    OleDbCommand lecturerCommand = new OleDbCommand(lecturerQuery, connection);
                    lecturerCommand.Parameters.AddWithValue("@lecturerNumber", lecturerNumber);
                    OleDbDataReader lecturerReader = lecturerCommand.ExecuteReader();

                    if (lecturerReader.Read())
                    {
                        // Populate text boxes, masked text box, and date time picker
                        txtFirstName.Text = lecturerReader["Lect_Fname"].ToString();
                        txtLastName.Text = lecturerReader["Lect_Lname"].ToString();
                        txtLecturerNumber.Text = lecturerNumber;
                        txtEmailAddress.Text = lecturerReader["EmailAddress"].ToString();
                        mskPhoneNumber.Text = lecturerReader["Phone_Number"].ToString();
                        txtOfficeInfo.Text = lecturerReader["Office_Info"].ToString();

                        // Check for NULL value in Date_of_Birth column
                        if (lecturerReader["DateOfBirth"] != DBNull.Value)
                        {
                            dtpDateOfBirth.Value = Convert.ToDateTime(lecturerReader["DateOfBirth"]);
                        }
                        else
                        {
                            // Handle NULL value case, e.g., set a default date or show a message
                            dtpDateOfBirth.Value = DateTime.Now;
                        }
                    }

                    lecturerReader.Close();

                    // Query to fetch faculty and school information from LECTURER_COURSES table
                    string courseQuery = "SELECT Module_Code FROM LECTURER_COURSES WHERE Lect_No = @lecturerNumber";
                    OleDbCommand courseCommand = new OleDbCommand(courseQuery, connection);
                    courseCommand.Parameters.AddWithValue("@lecturerNumber", lecturerNumber);
                    OleDbDataReader courseReader = courseCommand.ExecuteReader();
                    List<string> taughtCourses = new List<string>();
                    while (courseReader.Read())
                    {
                        taughtCourses.Add(courseReader["Module_Code"].ToString());
                    }

                    foreach (string itemToCheck in taughtCourses)
                    {
                        listBoxModules.Items.Add(itemToCheck);
                    }
                    courseReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving lecturer information: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            Lecturer_Home lecturer_Home = new Lecturer_Home();
            this.Visible = false;
            lecturer_Home.ShowDialog();
        }
    }
}
