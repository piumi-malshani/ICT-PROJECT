using System;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ApartmentManagement;   // gives us the Database class

namespace PROJECT1
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        // Fill the Block combo box with A - H when the form loads.
        private void RegisterForm_Load(object sender, EventArgs e)
        {
            cmbBlock.Items.Clear();
            cmbBlock.Items.Add("A");
            cmbBlock.Items.Add("B");
            cmbBlock.Items.Add("C");
            cmbBlock.Items.Add("D");
            cmbBlock.Items.Add("E");
            cmbBlock.Items.Add("F");
            cmbBlock.Items.Add("G");
            cmbBlock.Items.Add("H");

            // DropDownList stops the user from typing their own block value.
            cmbBlock.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // Runs when the user clicks the blue "Register" button.
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // ---------- 1. EMPTY FIELD CHECK ----------
            if (cmbBlock.Text == "" ||
                txtApartment.Text == "" ||
                txtNumResidents.Text == "" ||
                txtName.Text == "" ||
                txtPhone.Text == "" ||
                txtEmail.Text == "" ||
                txtPassword.Text == "")
            {
                MessageBox.Show("Please fill all fields!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------- 2. APARTMENT NUMBER ----------
            // The spec asks for a numeric apartment number. The original screenshots
            // used 3-digit values (101, 234), so we accept 3 or 4 digits here.
            // To force exactly 4 digits, change the length check to:  != 4
            if (!txtApartment.Text.All(char.IsDigit) ||
                txtApartment.Text.Length < 3 || txtApartment.Text.Length > 4)
            {
                MessageBox.Show("wrong apartment number", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------- 3. NUMBER OF RESIDENTS (1 - 5) ----------
            int residents;
            if (!int.TryParse(txtNumResidents.Text, out residents) ||
                residents < 1 || residents > 5)
            {
                MessageBox.Show("invalid information", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------- 4. RESIDENT NAME (letters and spaces only) ----------
            if (!txtName.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("invalid information", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------- 5. PHONE NUMBER (10 digits) ----------
            if (!txtPhone.Text.All(char.IsDigit) || txtPhone.Text.Length != 10)
            {
                MessageBox.Show("Invalid phone number! Must be 10 digits.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------- 6. EMAIL (must contain @ and .) ----------
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Invalid email address!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------- 7. SAVE TO DATABASE ----------
            try
            {
                Database db = new Database();
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO residents
                        (
                            block_name,
                            apartment_number,
                            number_of_residents,
                            resident_name,
                            phone_number,
                            email,
                            password
                        )
                        VALUES
                        (
                            @block,
                            @apartment,
                            @count,
                            @name,
                            @phone,
                            @email,
                            @password
                        )";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@block", cmbBlock.Text);
                    cmd.Parameters.AddWithValue("@apartment", txtApartment.Text);
                    cmd.Parameters.AddWithValue("@count", residents);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registration successful!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // After registering, go to the Login page (as required by the spec).
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
