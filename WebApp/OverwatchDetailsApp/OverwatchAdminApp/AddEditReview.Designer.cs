namespace OverwatchAdminApp
{
    partial class AddEditReview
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
            lblTitle = new Label();
            lblLocation = new Label();
            ctbTitle = new CustomComponents.cTextBox();
            cbtnAdd = new CustomComponents.cButton();
            ctbID = new CustomComponents.cTextBox();
            rtbDescription = new RichTextBox();
            ctbLocation = new CustomComponents.cTextBox();
            cbPerson = new ComboBox();
            lblDesc = new Label();
            lblPerson = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F);
            lblTitle.Location = new Point(61, 125);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(81, 45);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Title";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 12F);
            lblLocation.Location = new Point(61, 254);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(141, 45);
            lblLocation.TabIndex = 4;
            lblLocation.Text = "Location";
            // 
            // ctbTitle
            // 
            ctbTitle.BorderColor = Color.MediumSlateBlue;
            ctbTitle.BorderFocusColor = Color.HotPink;
            ctbTitle.BorderRadius = 50;
            ctbTitle.BorderSize = 2;
            ctbTitle.Font = new Font("Segoe UI", 14F);
            ctbTitle.Location = new Point(61, 173);
            ctbTitle.Multiline = false;
            ctbTitle.Name = "ctbTitle";
            ctbTitle.NumericStyle = false;
            ctbTitle.Padding = new Padding(10, 7, 10, 7);
            ctbTitle.PasswordChar = false;
            ctbTitle.PercentageStyle = false;
            ctbTitle.PlaceholderColor = Color.DarkGray;
            ctbTitle.PlaceholderText = "";
            ctbTitle.Size = new Size(500, 66);
            ctbTitle.TabIndex = 6;
            ctbTitle.Texts = "";
            ctbTitle.UnderlinedStyle = true;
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
            cbtnAdd.Location = new Point(61, 523);
            cbtnAdd.Name = "cbtnAdd";
            cbtnAdd.Size = new Size(1082, 67);
            cbtnAdd.TabIndex = 7;
            cbtnAdd.Text = "Add";
            cbtnAdd.TextColor = Color.MediumSlateBlue;
            cbtnAdd.UseVisualStyleBackColor = false;
            cbtnAdd.Click += cbtnAdd_Click;
            // 
            // ctbID
            // 
            ctbID.BorderColor = Color.MediumSlateBlue;
            ctbID.BorderFocusColor = Color.HotPink;
            ctbID.BorderRadius = 0;
            ctbID.BorderSize = 2;
            ctbID.Enabled = false;
            ctbID.Location = new Point(61, 62);
            ctbID.Multiline = true;
            ctbID.Name = "ctbID";
            ctbID.NumericStyle = false;
            ctbID.Padding = new Padding(10, 7, 10, 7);
            ctbID.PasswordChar = false;
            ctbID.PercentageStyle = false;
            ctbID.PlaceholderColor = Color.DarkGray;
            ctbID.PlaceholderText = "";
            ctbID.Size = new Size(500, 60);
            ctbID.TabIndex = 8;
            ctbID.Texts = "";
            ctbID.UnderlinedStyle = false;
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(643, 173);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(500, 307);
            rtbDescription.TabIndex = 9;
            rtbDescription.Text = "";
            // 
            // ctbLocation
            // 
            ctbLocation.BorderColor = Color.MediumSlateBlue;
            ctbLocation.BorderFocusColor = Color.HotPink;
            ctbLocation.BorderRadius = 50;
            ctbLocation.BorderSize = 2;
            ctbLocation.Font = new Font("Segoe UI", 14F);
            ctbLocation.Location = new Point(61, 302);
            ctbLocation.Multiline = false;
            ctbLocation.Name = "ctbLocation";
            ctbLocation.NumericStyle = false;
            ctbLocation.Padding = new Padding(10, 7, 10, 7);
            ctbLocation.PasswordChar = false;
            ctbLocation.PercentageStyle = false;
            ctbLocation.PlaceholderColor = Color.DarkGray;
            ctbLocation.PlaceholderText = "";
            ctbLocation.Size = new Size(500, 66);
            ctbLocation.TabIndex = 10;
            ctbLocation.Texts = "";
            ctbLocation.UnderlinedStyle = true;
            // 
            // cbPerson
            // 
            cbPerson.Font = new Font("Segoe UI", 14F);
            cbPerson.FormattingEnabled = true;
            cbPerson.Location = new Point(73, 422);
            cbPerson.Name = "cbPerson";
            cbPerson.Size = new Size(474, 58);
            cbPerson.TabIndex = 11;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Segoe UI", 12F);
            lblDesc.Location = new Point(643, 125);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(182, 45);
            lblDesc.TabIndex = 12;
            lblDesc.Text = "Description";
            // 
            // lblPerson
            // 
            lblPerson.AutoSize = true;
            lblPerson.Font = new Font("Segoe UI", 12F);
            lblPerson.Location = new Point(61, 374);
            lblPerson.Name = "lblPerson";
            lblPerson.Size = new Size(143, 45);
            lblPerson.TabIndex = 13;
            lblPerson.Text = "Made By";
            lblPerson.Click += label1_Click;
            // 
            // AddEditReview
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1194, 633);
            Controls.Add(lblPerson);
            Controls.Add(lblDesc);
            Controls.Add(cbPerson);
            Controls.Add(ctbLocation);
            Controls.Add(rtbDescription);
            Controls.Add(ctbID);
            Controls.Add(cbtnAdd);
            Controls.Add(ctbTitle);
            Controls.Add(lblLocation);
            Controls.Add(lblTitle);
            Name = "AddEditReview";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomComponents.cButton cButton1;
        private CustomComponents.cButton cButton2;
        private CustomComponents.cButton cButton3;
        private CustomComponents.cTextBox ctbTitle;
        private Label lblTitle;
        private Label lblLocation;
        private CustomComponents.cButton cbtnAdd;
        private CustomComponents.cTextBox ctbID;
        private RichTextBox rtbDescription;
        private CustomComponents.cTextBox ctbLocation;
        private ComboBox cbPerson;
        private Label lblDesc;
        private Label lblPerson;
    }
}