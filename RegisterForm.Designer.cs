namespace PROJECT1
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelWhite;
        private System.Windows.Forms.Label lblBlock;
        private System.Windows.Forms.Label lblApartment;
        private System.Windows.Forms.Label lblNumResidents;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.ComboBox cmbBlock;
        private System.Windows.Forms.TextBox txtApartment;
        private System.Windows.Forms.TextBox txtNumResidents;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelWhite = new System.Windows.Forms.Panel();
            this.lblBlock = new System.Windows.Forms.Label();
            this.lblApartment = new System.Windows.Forms.Label();
            this.lblNumResidents = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.cmbBlock = new System.Windows.Forms.ComboBox();
            this.txtApartment = new System.Windows.Forms.TextBox();
            this.txtNumResidents = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.panelWhite.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(40, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Resident Registration";
            //
            // panelWhite (the white card that holds the form)
            //
            this.panelWhite.BackColor = System.Drawing.Color.White;
            this.panelWhite.Controls.Add(this.lblBlock);
            this.panelWhite.Controls.Add(this.lblApartment);
            this.panelWhite.Controls.Add(this.lblNumResidents);
            this.panelWhite.Controls.Add(this.lblName);
            this.panelWhite.Controls.Add(this.lblPhone);
            this.panelWhite.Controls.Add(this.lblEmail);
            this.panelWhite.Controls.Add(this.lblPassword);
            this.panelWhite.Controls.Add(this.cmbBlock);
            this.panelWhite.Controls.Add(this.txtApartment);
            this.panelWhite.Controls.Add(this.txtNumResidents);
            this.panelWhite.Controls.Add(this.txtName);
            this.panelWhite.Controls.Add(this.txtPhone);
            this.panelWhite.Controls.Add(this.txtEmail);
            this.panelWhite.Controls.Add(this.txtPassword);
            this.panelWhite.Controls.Add(this.btnRegister);
            this.panelWhite.Location = new System.Drawing.Point(40, 110);
            this.panelWhite.Name = "panelWhite";
            this.panelWhite.Size = new System.Drawing.Size(820, 620);
            //
            // lblBlock
            //
            this.lblBlock.AutoSize = true;
            this.lblBlock.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblBlock.Location = new System.Drawing.Point(80, 60);
            this.lblBlock.Name = "lblBlock";
            this.lblBlock.Text = "Block :";
            //
            // lblApartment
            //
            this.lblApartment.AutoSize = true;
            this.lblApartment.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblApartment.Location = new System.Drawing.Point(80, 130);
            this.lblApartment.Name = "lblApartment";
            this.lblApartment.Text = "Apartment Number :";
            //
            // lblNumResidents
            //
            this.lblNumResidents.AutoSize = true;
            this.lblNumResidents.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNumResidents.Location = new System.Drawing.Point(80, 200);
            this.lblNumResidents.Name = "lblNumResidents";
            this.lblNumResidents.Text = "Number of Residents :";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblName.Location = new System.Drawing.Point(80, 270);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Resident Names :";
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPhone.Location = new System.Drawing.Point(80, 340);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone Number :";
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEmail.Location = new System.Drawing.Point(80, 410);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email :";
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPassword.Location = new System.Drawing.Point(80, 480);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Password :";
            //
            // cmbBlock
            //
            this.cmbBlock.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbBlock.Location = new System.Drawing.Point(360, 57);
            this.cmbBlock.Name = "cmbBlock";
            this.cmbBlock.Size = new System.Drawing.Size(360, 30);
            //
            // txtApartment
            //
            this.txtApartment.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtApartment.Location = new System.Drawing.Point(360, 127);
            this.txtApartment.Name = "txtApartment";
            this.txtApartment.Size = new System.Drawing.Size(360, 30);
            //
            // txtNumResidents
            //
            this.txtNumResidents.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNumResidents.Location = new System.Drawing.Point(360, 197);
            this.txtNumResidents.Name = "txtNumResidents";
            this.txtNumResidents.Size = new System.Drawing.Size(360, 30);
            //
            // txtName
            //
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtName.Location = new System.Drawing.Point(360, 267);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(360, 30);
            //
            // txtPhone
            //
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPhone.Location = new System.Drawing.Point(360, 337);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(360, 30);
            //
            // txtEmail
            //
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmail.Location = new System.Drawing.Point(360, 407);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(360, 30);
            //
            // txtPassword
            //
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.Location = new System.Drawing.Point(360, 477);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(360, 30);
            //
            // btnRegister
            //
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(310, 540);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(170, 55);
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // RegisterForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(900, 770);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelWhite);
            this.Name = "RegisterForm";
            this.Text = "Resident Registration";
            this.Load += new System.EventHandler(this.RegisterForm_Load);
            this.panelWhite.ResumeLayout(false);
            this.panelWhite.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
