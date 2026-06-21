using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ApartmentManagement;

namespace PROJECT1
{
    public partial class LoginForm : Form
    {
        // ---- Fixed login details for the non-resident accounts ----
        // (kept here so they are easy to find and change)
        private const string SecurityPassword   = "security123";
        private const string ManagementUsername = "admin";
        private const string ManagementPassword = "admin123";

        public LoginForm()
        {
            InitializeComponent();
        }

        // "Show password" checkbox: tick it to reveal the password.
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
                txtPassword.PasswordChar = '\0';   // show real text
            else
                txtPassword.PasswordChar = '*';    // hide with *
        }

        // "Clear" button empties both boxes.
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        // "LOGIN" button decides where to send the user.
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("invalid username or password", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------- SECURITY: username starts with "s" ----------
            if (user.StartsWith("s"))
            {
                if (pass == SecurityPassword)
                {
                    MessageBox.Show("Security login successful!");
                    SecurityDashboard sec = new SecurityDashboard();
                    sec.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("invalid username or password", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            // ---------- MANAGEMENT: username "admin" ----------
            if (user == ManagementUsername)
            {
                if (pass == ManagementPassword)
                {
                    ManagementDashboard mng = new ManagementDashboard();
                    mng.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("invalid username or password", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            // ---------- RESIDENT: username is an apartment number ----------
            try
            {
                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM residents " +
                                   "WHERE apartment_number = @user AND password = @pass";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@pass", pass);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        reader.Close();

                        // Remember which resident logged in.
                        Session.ApartmentNumber = user;

                        ResidentialDashboard dash = new ResidentialDashboard();
                        dash.Show();
                        this.Hide();
                    }
                    else
                    {
                        reader.Close();
                        MessageBox.Show("invalid username or password", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
