namespace OverwatchAdminApp
{
    partial class AddEditUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUName = new Label();
            lblEmail = new Label();
            ctbEmail = new CustomComponents.cTextBox();
            ctbUname = new CustomComponents.cTextBox();
            cbtnAdd = new CustomComponents.cButton();
            SuspendLayout();
            // 
            // lblUName
            // 
            lblUName.AutoSize = true;
            lblUName.Font = new Font("Segoe UI", 12F);
            lblUName.Location = new Point(61, 125);
            lblUName.Name = "lblUName";
            lblUName.Size = new Size(163, 45);
            lblUName.TabIndex = 3;
            lblUName.Text = "Username";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F);
            lblEmail.Location = new Point(61, 254);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(96, 45);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // ctbEmail
            // 
            ctbEmail.BorderColor = Color.MediumSlateBlue;
            ctbEmail.BorderFocusColor = Color.HotPink;
            ctbEmail.BorderRadius = 50;
            ctbEmail.BorderSize = 2;
            ctbEmail.Font = new Font("Segoe UI", 14F);
            ctbEmail.Location = new Point(61, 302);
            ctbEmail.Multiline = false;
            ctbEmail.Name = "ctbEmail";
            ctbEmail.NumericStyle = false;
            ctbEmail.Padding = new Padding(10, 7, 10, 7);
            ctbEmail.PasswordChar = false;
            ctbEmail.PercentageStyle = false;
            ctbEmail.PlaceholderColor = Color.DarkGray;
            ctbEmail.PlaceholderText = "";
            ctbEmail.Size = new Size(500, 66);
            ctbEmail.TabIndex = 5;
            ctbEmail.Texts = "";
            ctbEmail.UnderlinedStyle = true;
            // 
            // ctbUname
            // 
            ctbUname.BorderColor = Color.MediumSlateBlue;
            ctbUname.BorderFocusColor = Color.HotPink;
            ctbUname.BorderRadius = 50;
            ctbUname.BorderSize = 2;
            ctbUname.Font = new Font("Segoe UI", 14F);
            ctbUname.Location = new Point(61, 173);
            ctbUname.Multiline = false;
            ctbUname.Name = "ctbUname";
            ctbUname.NumericStyle = false;
            ctbUname.Padding = new Padding(10, 7, 10, 7);
            ctbUname.PasswordChar = false;
            ctbUname.PercentageStyle = false;
            ctbUname.PlaceholderColor = Color.DarkGray;
            ctbUname.PlaceholderText = "";
            ctbUname.Size = new Size(500, 66);
            ctbUname.TabIndex = 6;
            ctbUname.Texts = "";
            ctbUname.UnderlinedStyle = true;
            // 
            // cbtnAdd
            // 
            cbtnAdd.BackColor = Color.Lavender;
            cbtnAdd.BackgroundColor = Color.Lavender;
            cbtnAdd.BorderColor = Color.MediumSlateBlue;
            cbtnAdd.BorderRadius = 60;
            cbtnAdd.BorderSize = 3;
            cbtnAdd.FlatAppearance.BorderSize = 0;
            cbtnAdd.FlatStyle = FlatStyle.Flat;
            cbtnAdd.Font = new Font("Segoe UI", 12F);
            cbtnAdd.ForeColor = Color.MediumSlateBlue;
            cbtnAdd.Location = new Point(61, 407);
            cbtnAdd.Name = "cbtnAdd";
            cbtnAdd.Size = new Size(500, 67);
            cbtnAdd.TabIndex = 7;
            cbtnAdd.Text = "Add";
            cbtnAdd.TextColor = Color.MediumSlateBlue;
            cbtnAdd.UseVisualStyleBackColor = false;
            cbtnAdd.Click += cbtnAdd_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(611, 515);
            Controls.Add(cbtnAdd);
            Controls.Add(ctbUname);
            Controls.Add(ctbEmail);
            Controls.Add(lblEmail);
            Controls.Add(lblUName);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomComponents.cButton cButton1;
        private CustomComponents.cButton cButton2;
        private CustomComponents.cButton cButton3;
        private CustomComponents.cTextBox ctbEmail;
        private CustomComponents.cTextBox ctbUname;
        private Label lblUName;
        private Label lblEmail;
        private CustomComponents.cButton cbtnAdd;
    }
}