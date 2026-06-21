using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ApartmentManagement;

namespace PROJECT1
{
    public partial class History : Form
    {
        public History()
        {
            InitializeComponent();
        }

        // Load the visitor history when the page opens.
        private void History_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        // Reads all visitor rows that belong to the logged-in resident
        // and shows them in the table.
        private void LoadHistory()
        {
            try
            {
                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT id            AS 'ID',
                               visitor_name  AS 'Visitor Name',
                               visitor_type  AS 'Visitor Type',
                               arrival_time  AS 'Arrival Time',
                               status        AS 'Status'
                        FROM visitors
                        WHERE apartment_number = @apartment";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@apartment", Session.ApartmentNumber);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // UPDATE: saves whatever was typed into the selected row.
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            try
            {
                // Read the values from the selected row (by column position).
                int    id      = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                string name    = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                string type    = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                string arrival = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                string status  = dataGridView1.CurrentRow.Cells[4].Value.ToString();

                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        UPDATE visitors
                        SET visitor_name = @name,
                            visitor_type = @type,
                            arrival_time = @arrival,
                            status       = @status
                        WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@arrival", arrival);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record updated!");
                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DELETE: removes the selected visitor after a confirmation.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this visitor?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM visitors WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // REFRESH: reload the table.
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }

        // BACK: return to the Residential Dashboard.
        private void btnBack_Click(object sender, EventArgs e)
        {
            ResidentialDashboard dash = new ResidentialDashboard();
            dash.Show();
            this.Hide();
        }
    }
}
