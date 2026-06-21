using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ApartmentManagement;

namespace PROJECT1
{
    public partial class SecurityDashboard : Form
    {
        // True while we are filling the table, so we don't try to save
        // to the database while the rows are still being added.
        private bool isLoading = false;

        public SecurityDashboard()
        {
            InitializeComponent();
        }

        private void SecurityDashboard_Load(object sender, EventArgs e)
        {
            BuildColumns();
            LoadVisitors();
        }

        // Build the table columns by hand so the Status column can be a dropdown.
        private void BuildColumns()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            // Hidden column that stores the database id (used when saving status).
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "id";
            colId.HeaderText = "id";
            colId.Visible = false;
            dataGridView1.Columns.Add(colId);

            DataGridViewTextBoxColumn colVehicle = new DataGridViewTextBoxColumn();
            colVehicle.Name = "vehicle";
            colVehicle.HeaderText = "Vehicle number";
            colVehicle.ReadOnly = true;
            dataGridView1.Columns.Add(colVehicle);

            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "name";
            colName.HeaderText = "Visitor name";
            colName.ReadOnly = true;
            dataGridView1.Columns.Add(colName);

            DataGridViewTextBoxColumn colType = new DataGridViewTextBoxColumn();
            colType.Name = "type";
            colType.HeaderText = "Type";
            colType.ReadOnly = true;
            dataGridView1.Columns.Add(colType);

            DataGridViewTextBoxColumn colArrival = new DataGridViewTextBoxColumn();
            colArrival.Name = "arrival";
            colArrival.HeaderText = "Arrival";
            colArrival.ReadOnly = true;
            dataGridView1.Columns.Add(colArrival);

            // The editable Status dropdown.
            DataGridViewComboBoxColumn colStatus = new DataGridViewComboBoxColumn();
            colStatus.Name = "status";
            colStatus.HeaderText = "Status";
            colStatus.Items.Add("Pending");
            colStatus.Items.Add("Accepted");
            colStatus.Items.Add("Reject");
            dataGridView1.Columns.Add(colStatus);
        }

        // Load every visitor request into the table.
        private void LoadVisitors()
        {
            try
            {
                isLoading = true;
                dataGridView1.Rows.Clear();

                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT id, vehicle_number, visitor_name, " +
                                   "visitor_type, arrival_time, status FROM visitors";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dataGridView1.Rows.Add(
                            reader["id"].ToString(),
                            reader["vehicle_number"].ToString(),
                            reader["visitor_name"].ToString(),
                            reader["visitor_type"].ToString(),
                            reader["arrival_time"].ToString(),
                            reader["status"].ToString());
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }

        // Make the dropdown commit its value immediately when changed.
        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // When the security guard changes the Status, save it to the database.
        // NOTE: We update using the hidden "id" column - never the vehicle number -
        // which avoids the "input string was not in a correct format" error.
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore changes that happen while the table is being filled.
            if (isLoading)
                return;

            if (e.RowIndex < 0)
                return;

            // Only react to changes in the Status column.
            if (dataGridView1.Columns[e.ColumnIndex].Name != "status")
                return;

            try
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
                string newStatus = dataGridView1.Rows[e.RowIndex].Cells["status"].Value.ToString();

                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE visitors SET status = @status WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadVisitors();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}
