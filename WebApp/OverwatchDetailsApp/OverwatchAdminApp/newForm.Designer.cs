namespace OverwatchAdminApp
{
    partial class newForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            btnRando = new Button();
            button1 = new Button();
            listBox2 = new ListBox();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.Dock = DockStyle.Right;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(311, 0);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(333, 762);
            listBox1.TabIndex = 0;
            // 
            // btnRando
            // 
            btnRando.Dock = DockStyle.Top;
            btnRando.Location = new Point(0, 0);
            btnRando.Name = "btnRando";
            btnRando.Size = new Size(311, 68);
            btnRando.TabIndex = 1;
            btnRando.Text = "GenerateRandomNames";
            btnRando.UseVisualStyleBackColor = true;
            btnRando.Click += btnRando_Click;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Top;
            button1.Location = new Point(0, 68);
            button1.Name = "button1";
            button1.Size = new Size(311, 70);
            button1.TabIndex = 2;
            button1.Text = "CheckDuplicateName";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox2
            // 
            listBox2.Dock = DockStyle.Right;
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(644, 0);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(352, 762);
            listBox2.TabIndex = 3;
            // 
            // newForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(996, 762);
            Controls.Add(button1);
            Controls.Add(btnRando);
            Controls.Add(listBox1);
            Controls.Add(listBox2);
            Name = "newForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBox1;
        private Button btnRando;
        private Button button1;
        private ListBox listBox2;
    }
}
