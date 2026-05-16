namespace CustomComponents
{
    partial class cAnnouncementMessage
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
            lblTitle = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            lblDesc = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F);
            lblTitle.Location = new Point(165, -1);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(81, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Snow;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblDesc);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(5, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(631, 148);
            panel1.TabIndex = 4;
            panel1.Click += cItemSelect_Click;
            panel1.DoubleClick += cItemSelect_DoubleClick;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(2, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(157, 139);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblDesc
            // 
            lblDesc.Location = new Point(186, 44);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(440, 98);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "Description";
            // 
            // cAnnouncementMessage
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "cAnnouncementMessage";
            Padding = new Padding(5);
            Size = new Size(641, 158);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Panel panel1;
        private Label lblDesc;
        private PictureBox pictureBox1;
    }
}
