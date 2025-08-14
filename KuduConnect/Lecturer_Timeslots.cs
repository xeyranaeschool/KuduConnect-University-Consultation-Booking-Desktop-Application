using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KuduConnect
{
    public partial class Lecturer_Timeslots : Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        private LecturerTimeslotManager timeslotManager = new LecturerTimeslotManager();
        public Lecturer_Timeslots()
        {
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
            dateTimePicker.Value = DateTime.Today;
            dateTimePicker.MinDate = DateTime.Today;
            dateTimePicker.MaxDate = new DateTime(2023, 10, 23);
            PopulateModulesComboBox();
            LoadTimeslotsDataFromDatabase();
        }
        public class LecturerTimeslotManager
        {
            // Dictionary to store timeslots for different modules
            private Dictionary<string, Dictionary<DateTime, List<string>>> moduleTimeslots;

            public LecturerTimeslotManager()
            {
                moduleTimeslots = new Dictionary<string, Dictionary<DateTime, List<string>>>();
            }

            // Method to add a timeslot for a specific module, date, and timeslot
            public void AddTimeslot(string moduleCode, DateTime date, string timeslot)
            {
                if (!moduleTimeslots.ContainsKey(moduleCode))
                {
                    moduleTimeslots[moduleCode] = new Dictionary<DateTime, List<string>>();
                }
                if (!moduleTimeslots[moduleCode].ContainsKey(date))
                {
                    moduleTimeslots[moduleCode][date] = new List<string>();
                }
                // Check if the date already exists, if so, append the timeslot
                if (moduleTimeslots[moduleCode][date].Contains(timeslot))
                {
                    return; // Timeslot already exists, no need to add it again
                }

                moduleTimeslots[moduleCode][date].Add(timeslot);
            }
            // Method to get timeslots for a specific module and date
            public List<string> GetTimeslots(string moduleCode, DateTime date)
            {
                if (moduleTimeslots.ContainsKey(moduleCode) && moduleTimeslots[moduleCode].ContainsKey(date))
                {
                    return moduleTimeslots[moduleCode][date];
                }

                return null; // Module or date not found
            }

            // Method to remove a specific date and its timeslots for a module
            public void RemoveTimeslot(string moduleCode, DateTime date)
            {
                if (moduleTimeslots.ContainsKey(moduleCode) && moduleTimeslots[moduleCode].ContainsKey(date))
                {
                    moduleTimeslots[moduleCode].Remove(date);
                }
            }
            public void ClearTimeslotsForDateAndModule(DateTime date, string moduleCode)
            {
                if (moduleTimeslots.ContainsKey(moduleCode) && moduleTimeslots[moduleCode].ContainsKey(date))
                {
                    moduleTimeslots[moduleCode][date].Clear();
                }
            }
            public void PrintAllTimeslots()
            {
                foreach (var module in moduleTimeslots)
                {
                    string moduleCode = module.Key;
                    Console.WriteLine($"Module: {moduleCode}");

                    foreach (var dateTimeslots in module.Value)
                    {
                        DateTime date = dateTimeslots.Key;
                        List<string> timeslots = dateTimeslots.Value;

                        Console.WriteLine($"  Date: {date.ToShortDateString()}");

                        foreach (string timeslot in timeslots)
                        {
                            Console.WriteLine($"    Timeslot: {timeslot}");
                        }
                    }
                }
            }
        }
        private void PopulateModulesComboBox()
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();
                    string moduleQuery = "SELECT Module_Code FROM LECTURER_COURSES WHERE Lect_No = @lecturerID";
                    OleDbCommand moduleCommand = new OleDbCommand(moduleQuery, connection);
                    moduleCommand.Parameters.AddWithValue("@lecturerID", UserData.LecturerNumber);

                    OleDbDataReader moduleReader = moduleCommand.ExecuteReader();

                    while (moduleReader.Read())
                    {
                        string moduleCode = moduleReader["Module_Code"].ToString();
                        cmbModuleTaught.Items.Add(moduleCode);
                    }

                    moduleReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving module information: " + ex.Message);
            }
        }
        private void LoadTimeslotsDataFromDatabase()
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Course_Code, TimeSlot_Date, TimeSlot_Time FROM TIMESLOT WHERE Lecturer_No = @Lecturer_No";
                    OleDbCommand command = new OleDbCommand(query, connection);
                    command.Parameters.AddWithValue("@Lecturer_No", UserData.LecturerNumber);
                    OleDbDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        string module = reader["Course_Code"].ToString();
                        DateTime date = DateTime.Parse(reader["TimeSlot_Date"].ToString());
                        string timeSlot = reader["TimeSlot_Time"].ToString();
                        timeslotManager.AddTimeslot(module, date, timeSlot);
                    }
                    reader.Close();
                    timeslotManager.PrintAllTimeslots();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading timeslots data from the database: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void LoadAndDisplayTimeslots(string module, DateTime date)
        {
            // Clear all checked items
            for (int i = 0; i < checkedListBoxTimeslots.Items.Count; i++)
            {
                checkedListBoxTimeslots.SetItemChecked(i, false);
            }

            // Get the timeslots for the selected module and date from the data structure
            List<string> savedTimeslots = timeslotManager.GetTimeslots(module, date);

            if (savedTimeslots != null)
            {
                // Check the relevant items in the CheckedListBox based on your data
                foreach (var timeslot in savedTimeslots)
                {
                    int index = checkedListBoxTimeslots.Items.IndexOf(timeslot);
                    if (index >= 0)
                    {
                        checkedListBoxTimeslots.SetItemChecked(index, true);
                    }
                }
            }
        }

        private void UpdateTimeslotsData(string module, DateTime date, List<string> selectedTimeslots)
        {
            timeslotManager.ClearTimeslotsForDateAndModule(date, module);
            foreach (var timeslot in selectedTimeslots)
            {
                timeslotManager.AddTimeslot(module, date, timeslot);
            }
        }
        private void UpdateTimeslotsInDatabase(string module, DateTime date, List<string> timeslots)
        {
            try
            {
                using (connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Delete existing timeslots for the module and date
                    string deleteQuery = "DELETE FROM TIMESLOT WHERE Course_Code = @module AND TimeSlot_Date = @date";
                    OleDbCommand deleteCommand = new OleDbCommand(deleteQuery, connection);
                    deleteCommand.Parameters.AddWithValue("@module", module);
                    deleteCommand.Parameters.AddWithValue("@date", date.ToShortDateString());
                    deleteCommand.ExecuteNonQuery();

                    // Insert new timeslots if timeslots is not null
                    if (timeslots != null)
                    {
                        foreach (string timeslot in timeslots)
                        {
                            if (!string.IsNullOrEmpty(timeslot))
                            {
                                string insertQuery = "INSERT INTO TIMESLOT (Lecturer_No, Course_Code, TimeSlot_Date, TimeSlot_Time) VALUES (@lectNum, @module, @date, @timeslot)";
                                OleDbCommand insertCommand = new OleDbCommand(insertQuery, connection);
                                insertCommand.Parameters.AddWithValue("@lectNum", UserData.LecturerNumber);
                                insertCommand.Parameters.AddWithValue("@module", module);
                                insertCommand.Parameters.AddWithValue("@date", date.ToShortDateString());
                                insertCommand.Parameters.AddWithValue("@timeslot", timeslot);
                                insertCommand.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating the database: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        private void DateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            string selectedModule = cmbModuleTaught.SelectedItem.ToString();
            DateTime selectedDate = dateTimePicker.Value;
            LoadAndDisplayTimeslots(selectedModule, selectedDate);
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            Lecturer_Home lecturer_Home = new Lecturer_Home();
            this.Visible = false;
            lecturer_Home.ShowDialog();
        }
        private void btnUpdateAll_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to update all timeslots?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                string selectedModule = cmbModuleTaught.SelectedItem.ToString();

                // Get the date range from the DateTimePicker
                DateTime startDate = dateTimePicker.MinDate;
                DateTime endDate = dateTimePicker.MaxDate;
                timeslotManager.PrintAllTimeslots();
                for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    UpdateTimeslotsInDatabase(selectedModule, date, timeslotManager.GetTimeslots(selectedModule, date));
                }
            }
            else if (result == DialogResult.Cancel)
            {
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string selectedModule = cmbModuleTaught.SelectedItem.ToString();
            DateTime selectedDate = dateTimePicker.Value;
            List<string> selectedTimeslots = new List<string>();

            foreach (var item in checkedListBoxTimeslots.CheckedItems)
            {
                selectedTimeslots.Add(item.ToString());
            }
            UpdateTimeslotsData(selectedModule, selectedDate, selectedTimeslots);
        }

        private void btnLoadTimeSlots_Click(object sender, EventArgs e)
        {
            string selectedModule = cmbModuleTaught.SelectedItem.ToString();
            DateTime selectedDate = dateTimePicker.Value;
            LoadAndDisplayTimeslots(selectedModule, selectedDate);
        }
    }
}