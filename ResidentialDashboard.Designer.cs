namespace PROJECT1
{
    partial class ResidentialDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblVisitorName;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.Label lblArrival;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtVisitorName;
        private System.Windows.Forms.TextBox txtVehicle;
        private System.Windows.Forms.TextBox txtArrival;
        private System.Windows.Forms.Button btnSend;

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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.lblType = new System.Windows.Forms.Label();
            this.lblVisitorName = new System.Windows.Forms.Label();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.lblArrival = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.txtVisitorName = new System.Windows.Forms.TextBox();
            this.txtVehicle = new System.Windows.Forms.TextBox();
            this.txtArrival = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(40, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Residential Dashboard";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.Location = new System.Drawing.Point(40, 110);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Add visitors details";
            //
            // btnBack
            //
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.Location = new System.Drawing.Point(640, 35);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 35);
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            //
            // btnHistory
            //
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHistory.Location = new System.Drawing.Point(640, 105);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(90, 35);
            this.btnHistory.Text = "History";
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            //
            // lblType
            //
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblType.Location = new System.Drawing.Point(40, 215);
            this.lblType.Name = "lblType";
            this.lblType.Text = "Select Type";
            //
            // lblVisitorName
            //
            this.lblVisitorName.AutoSize = true;
            this.lblVisitorName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblVisitorName.Location = new System.Drawing.Point(40, 300);
            this.lblVisitorName.Name = "lblVisitorName";
            this.lblVisitorName.Text = "Name of the visitor";
            //
            // lblVehicle
            //
            this.lblVehicle.AutoSize = true;
            this.lblVehicle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblVehicle.Location = new System.Drawing.Point(40, 385);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Text = "Vehicle Number";
            //
            // lblArrival
            //
            this.lblArrival.AutoSize = true;
            this.lblArrival.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblArrival.Location = new System.Drawing.Point(40, 470);
            this.lblArrival.Name = "lblArrival";
            this.lblArrival.Text = "Arriving Time";
            //
            // cmbType
            //
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbType.Location = new System.Drawing.Point(250, 212);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(420, 30);
            //
            // txtVisitorName
            //
            this.txtVisitorName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtVisitorName.Location = new System.Drawing.Point(250, 297);
            this.txtVisitorName.Name = "txtVisitorName";
            this.txtVisitorName.Size = new System.Drawing.Size(420, 30);
            //
            // txtVehicle
            //
            this.txtVehicle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtVehicle.Location = new System.Drawing.Point(250, 382);
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.Size = new System.Drawing.Size(420, 30);
            //
            // txtArrival
            //
            this.txtArrival.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtArrival.Location = new System.Drawing.Point(250, 467);
            this.txtArrival.Name = "txtArrival";
            this.txtArrival.Size = new System.Drawing.Size(420, 30);
            //
            // btnSend
            //
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.Black;
            this.btnSend.Location = new System.Drawing.Point(250, 580);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(260, 80);
            this.btnSend.Text = "SEND";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // ResidentialDashboard
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(770, 720);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtArrival);
            this.Controls.Add(this.txtVehicle);
            this.Controls.Add(this.txtVisitorName);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.lblArrival);
            this.Controls.Add(this.lblVehicle);
            this.Controls.Add(this.lblVisitorName);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Name = "ResidentialDashboard";
            this.Text = "Residential Dashboard";
            this.Load += new System.EventHandler(this.ResidentialDashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
