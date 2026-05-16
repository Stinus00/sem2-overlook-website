namespace OverwatchAdminApp
{
    partial class AddGroup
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
            cbtnAdd = new CustomComponents.cButton();
            ctbUname = new CustomComponents.cTextBox();
            lblUName = new Label();
            SuspendLayout();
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
            cbtnAdd.Location = new Point(12, 295);
            cbtnAdd.Name = "cbtnAdd";
            cbtnAdd.Size = new Size(500, 67);
            cbtnAdd.TabIndex = 10;
            cbtnAdd.Text = "Add";
            cbtnAdd.TextColor = Color.MediumSlateBlue;
            cbtnAdd.UseVisualStyleBackColor = false;
            cbtnAdd.Click += cbtnAdd_Click;
            // 
            // ctbUname
            // 
            ctbUname.BorderColor = Color.MediumSlateBlue;
            ctbUname.BorderFocusColor = Color.HotPink;
            ctbUname.BorderRadius = 50;
            ctbUname.BorderSize = 2;
            ctbUname.Font = new Font("Segoe UI", 14F);
            ctbUname.Location = new Point(12, 166);
            ctbUname.Multiline = false;
            ctbUname.Name = "ctbUname";
            ctbUname.NumericStyle = false;
            ctbUname.Padding = new Padding(10, 7, 10, 7);
            ctbUname.PasswordChar = false;
            ctbUname.PercentageStyle = false;
            ctbUname.PlaceholderColor = Color.DarkGray;
            ctbUname.PlaceholderText = "";
            ctbUname.Size = new Size(500, 66);
            ctbUname.TabIndex = 9;
            ctbUname.Texts = "";
            ctbUname.UnderlinedStyle = true;
            // 
            // lblUName
            // 
            lblUName.AutoSize = true;
            lblUName.Font = new Font("Segoe UI", 12F);
            lblUName.Location = new Point(12, 118);
            lblUName.Name = "lblUName";
            lblUName.Size = new Size(105, 45);
            lblUName.TabIndex = 8;
            lblUName.Text = "Name";
            lblUName.Click += lblUName_Click;
            // 
            // AddGroup
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 450);
            Controls.Add(cbtnAdd);
            Controls.Add(ctbUname);
            Controls.Add(lblUName);
            Name = "AddGroup";
            Text = "AddGroup";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomComponents.cButton cbtnAdd;
        private CustomComponents.cTextBox ctbUname;
        private Label lblUName;
    }
}