using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace KuduConnect
{
    public partial class Student_Book_New_Consultation : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        private List<string> courseCodeList;
        private List<string> lecturerList;
        private List<string> timeSlotList;

        public Student_Book_New_Consultation()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            connection = new OleDbConnection(connectionString);

            courseCodeList = new List<string>();
            lecturerList = new List<string>();
            timeSlotList = new List<string>();

            PopulateCourseCodeComboBox();
        }

        public Student_Consultations.Consultation NewConsultation
        {
            get
            {
                Student_Consultations.Consultation consultation = new Student_Consultations.Consultation
                {
                    Lecturer = cmbLecturer.SelectedItem.ToString(),
                    Date = dateTimePicker.Value,
                    TimeSlot = cmbTimeSlot.SelectedItem.ToString(),
                    CourseCode = cmbCourseCode.SelectedItem.ToString(),
                    Type = radIndividual.Checked ? "Individual" : "Group",
                    Venue = lblVenue.Text,
                    Status = "Pending"
                };
                return consultation;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to create a new booking?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                InsertNewConsultation(NewConsultation);
                MessageBox.Show("A NEW CONSULTATION HAS BEEN BOOKED", "SUCCESS");
                this.Visible = false;
            }
            else if (result == DialogResult.Cancel)
            {
            }
        }

        private void PopulateCourseCodeComboBox()
        {
            try
            {
                connection.Close();
                connection.Open();
                string query = "SELECT DISTINCT Module_Code FROM STUDENT_COURSE_REGISTRATION WHERE Student_Number = @studentNumber";
                OleDbCommand command = new OleDbCommand(query, connection);
                command.Parameters.AddWithValue("@studentNumber", UserData.StudentNumber);
                OleDbDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string moduleCode = reader["Module_Code"].ToString();
                    courseCodeList.Add(moduleCode);
                    cmbCourseCode.Items.Add(moduleCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving course code data: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void cmbCourseCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedModuleCode = cmbCourseCode.SelectedItem.ToString();
            PopulateLecturerComboBox(selectedModuleCode);
        }
        private void PopulateLecturerComboBox(string moduleCode)
        {
            try
            {
                connection.Close();
                connection.Open();
                string query = "SELECT DISTINCT LC.Lect_No FROM LECTURER_COURSES LC WHERE LC.Module_Code = @moduleCode";
                OleDbCommand command = new OleDbCommand(query, connection);
                command.Parameters.AddWithValue("@moduleCode", moduleCode);
                OleDbDataReader reader = command.ExecuteReader();

                lecturerList.Clear();
                cmbLecturer.Items.Clear();

                while (reader.Read())
                {
                    string lecturer = reader["Lect_No"].ToString();
                    lecturerList.Add(lecturer);
                    cmbLecturer.Items.Add(lecturer);
                }

                cmbLecturer.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving lecturer data: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void cmbLecturer_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedLecturer = cmbLecturer.SelectedItem.ToString();
            PopulateVenueLabel();
        }
        private void PopulateVenueLabel()
        {
            try
            {
                connection.Close();
                connection.Open();
                string selectedLecturer = cmbLecturer.SelectedItem as string;

                if (!string.IsNullOrEmpty(selectedLecturer))
                {
                    string query = "SELECT Office_Info FROM LECTURER WHERE Lect_No = @lecturer";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    command.Parameters.AddWithValue("@lecturer", selectedLecturer);
                    object venue = command.ExecuteScalar();

                    if (venue != null)
                    {
                        lblVenue.Text = venue.ToString();
                        lblVenue.Visible = true;
                        PopulateDateTimePicker();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving venue data: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void PopulateDateTimePicker()
        {
            // Check if both lecturer and module are selected
            if (cmbLecturer.SelectedItem != null && cmbCourseCode.SelectedItem != null)
            {
                string selectedLecturer = cmbLecturer.SelectedItem.ToString();
                string selectedModuleCode = cmbCourseCode.SelectedItem.ToString();

                try
                {
                    using (connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();

                        // Query the distinct dates from the TIMESLOT table for the selected lecturer and module
                        string query = "SELECT DISTINCT TimeSlot_Date FROM TIMESLOT WHERE Lecturer_No = @lecturer AND Course_Code = @moduleCode";
                        OleDbCommand command = new OleDbCommand(query, connection);
                        command.Parameters.AddWithValue("@lecturer", selectedLecturer);
                        command.Parameters.AddWithValue("@moduleCode", selectedModuleCode);

                        OleDbDataReader reader = command.ExecuteReader();

                        // Create a list to store the available dates
                        List<DateTime> availableDates = new List<DateTime>();

                        while (reader.Read())
                        {
                            // Parse the date from the database and add it to the list
                            if (DateTime.TryParse(reader["TimeSlot_Date"].ToString(), out DateTime date))
                            {
                                availableDates.Add(date.Date);
                            }
                        }

                        // Set the date restrictions for the dateTimePicker
                        dateTimePicker.MinDate = availableDates.Min();
                        dateTimePicker.MaxDate = availableDates.Max();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving available dates: " + ex.Message);
                }
            }
        }
        private void PopulateTimeSlotComboBox()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString)) {
                    connection.Open();
                    string lecturer = cmbLecturer.SelectedItem.ToString();
                    string moduleCode = cmbCourseCode.SelectedItem.ToString();
                    string query = "SELECT TimeSlot_Time FROM TIMESLOT WHERE Lecturer_No = @lecturer AND Course_Code = @moduleCode AND TimeSlot_Date = @date";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    command.Parameters.AddWithValue("@lecturer", lecturer);
                    command.Parameters.AddWithValue("@moduleCode", moduleCode);
                    command.Parameters.AddWithValue("@date", dateTimePicker.Value.Date);
                    OleDbDataReader reader = command.ExecuteReader();

                    timeSlotList.Clear();
                    cmbTimeSlot.Items.Clear();

                    while (reader.Read())
                    {
                        string timeSlot = reader["TimeSlot_Time"].ToString();
                        timeSlotList.Add(timeSlot);
                        cmbTimeSlot.Items.Add(timeSlot);
                    }

                    cmbTimeSlot.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving time slot data: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        public class RandomNumberGenerator
        {
            private static readonly Random random = new Random();

            public static int GenerateRandom4DigitNumber()
            {
                // Generate a random number between 1000 and 9999 (inclusive)
                int randomNumber = random.Next(1000, 10000);
                return randomNumber;
            }
        }
        public void InsertNewConsultation(Student_Consultations.Consultation newConsultation)
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO CONSULTATION (ConsultationID, Lect_No, Student_No, Office_Info, Course_Code, Type, Status, Consult_Date, Consult_Time) VALUES (@ConsultationID, @Lect_No, @Student_No, @Office_Info, @Course_Code, @Type, @Status, @Consult_Date, @Consult_Time)";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    command.Parameters.AddWithValue("@ConsultationID", RandomNumberGenerator.GenerateRandom4DigitNumber());
                    command.Parameters.AddWithValue("@Lect_No", newConsultation.Lecturer);
                    command.Parameters.AddWithValue("@Student_No", UserData.StudentNumber);
                    command.Parameters.AddWithValue("@Office_Info", newConsultation.Venue);
                    command.Parameters.AddWithValue("@Course_Code", newConsultation.CourseCode);
                    command.Parameters.AddWithValue("@Type", newConsultation.Type);
                    command.Parameters.AddWithValue("@Status", newConsultation.Status);
                    command.Parameters.AddWithValue("@Consult_Date", newConsultation.Date);
                    command.Parameters.AddWithValue("@Consult_Time", newConsultation.TimeSlot);

                    command.ExecuteNonQuery();

                    string deleteTimeslotQuery = "DELETE FROM TIMESLOT WHERE Lecturer_No = @Lecturer_No AND Course_Code = @Course_Code AND TimeSlot_Date = @TimeSlot_Date AND TimeSlot_Time = @TimeSlot_Time";
                    using (OleDbCommand deleteTimeslotCommand = new OleDbCommand(deleteTimeslotQuery, connection))
                    {
                        deleteTimeslotCommand.Parameters.AddWithValue("Lecturer_No", newConsultation.Lecturer);
                        deleteTimeslotCommand.Parameters.AddWithValue("Course_Code", newConsultation.CourseCode);
                        deleteTimeslotCommand.Parameters.AddWithValue("TimeSlot_Date", newConsultation.Date);
                        deleteTimeslotCommand.Parameters.AddWithValue("TimeSlot_Time", newConsultation.TimeSlot);

                        deleteTimeslotCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting consultation: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void cmbLecturer_Click(object sender, EventArgs e)
        {
            string selectedModuleCode = cmbCourseCode.SelectedItem.ToString();
            PopulateLecturerComboBox(selectedModuleCode);
        }
        private void lblVenue_Click(object sender, EventArgs e)
        {
            PopulateVenueLabel();
        }
        private void cmbTimeSlot_Click(object sender, EventArgs e)
        {
            PopulateTimeSlotComboBox();
        }
    }
}
