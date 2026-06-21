using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ApartmentManagement;

namespace PROJECT1
{
    public partial class ManagementDashboard : Form
    {
        public ManagementDashboard()
        {
            InitializeComponent();
        }

        private void ManagementDashboard_Load(object sender, EventArgs e)
        {
            LoadResidents();
        }

        // Show all registered residents in the table.
        private void LoadResidents()
        {
            try
            {
                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT id,
                               apartment_number AS 'Apartment',
                               block_name       AS 'Block',
                               resident_name    AS 'Resident Name'
                        FROM residents";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;

                    // Keep the id available for editing, but hide it from view.
                    if (dataGridView1.Columns.Contains("id"))
                        dataGridView1.Columns["id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Add New Resident: open the registration page.
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm();
            reg.Show();
            this.Hide();
        }

        // Edit: save the changes typed into the selected row.
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a resident first.");
                return;
            }

            try
            {
                int    id        = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
                string apartment = dataGridView1.CurrentRow.Cells["Apartment"].Value.ToString();
                string block     = dataGridView1.CurrentRow.Cells["Block"].Value.ToString();
                string name      = dataGridView1.CurrentRow.Cells["Resident Name"].Value.ToString();

                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        UPDATE residents
                        SET apartment_number = @apartment,
                            block_name       = @block,
                            resident_name    = @name
                        WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@apartment", apartment);
                    cmd.Parameters.AddWithValue("@block", block);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Resident updated!");
                LoadResidents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadResidents();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}
