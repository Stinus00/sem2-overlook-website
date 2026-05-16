namespace OverwatchAdminApp
{
    partial class AddEditProduct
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
            ctbPname = new CustomComponents.cTextBox();
            ctbPrice = new CustomComponents.cTextBox();
            ctbDesc = new CustomComponents.cTextBox();
            cbType = new ComboBox();
            cbSize = new ComboBox();
            cbtnAddEdit = new CustomComponents.cButton();
            lblPname = new Label();
            lblPrice = new Label();
            lblDesc = new Label();
            SuspendLayout();
            // 
            // ctbPname
            // 
            ctbPname.BorderColor = Color.MediumSlateBlue;
            ctbPname.BorderFocusColor = Color.HotPink;
            ctbPname.BorderRadius = 50;
            ctbPname.BorderSize = 2;
            ctbPname.Font = new Font("Segoe UI", 14F);
            ctbPname.Location = new Point(17, 89);
            ctbPname.Multiline = false;
            ctbPname.Name = "ctbPname";
            ctbPname.NumericStyle = false;
            ctbPname.Padding = new Padding(10, 7, 10, 7);
            ctbPname.PasswordChar = false;
            ctbPname.PercentageStyle = false;
            ctbPname.PlaceholderColor = Color.DarkGray;
            ctbPname.PlaceholderText = "";
            ctbPname.Size = new Size(500, 66);
            ctbPname.TabIndex = 7;
            ctbPname.Texts = "";
            ctbPname.UnderlinedStyle = true;
            // 
            // ctbPrice
            // 
            ctbPrice.BorderColor = Color.MediumSlateBlue;
            ctbPrice.BorderFocusColor = Color.HotPink;
            ctbPrice.BorderRadius = 50;
            ctbPrice.BorderSize = 2;
            ctbPrice.Font = new Font("Segoe UI", 14F);
            ctbPrice.Location = new Point(17, 224);
            ctbPrice.Multiline = false;
            ctbPrice.Name = "ctbPrice";
            ctbPrice.NumericStyle = true;
            ctbPrice.Padding = new Padding(10, 7, 10, 7);
            ctbPrice.PasswordChar = false;
            ctbPrice.PercentageStyle = false;
            ctbPrice.PlaceholderColor = Color.DarkGray;
            ctbPrice.PlaceholderText = "";
            ctbPrice.Size = new Size(500, 66);
            ctbPrice.TabIndex = 8;
            ctbPrice.Texts = "";
            ctbPrice.UnderlinedStyle = true;
            // 
            // ctbDesc
            // 
            ctbDesc.BorderColor = Color.MediumSlateBlue;
            ctbDesc.BorderFocusColor = Color.HotPink;
            ctbDesc.BorderRadius = 50;
            ctbDesc.BorderSize = 2;
            ctbDesc.Font = new Font("Segoe UI", 14F);
            ctbDesc.Location = new Point(541, 89);
            ctbDesc.Multiline = false;
            ctbDesc.Name = "ctbDesc";
            ctbDesc.NumericStyle = false;
            ctbDesc.Padding = new Padding(10, 7, 10, 7);
            ctbDesc.PasswordChar = false;
            ctbDesc.PercentageStyle = false;
            ctbDesc.PlaceholderColor = Color.DarkGray;
            ctbDesc.PlaceholderText = "";
            ctbDesc.Size = new Size(500, 66);
            ctbDesc.TabIndex = 9;
            ctbDesc.Texts = "";
            ctbDesc.UnderlinedStyle = true;
            // 
            // cbType
            // 
            cbType.DropDownHeight = 120;
            cbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbType.Font = new Font("Segoe UI", 14F);
            cbType.FormattingEnabled = true;
            cbType.IntegralHeight = false;
            cbType.Location = new Point(590, 169);
            cbType.Name = "cbType";
            cbType.Size = new Size(400, 58);
            cbType.TabIndex = 11;
            cbType.SelectedIndexChanged += cbType_SelectedIndexChanged;
            // 
            // cbSize
            // 
            cbSize.DropDownHeight = 120;
            cbSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSize.Font = new Font("Segoe UI", 14F);
            cbSize.FormattingEnabled = true;
            cbSize.IntegralHeight = false;
            cbSize.Location = new Point(590, 233);
            cbSize.Name = "cbSize";
            cbSize.Size = new Size(400, 58);
            cbSize.TabIndex = 12;
            // 
            // cbtnAddEdit
            // 
            cbtnAddEdit.BackColor = Color.Lavender;
            cbtnAddEdit.BackgroundColor = Color.Lavender;
            cbtnAddEdit.BorderColor = Color.MediumSlateBlue;
            cbtnAddEdit.BorderRadius = 60;
            cbtnAddEdit.BorderSize = 3;
            cbtnAddEdit.FlatAppearance.BorderSize = 0;
            cbtnAddEdit.FlatStyle = FlatStyle.Flat;
            cbtnAddEdit.Font = new Font("Segoe UI", 14F);
            cbtnAddEdit.ForeColor = Color.MediumSlateBlue;
            cbtnAddEdit.Location = new Point(342, 319);
            cbtnAddEdit.Name = "cbtnAddEdit";
            cbtnAddEdit.Size = new Size(381, 100);
            cbtnAddEdit.TabIndex = 13;
            cbtnAddEdit.Text = "Add";
            cbtnAddEdit.TextColor = Color.MediumSlateBlue;
            cbtnAddEdit.UseVisualStyleBackColor = false;
            cbtnAddEdit.Click += cbtnAddEdit_Click;
            // 
            // lblPname
            // 
            lblPname.AutoSize = true;
            lblPname.Font = new Font("Segoe UI", 12F);
            lblPname.Location = new Point(17, 54);
            lblPname.Name = "lblPname";
            lblPname.Size = new Size(225, 45);
            lblPname.TabIndex = 14;
            lblPname.Text = "Product Name";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 12F);
            lblPrice.Location = new Point(17, 176);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(89, 45);
            lblPrice.TabIndex = 15;
            lblPrice.Text = "Price";
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Segoe UI", 12F);
            lblDesc.Location = new Point(541, 54);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(182, 45);
            lblDesc.TabIndex = 16;
            lblDesc.Text = "Description";
            // 
            // AddEditProduct
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1083, 434);
            Controls.Add(lblDesc);
            Controls.Add(lblPrice);
            Controls.Add(lblPname);
            Controls.Add(cbtnAddEdit);
            Controls.Add(cbSize);
            Controls.Add(cbType);
            Controls.Add(ctbDesc);
            Controls.Add(ctbPrice);
            Controls.Add(ctbPname);
            Name = "AddEditProduct";
            Text = "AddEditProduct";
            Load += AddEditProduct_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomComponents.cComboBox ccbType;
        private CustomComponents.cComboBox ccbSize;
        private CustomComponents.cTextBox ctbPname;
        private CustomComponents.cTextBox ctbPrice;
        private CustomComponents.cTextBox ctbDesc;
        private ComboBox cbType;
        private ComboBox cbSize;
        private CustomComponents.cButton cbtnAddEdit;
        private Label lblPname;
        private Label lblPrice;
        private Label lblDesc;
    }
}