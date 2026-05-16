namespace CustomComponents
{
    partial class cUserBox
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            lblName = new Label();
            lblBattleTag = new Label();
            lblEmail = new Label();
            lblID = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(158, 154);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 16F);
            lblName.Location = new Point(167, 3);
            lblName.Name = "lblName";
            lblName.Size = new Size(138, 59);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // lblBattleTag
            // 
            lblBattleTag.AutoSize = true;
            lblBattleTag.Font = new Font("Segoe UI", 10F);
            lblBattleTag.Location = new Point(167, 94);
            lblBattleTag.Name = "lblBattleTag";
            lblBattleTag.Size = new Size(124, 37);
            lblBattleTag.TabIndex = 2;
            lblBattleTag.Text = "Battletag";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(167, 57);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(82, 37);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // lblID
            // 
            lblID.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 12F);
            lblID.Location = new Point(520, 3);
            lblID.Name = "lblID";
            lblID.RightToLeft = RightToLeft.Yes;
            lblID.Size = new Size(51, 45);
            lblID.TabIndex = 4;
            lblID.Text = "ID";
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblID);
            panel1.Controls.Add(lblName);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblBattleTag);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(10, 10);
            panel1.Name = "panel1";
            panel1.Size = new Size(574, 162);
            panel1.TabIndex = 5;
            panel1.Click += panel1_Click;
            // 
            // cUserBox
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "cUserBox";
            Padding = new Padding(10);
            Size = new Size(594, 182);
            Click += cUserBox_Click;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblName;
        private Label lblBattleTag;
        private Label lblEmail;
        private Label lblID;
        private Panel panel1;
    }
}
