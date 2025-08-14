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
using static KuduConnect.Student_Consultations;

namespace KuduConnect
{
    public partial class Lecturer_Consultations : Form
    {
        private List<Consultation> lecturerConsultations;
        private int lecturerId;
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public Lecturer_Consultations()
        {
            InitializeComponent();
            lecturerConsultations = new List<Consultation>();
            lecturerId = int.Parse(UserData.LecturerNumber);
            connection = new OleDbConnection(connectionString);
            DisplayConsultations();
        }
        public class Consultation
        {
            public int ConsultationId { get; set; }
            public string Student { get; set; }
            public DateTime Date { get; set; }
            public string TimeSlot { get; set; }
            public string CourseCode { get; set; }
            public string Type { get; set; }
            public string Venue { get; set; }
            public string Status { get; set; }
        }
        private List<Consultation> GetLecturerConsultations(int lecturerId)
        {
            List<Consultation> consultations = new List<Consultation>();

            try
            {
                connection.Open();
                string query = "SELECT * FROM CONSULTATION WHERE Lect_No = @lecturerId";
                OleDbCommand command = new OleDbCommand(query, connection);
                command.Parameters.AddWithValue("@lecturerId", lecturerId);
                OleDbDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Consultation consultation = new Consultation
                    {
                        ConsultationId = (int)reader["ConsultationId"],
                        Student = reader["Student_No"].ToString(),
                        Date = reader.GetDateTime(reader.GetOrdinal("Consult_Date")), // Retrieve DateTime correctly
                        TimeSlot = reader["Consult_Time"].ToString(),
                        CourseCode = reader["Course_Code"].ToString(),
                        Type = reader["Type"].ToString(),
                        Venue = reader["Office_Info"].ToString(),
                        Status = reader["Status"].ToString()
                    };
                    consultations.Add(consultation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving consultations: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return consultations;
        }
        private void DisplayConsultations()
        {
            lecturerConsultations = GetLecturerConsultations(lecturerId);
            lecturerConsultations = lecturerConsultations.OrderBy(c => c.Date).ToList();

            listBox1.Items.Clear();

            if (lecturerConsultations.Count == 0)
            {
                listBox1.Items.Add("NO CONSULTATIONS");
            }
            else
            {
                int consultationNumber = lecturerConsultations.Count;
                foreach (Consultation consultation in lecturerConsultations)
                {
                    listBox1.Items.Add($"CONSULTATION #{consultationNumber}");
                    consultationNumber--;
                }
            }
        }
        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem.ToString() != "NO CONSULTATIONS")
            {
                int selectedIndex = listBox1.SelectedIndex;
                if (selectedIndex >= 0)
                {
                    string selectedItemText = listBox1.Items[selectedIndex].ToString();
                    int consultationNumber = int.Parse(selectedItemText.Split('#')[1].Trim());
                    Consultation selectedConsultation = lecturerConsultations[consultationNumber - 1];
                    ShowConsultationDetailsPopup(selectedConsultation);
                }
            }
        }
        private void ShowConsultationDetailsPopup(Consultation consultation)
        {
            using (ConsualtationView consultationPopup = new ConsualtationView())
            {
                consultationPopup.SetConsultationDetails(consultation);
                consultationPopup.ShowDialog();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Lecturer_Home lecturerhome = new Lecturer_Home();
            this.Visible = false;
            lecturerhome.Visible = true;
        }
    }
}
