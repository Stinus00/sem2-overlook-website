namespace OverwatchAdminApp
{
    partial class AddUser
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
            lblUName = new Label();
            comboBox1 = new ComboBox();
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
            cbtnAdd.Location = new Point(12, 248);
            cbtnAdd.Name = "cbtnAdd";
            cbtnAdd.Size = new Size(500, 67);
            cbtnAdd.TabIndex = 13;
            cbtnAdd.Text = "Add";
            cbtnAdd.TextColor = Color.MediumSlateBlue;
            cbtnAdd.UseVisualStyleBackColor = false;
            cbtnAdd.Click += cbtnAdd_Click;
            // 
            // lblUName
            // 
            lblUName.AutoSize = true;
            lblUName.Font = new Font("Segoe UI", 12F);
            lblUName.Location = new Point(12, 71);
            lblUName.Name = "lblUName";
            lblUName.Size = new Size(84, 45);
            lblUName.TabIndex = 11;
            lblUName.Text = "User";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 16F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(12, 119);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(497, 67);
            comboBox1.TabIndex = 14;
            // 
            // AddUser
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(521, 450);
            Controls.Add(comboBox1);
            Controls.Add(cbtnAdd);
            Controls.Add(lblUName);
            Name = "AddUser";
            Text = "AddUser";
            Load += AddUser_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomComponents.cButton cbtnAdd;
        private Label lblUName;
        private ComboBox comboBox1;
    }
}