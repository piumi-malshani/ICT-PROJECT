using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ApartmentManagement;

namespace PROJECT1
{
    public partial class ResidentialDashboard : Form
    {
        public ResidentialDashboard()
        {
            InitializeComponent();
        }

        // Fill the "Select Type" combo box when the form opens.
        private void ResidentialDashboard_Load(object sender, EventArgs e)
        {
            cmbType.Items.Clear();
            cmbType.Items.Add("Uber Eats");
            cmbType.Items.Add("Uber");
            cmbType.Items.Add("PickMe");
            cmbType.Items.Add("Helago");
            cmbType.Items.Add("Other");
        }

        // SEND button: save the visitor request to the database.
        private void btnSend_Click(object sender, EventArgs e)
        {
            // All fields are required.
            if (cmbType.Text == "" ||
                txtVisitorName.Text == "" ||
                txtVehicle.Text == "" ||
                txtArrival.Text == "")
            {
                MessageBox.Show("fill all the fields", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO visitors
                        (apartment_number, visitor_type, visitor_name, vehicle_number, arrival_time, status)
                        VALUES
                        (@apartment, @type, @name, @vehicle, @arrival, 'Pending')";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@apartment", Session.ApartmentNumber);
                    cmd.Parameters.AddWithValue("@type", cmbType.Text);
                    cmd.Parameters.AddWithValue("@name", txtVisitorName.Text);
                    cmd.Parameters.AddWithValue("@vehicle", txtVehicle.Text);
                    cmd.Parameters.AddWithValue("@arrival", txtArrival.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Visitor request submitted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the form for the next request.
                cmbType.SelectedIndex = -1;
                txtVisitorName.Text = "";
                txtVehicle.Text = "";
                txtArrival.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // History button: open the Visitor History page.
        private void btnHistory_Click(object sender, EventArgs e)
        {
            History history = new History();
            history.Show();
            this.Hide();
        }

        // Back button: return to the Login page.
        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}
