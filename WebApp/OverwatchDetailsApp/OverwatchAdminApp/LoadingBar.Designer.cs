namespace OverwatchAdminApp
{
    partial class LoadingBar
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
            pbHeroes = new ProgressBar();
            lblLoadingName = new Label();
            lblLoaded = new Label();
            SuspendLayout();
            // 
            // pbHeroes
            // 
            pbHeroes.Dock = DockStyle.Bottom;
            pbHeroes.ForeColor = Color.Lime;
            pbHeroes.Location = new Point(0, 72);
            pbHeroes.Name = "pbHeroes";
            pbHeroes.Size = new Size(800, 92);
            pbHeroes.TabIndex = 0;
            // 
            // lblLoadingName
            // 
            lblLoadingName.AutoSize = true;
            lblLoadingName.Font = new Font("Segoe UI", 12F);
            lblLoadingName.Location = new Point(12, 10);
            lblLoadingName.Name = "lblLoadingName";
            lblLoadingName.Size = new Size(134, 45);
            lblLoadingName.TabIndex = 1;
            lblLoadingName.Text = "Loading";
            // 
            // lblLoaded
            // 
            lblLoaded.AutoSize = true;
            lblLoaded.Font = new Font("Segoe UI", 12F);
            lblLoaded.Location = new Point(546, 10);
            lblLoaded.Name = "lblLoaded";
            lblLoaded.RightToLeft = RightToLeft.Yes;
            lblLoaded.Size = new Size(242, 45);
            lblLoaded.TabIndex = 2;
            lblLoaded.Text = "LoadedNumber";
            lblLoaded.TextAlign = ContentAlignment.TopRight;
            // 
            // LoadingBar
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 164);
            Controls.Add(lblLoaded);
            Controls.Add(lblLoadingName);
            Controls.Add(pbHeroes);
            Name = "LoadingBar";
            Text = "LoadingBar";
            Load += LoadingBar_Load;
            Shown += LoadingBar_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar pbHeroes;
        private Label lblLoadingName;
        private Label lblLoaded;
    }
}