namespace WinFormsApp
{
    partial class CRUD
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
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "123", "banana", "email", "phonenumber23", "$120313", "Stocing", "MijnheerOel" }, -1);
            panelNavBar = new Panel();
            btnNavGroups = new CustomComponents.cButton();
            btnNavReviews = new CustomComponents.cButton();
            btnNavUpdateHeroes = new CustomComponents.cButton();
            btnNavProducts1 = new CustomComponents.cButton();
            btnNavEmployees1 = new CustomComponents.cButton();
            tcGetReviews = new TabPage();
            groupBox1 = new GroupBox();
            btnDeleteReview = new Button();
            btnEditReview = new Button();
            btnAddReview = new Button();
            lvReviews = new ListView();
            chReviewsID = new ColumnHeader();
            chReviewTitle = new ColumnHeader();
            chReviewDescription = new ColumnHeader();
            chReviewPersonPosted = new ColumnHeader();
            chReviewLocation = new ColumnHeader();
            tcUpdateHeroes = new TabPage();
            lvHeroes = new ListView();
            chHeroID = new ColumnHeader();
            chHeroDateChanged = new ColumnHeader();
            chHeroRole = new ColumnHeader();
            chHeroDesc = new ColumnHeader();
            panel1 = new Panel();
            btnFilter = new Button();
            comboBox1 = new ComboBox();
            cbtnTESTADDHERO = new CustomComponents.cButton();
            tcUsers = new TabPage();
            panel3 = new Panel();
            lbGroups = new ListBox();
            gbCrudDepartment = new GroupBox();
            btnDeleteUser = new Button();
            btnEditUser = new Button();
            btnCreateUser = new Button();
            lvUsers = new ListView();
            chDepartmentID = new ColumnHeader();
            chUserName = new ColumnHeader();
            chEmail = new ColumnHeader();
            chBattleTag = new ColumnHeader();
            tcProducts = new TabPage();
            groupBox2 = new GroupBox();
            btnDeleteProduct = new Button();
            btnEditProduct = new Button();
            btnAddProduct = new Button();
            lvProducts = new ListView();
            chID = new ColumnHeader();
            chName = new ColumnHeader();
            chDescription = new ColumnHeader();
            chPrice = new ColumnHeader();
            chDiscount = new ColumnHeader();
            chType = new ColumnHeader();
            chSize = new ColumnHeader();
            tabControlCrud = new TabControl();
            tcGroups = new TabPage();
            panel2 = new Panel();
            lbUsersInGroup = new ListBox();
            groupBox3 = new GroupBox();
            btnDeleteGroup = new Button();
            btnEditMembers = new Button();
            btnAddGroup = new Button();
            lvGroups = new ListView();
            chGroupID = new ColumnHeader();
            chGroupName = new ColumnHeader();
            panelNavBar.SuspendLayout();
            tcGetReviews.SuspendLayout();
            groupBox1.SuspendLayout();
            tcUpdateHeroes.SuspendLayout();
            panel1.SuspendLayout();
            tcUsers.SuspendLayout();
            gbCrudDepartment.SuspendLayout();
            tcProducts.SuspendLayout();
            groupBox2.SuspendLayout();
            tabControlCrud.SuspendLayout();
            tcGroups.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // panelNavBar
            // 
            panelNavBar.BackColor = Color.FromArgb(118, 168, 228);
            panelNavBar.Controls.Add(btnNavGroups);
            panelNavBar.Controls.Add(btnNavReviews);
            panelNavBar.Controls.Add(btnNavUpdateHeroes);
            panelNavBar.Controls.Add(btnNavProducts1);
            panelNavBar.Controls.Add(btnNavEmployees1);
            panelNavBar.Dock = DockStyle.Top;
            panelNavBar.Location = new Point(0, 0);
            panelNavBar.Name = "panelNavBar";
            panelNavBar.Size = new Size(1892, 130);
            panelNavBar.TabIndex = 6;
            // 
            // btnNavGroups
            // 
            btnNavGroups.BackColor = Color.FromArgb(118, 168, 228);
            btnNavGroups.BackgroundColor = Color.FromArgb(118, 168, 228);
            btnNavGroups.BorderColor = Color.Transparent;
            btnNavGroups.BorderRadius = 1;
            btnNavGroups.BorderSize = 0;
            btnNavGroups.Dock = DockStyle.Left;
            btnNavGroups.FlatAppearance.BorderSize = 0;
            btnNavGroups.FlatStyle = FlatStyle.Flat;
            btnNavGroups.ForeColor = Color.DarkBlue;
            btnNavGroups.Location = new Point(1103, 0);
            btnNavGroups.Name = "btnNavGroups";
            btnNavGroups.Size = new Size(300, 130);
            btnNavGroups.TabIndex = 8;
            btnNavGroups.Text = "Groups";
            btnNavGroups.TextColor = Color.DarkBlue;
            btnNavGroups.UseVisualStyleBackColor = false;
            btnNavGroups.Click += btnNavGroups_Click;
            // 
            // btnNavReviews
            // 
            btnNavReviews.BackColor = Color.FromArgb(118, 168, 228);
            btnNavReviews.BackgroundColor = Color.FromArgb(118, 168, 228);
            btnNavReviews.BorderColor = Color.Transparent;
            btnNavReviews.BorderRadius = 1;
            btnNavReviews.BorderSize = 0;
            btnNavReviews.Dock = DockStyle.Left;
            btnNavReviews.FlatAppearance.BorderSize = 0;
            btnNavReviews.FlatStyle = FlatStyle.Flat;
            btnNavReviews.ForeColor = Color.DarkBlue;
            btnNavReviews.Location = new Point(803, 0);
            btnNavReviews.Name = "btnNavReviews";
            btnNavReviews.Size = new Size(300, 130);
            btnNavReviews.TabIndex = 7;
            btnNavReviews.Text = "Reviews";
            btnNavReviews.TextColor = Color.DarkBlue;
            btnNavReviews.UseVisualStyleBackColor = false;
            btnNavReviews.Click += btnReviews_Click;
            // 
            // btnNavUpdateHeroes
            // 
            btnNavUpdateHeroes.BackColor = Color.FromArgb(118, 168, 228);
            btnNavUpdateHeroes.BackgroundColor = Color.FromArgb(118, 168, 228);
            btnNavUpdateHeroes.BorderColor = Color.Transparent;
            btnNavUpdateHeroes.BorderRadius = 1;
            btnNavUpdateHeroes.BorderSize = 0;
            btnNavUpdateHeroes.Dock = DockStyle.Left;
            btnNavUpdateHeroes.FlatAppearance.BorderSize = 0;
            btnNavUpdateHeroes.FlatStyle = FlatStyle.Flat;
            btnNavUpdateHeroes.ForeColor = Color.DarkBlue;
            btnNavUpdateHeroes.Location = new Point(503, 0);
            btnNavUpdateHeroes.Name = "btnNavUpdateHeroes";
            btnNavUpdateHeroes.Size = new Size(300, 130);
            btnNavUpdateHeroes.TabIndex = 0;
            btnNavUpdateHeroes.Text = "Update Heroes";
            btnNavUpdateHeroes.TextColor = Color.DarkBlue;
            btnNavUpdateHeroes.UseVisualStyleBackColor = false;
            btnNavUpdateHeroes.Click += cButton1_Click;
            // 
            // btnNavProducts1
            // 
            btnNavProducts1.BackColor = Color.FromArgb(118, 168, 228);
            btnNavProducts1.BackgroundColor = Color.FromArgb(118, 168, 228);
            btnNavProducts1.BorderColor = Color.Transparent;
            btnNavProducts1.BorderRadius = 0;
            btnNavProducts1.BorderSize = 0;
            btnNavProducts1.Dock = DockStyle.Left;
            btnNavProducts1.FlatAppearance.BorderSize = 0;
            btnNavProducts1.FlatStyle = FlatStyle.Flat;
            btnNavProducts1.ForeColor = Color.DarkBlue;
            btnNavProducts1.Location = new Point(275, 0);
            btnNavProducts1.Name = "btnNavProducts1";
            btnNavProducts1.Size = new Size(228, 130);
            btnNavProducts1.TabIndex = 6;
            btnNavProducts1.Text = "Products";
            btnNavProducts1.TextColor = Color.DarkBlue;
            btnNavProducts1.UseVisualStyleBackColor = false;
            btnNavProducts1.Click += btnNavProducts1_Click;
            // 
            // btnNavEmployees1
            // 
            btnNavEmployees1.BackColor = Color.FromArgb(88, 149, 222);
            btnNavEmployees1.BackgroundColor = Color.FromArgb(88, 149, 222);
            btnNavEmployees1.BorderColor = Color.Transparent;
            btnNavEmployees1.BorderRadius = 0;
            btnNavEmployees1.BorderSize = 0;
            btnNavEmployees1.Dock = DockStyle.Left;
            btnNavEmployees1.FlatAppearance.BorderSize = 0;
            btnNavEmployees1.FlatStyle = FlatStyle.Flat;
            btnNavEmployees1.ForeColor = Color.DarkBlue;
            btnNavEmployees1.Location = new Point(0, 0);
            btnNavEmployees1.Name = "btnNavEmployees1";
            btnNavEmployees1.Size = new Size(275, 130);
            btnNavEmployees1.TabIndex = 5;
            btnNavEmployees1.Text = "Users";
            btnNavEmployees1.TextColor = Color.DarkBlue;
            btnNavEmployees1.UseVisualStyleBackColor = false;
            btnNavEmployees1.Click += btnNavEmployee_Click;
            // 
            // tcGetReviews
            // 
            tcGetReviews.BackColor = Color.FromArgb(118, 168, 228);
            tcGetReviews.Controls.Add(groupBox1);
            tcGetReviews.Controls.Add(lvReviews);
            tcGetReviews.Location = new Point(8, 58);
            tcGetReviews.Margin = new Padding(6, 5, 6, 5);
            tcGetReviews.Name = "tcGetReviews";
            tcGetReviews.Padding = new Padding(20);
            tcGetReviews.Size = new Size(1876, 674);
            tcGetReviews.TabIndex = 5;
            tcGetReviews.Text = "Reviews";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(118, 168, 228);
            groupBox1.Controls.Add(btnDeleteReview);
            groupBox1.Controls.Add(btnEditReview);
            groupBox1.Controls.Add(btnAddReview);
            groupBox1.Dock = DockStyle.Bottom;
            groupBox1.Location = new Point(20, 480);
            groupBox1.Margin = new Padding(6, 5, 6, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(6, 5, 6, 5);
            groupBox1.Size = new Size(1836, 174);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            // 
            // btnDeleteReview
            // 
            btnDeleteReview.Dock = DockStyle.Fill;
            btnDeleteReview.Location = new Point(1165, 54);
            btnDeleteReview.Margin = new Padding(6, 5, 6, 5);
            btnDeleteReview.Name = "btnDeleteReview";
            btnDeleteReview.Size = new Size(665, 115);
            btnDeleteReview.TabIndex = 4;
            btnDeleteReview.Text = "Delete";
            btnDeleteReview.UseVisualStyleBackColor = true;
            btnDeleteReview.Click += btnDeleteReview_Click;
            // 
            // btnEditReview
            // 
            btnEditReview.Dock = DockStyle.Left;
            btnEditReview.Location = new Point(573, 54);
            btnEditReview.Margin = new Padding(6, 5, 6, 5);
            btnEditReview.Name = "btnEditReview";
            btnEditReview.Size = new Size(592, 115);
            btnEditReview.TabIndex = 3;
            btnEditReview.Text = "Edit";
            btnEditReview.UseVisualStyleBackColor = true;
            btnEditReview.Click += btnEditReview_Click;
            // 
            // btnAddReview
            // 
            btnAddReview.Dock = DockStyle.Left;
            btnAddReview.Location = new Point(6, 54);
            btnAddReview.Margin = new Padding(6, 5, 6, 5);
            btnAddReview.Name = "btnAddReview";
            btnAddReview.Size = new Size(567, 115);
            btnAddReview.TabIndex = 2;
            btnAddReview.Text = "Add";
            btnAddReview.UseVisualStyleBackColor = true;
            btnAddReview.Click += btnAddReview_Click;
            // 
            // lvReviews
            // 
            lvReviews.Columns.AddRange(new ColumnHeader[] { chReviewsID, chReviewTitle, chReviewDescription, chReviewPersonPosted, chReviewLocation });
            lvReviews.Dock = DockStyle.Fill;
            lvReviews.FullRowSelect = true;
            lvReviews.GridLines = true;
            lvReviews.Location = new Point(20, 20);
            lvReviews.Margin = new Padding(6, 5, 6, 5);
            lvReviews.MultiSelect = false;
            lvReviews.Name = "lvReviews";
            lvReviews.Size = new Size(1836, 634);
            lvReviews.TabIndex = 1;
            lvReviews.UseCompatibleStateImageBehavior = false;
            lvReviews.View = View.Details;
            // 
            // chReviewsID
            // 
            chReviewsID.Text = "ID ";
            chReviewsID.Width = 66;
            // 
            // chReviewTitle
            // 
            chReviewTitle.Text = "Title";
            chReviewTitle.Width = 138;
            // 
            // chReviewDescription
            // 
            chReviewDescription.Text = "Description";
            chReviewDescription.Width = 1315;
            // 
            // chReviewPersonPosted
            // 
            chReviewPersonPosted.Text = "Posted By";
            // 
            // chReviewLocation
            // 
            chReviewLocation.Text = "Location";
            // 
            // tcUpdateHeroes
            // 
            tcUpdateHeroes.Controls.Add(lvHeroes);
            tcUpdateHeroes.Controls.Add(panel1);
            tcUpdateHeroes.Controls.Add(cbtnTESTADDHERO);
            tcUpdateHeroes.Location = new Point(8, 58);
            tcUpdateHeroes.Name = "tcUpdateHeroes";
            tcUpdateHeroes.Padding = new Padding(3);
            tcUpdateHeroes.Size = new Size(1876, 674);
            tcUpdateHeroes.TabIndex = 3;
            tcUpdateHeroes.Text = "Update Heroes";
            tcUpdateHeroes.UseVisualStyleBackColor = true;
            // 
            // lvHeroes
            // 
            lvHeroes.Columns.AddRange(new ColumnHeader[] { chHeroID, chHeroDateChanged, chHeroRole, chHeroDesc });
            lvHeroes.Dock = DockStyle.Fill;
            lvHeroes.FullRowSelect = true;
            lvHeroes.GridLines = true;
            lvHeroes.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvHeroes.Location = new Point(3, 3);
            lvHeroes.Name = "lvHeroes";
            lvHeroes.Size = new Size(1870, 474);
            lvHeroes.TabIndex = 1;
            lvHeroes.UseCompatibleStateImageBehavior = false;
            lvHeroes.View = View.Details;
            lvHeroes.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // chHeroID
            // 
            chHeroID.Text = "ID";
            // 
            // chHeroDateChanged
            // 
            chHeroDateChanged.Text = "DateChanged";
            // 
            // chHeroRole
            // 
            chHeroRole.Text = "Role";
            // 
            // chHeroDesc
            // 
            chHeroDesc.Text = "Description";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnFilter);
            panel1.Controls.Add(comboBox1);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(3, 477);
            panel1.Name = "panel1";
            panel1.Size = new Size(1870, 94);
            panel1.TabIndex = 2;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(532, 17);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(182, 71);
            btnFilter.TabIndex = 1;
            btnFilter.Text = "Sort";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Microsoft Sans Serif", 20.125F);
            comboBox1.FormattingEnabled = true;
            comboBox1.ItemHeight = 63;
            comboBox1.Location = new Point(264, 17);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(242, 71);
            comboBox1.TabIndex = 0;
            // 
            // cbtnTESTADDHERO
            // 
            cbtnTESTADDHERO.BackColor = Color.Purple;
            cbtnTESTADDHERO.BackgroundColor = Color.Purple;
            cbtnTESTADDHERO.BorderColor = Color.Purple;
            cbtnTESTADDHERO.BorderRadius = 100;
            cbtnTESTADDHERO.BorderSize = 3;
            cbtnTESTADDHERO.Dock = DockStyle.Bottom;
            cbtnTESTADDHERO.FlatAppearance.BorderSize = 0;
            cbtnTESTADDHERO.FlatStyle = FlatStyle.Flat;
            cbtnTESTADDHERO.ForeColor = Color.White;
            cbtnTESTADDHERO.Location = new Point(3, 571);
            cbtnTESTADDHERO.Name = "cbtnTESTADDHERO";
            cbtnTESTADDHERO.Size = new Size(1870, 100);
            cbtnTESTADDHERO.TabIndex = 0;
            cbtnTESTADDHERO.Text = "Update Heroes";
            cbtnTESTADDHERO.TextColor = Color.White;
            cbtnTESTADDHERO.UseVisualStyleBackColor = false;
            cbtnTESTADDHERO.Click += cbtnTESTADDHERO_Click;
            // 
            // tcUsers
            // 
            tcUsers.BackColor = Color.FromArgb(118, 168, 228);
            tcUsers.Controls.Add(panel3);
            tcUsers.Controls.Add(lbGroups);
            tcUsers.Controls.Add(gbCrudDepartment);
            tcUsers.Controls.Add(lvUsers);
            tcUsers.Location = new Point(8, 58);
            tcUsers.Margin = new Padding(6, 5, 6, 5);
            tcUsers.Name = "tcUsers";
            tcUsers.Padding = new Padding(20);
            tcUsers.Size = new Size(1876, 674);
            tcUsers.TabIndex = 2;
            tcUsers.Text = "Users";
            // 
            // panel3
            // 
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(1283, 20);
            panel3.Name = "panel3";
            panel3.Size = new Size(31, 460);
            panel3.TabIndex = 11;
            // 
            // lbGroups
            // 
            lbGroups.Dock = DockStyle.Right;
            lbGroups.FormattingEnabled = true;
            lbGroups.ItemHeight = 51;
            lbGroups.Location = new Point(1314, 20);
            lbGroups.Name = "lbGroups";
            lbGroups.Size = new Size(542, 460);
            lbGroups.TabIndex = 10;
            // 
            // gbCrudDepartment
            // 
            gbCrudDepartment.BackColor = Color.FromArgb(118, 168, 228);
            gbCrudDepartment.Controls.Add(btnDeleteUser);
            gbCrudDepartment.Controls.Add(btnEditUser);
            gbCrudDepartment.Controls.Add(btnCreateUser);
            gbCrudDepartment.Dock = DockStyle.Bottom;
            gbCrudDepartment.Location = new Point(20, 480);
            gbCrudDepartment.Margin = new Padding(6, 5, 6, 5);
            gbCrudDepartment.Name = "gbCrudDepartment";
            gbCrudDepartment.Padding = new Padding(6, 5, 6, 5);
            gbCrudDepartment.Size = new Size(1836, 174);
            gbCrudDepartment.TabIndex = 5;
            gbCrudDepartment.TabStop = false;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Dock = DockStyle.Fill;
            btnDeleteUser.Location = new Point(1165, 54);
            btnDeleteUser.Margin = new Padding(6, 5, 6, 5);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(665, 115);
            btnDeleteUser.TabIndex = 4;
            btnDeleteUser.Text = "Delete";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // btnEditUser
            // 
            btnEditUser.Dock = DockStyle.Left;
            btnEditUser.Location = new Point(573, 54);
            btnEditUser.Margin = new Padding(6, 5, 6, 5);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(592, 115);
            btnEditUser.TabIndex = 3;
            btnEditUser.Text = "Edit";
            btnEditUser.UseVisualStyleBackColor = true;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnCreateUser
            // 
            btnCreateUser.Dock = DockStyle.Left;
            btnCreateUser.Location = new Point(6, 54);
            btnCreateUser.Margin = new Padding(6, 5, 6, 5);
            btnCreateUser.Name = "btnCreateUser";
            btnCreateUser.Size = new Size(567, 115);
            btnCreateUser.TabIndex = 2;
            btnCreateUser.Text = "Add";
            btnCreateUser.UseVisualStyleBackColor = true;
            btnCreateUser.Click += btnAddUser_Click;
            // 
            // lvUsers
            // 
            lvUsers.Columns.AddRange(new ColumnHeader[] { chDepartmentID, chUserName, chEmail, chBattleTag });
            lvUsers.Dock = DockStyle.Fill;
            lvUsers.FullRowSelect = true;
            lvUsers.GridLines = true;
            lvUsers.Location = new Point(20, 20);
            lvUsers.Margin = new Padding(6, 5, 6, 5);
            lvUsers.MultiSelect = false;
            lvUsers.Name = "lvUsers";
            lvUsers.Size = new Size(1836, 634);
            lvUsers.TabIndex = 1;
            lvUsers.UseCompatibleStateImageBehavior = false;
            lvUsers.View = View.Details;
            lvUsers.SelectedIndexChanged += lvUsers_SelectedIndexChanged;
            // 
            // chDepartmentID
            // 
            chDepartmentID.Text = "ID ";
            chDepartmentID.Width = 66;
            // 
            // chUserName
            // 
            chUserName.Text = "Name ";
            chUserName.Width = 138;
            // 
            // chEmail
            // 
            chEmail.Text = "Email";
            chEmail.Width = 1315;
            // 
            // chBattleTag
            // 
            chBattleTag.Text = "BattleTag";
            // 
            // tcProducts
            // 
            tcProducts.BackColor = Color.FromArgb(118, 168, 228);
            tcProducts.Controls.Add(groupBox2);
            tcProducts.Controls.Add(lvProducts);
            tcProducts.Location = new Point(8, 58);
            tcProducts.Margin = new Padding(6, 5, 6, 5);
            tcProducts.Name = "tcProducts";
            tcProducts.Padding = new Padding(20);
            tcProducts.Size = new Size(1876, 674);
            tcProducts.TabIndex = 0;
            tcProducts.Text = "Products";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(118, 168, 228);
            groupBox2.Controls.Add(btnDeleteProduct);
            groupBox2.Controls.Add(btnEditProduct);
            groupBox2.Controls.Add(btnAddProduct);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(20, 480);
            groupBox2.Margin = new Padding(6, 5, 6, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(6, 5, 6, 5);
            groupBox2.Size = new Size(1836, 174);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.Dock = DockStyle.Fill;
            btnDeleteProduct.Location = new Point(1165, 54);
            btnDeleteProduct.Margin = new Padding(6, 5, 6, 5);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(665, 115);
            btnDeleteProduct.TabIndex = 4;
            btnDeleteProduct.Text = "Delete";
            btnDeleteProduct.UseVisualStyleBackColor = true;
            btnDeleteProduct.Click += btn_DeleteProduct_Click;
            // 
            // btnEditProduct
            // 
            btnEditProduct.Dock = DockStyle.Left;
            btnEditProduct.Location = new Point(573, 54);
            btnEditProduct.Margin = new Padding(6, 5, 6, 5);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(592, 115);
            btnEditProduct.TabIndex = 3;
            btnEditProduct.Text = "Edit";
            btnEditProduct.UseVisualStyleBackColor = true;
            btnEditProduct.Click += btnEditProduct_Click;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Dock = DockStyle.Left;
            btnAddProduct.Location = new Point(6, 54);
            btnAddProduct.Margin = new Padding(6, 5, 6, 5);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(567, 115);
            btnAddProduct.TabIndex = 2;
            btnAddProduct.Text = "Add";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // lvProducts
            // 
            lvProducts.Columns.AddRange(new ColumnHeader[] { chID, chName, chDescription, chPrice, chDiscount, chType, chSize });
            lvProducts.Dock = DockStyle.Fill;
            lvProducts.FullRowSelect = true;
            lvProducts.GridLines = true;
            lvProducts.Items.AddRange(new ListViewItem[] { listViewItem1 });
            lvProducts.Location = new Point(20, 20);
            lvProducts.Margin = new Padding(6, 5, 6, 5);
            lvProducts.MultiSelect = false;
            lvProducts.Name = "lvProducts";
            lvProducts.Size = new Size(1836, 634);
            lvProducts.TabIndex = 0;
            lvProducts.UseCompatibleStateImageBehavior = false;
            lvProducts.View = View.Details;
            lvProducts.SelectedIndexChanged += lvProducts_SelectedIndexChanged;
            // 
            // chID
            // 
            chID.Text = "ID";
            chID.Width = 82;
            // 
            // chName
            // 
            chName.Text = "Name ";
            chName.Width = 156;
            // 
            // chDescription
            // 
            chDescription.Text = "Description";
            chDescription.Width = 116;
            // 
            // chPrice
            // 
            chPrice.Text = "Price";
            chPrice.Width = 326;
            // 
            // chDiscount
            // 
            chDiscount.Text = "Discount";
            // 
            // chType
            // 
            chType.Text = "Type";
            // 
            // chSize
            // 
            chSize.Text = "Size";
            chSize.Width = 301;
            // 
            // tabControlCrud
            // 
            tabControlCrud.Controls.Add(tcProducts);
            tabControlCrud.Controls.Add(tcUsers);
            tabControlCrud.Controls.Add(tcUpdateHeroes);
            tabControlCrud.Controls.Add(tcGetReviews);
            tabControlCrud.Controls.Add(tcGroups);
            tabControlCrud.Dock = DockStyle.Fill;
            tabControlCrud.ItemSize = new Size(300, 50);
            tabControlCrud.Location = new Point(0, 130);
            tabControlCrud.Margin = new Padding(6, 5, 6, 5);
            tabControlCrud.Name = "tabControlCrud";
            tabControlCrud.SelectedIndex = 0;
            tabControlCrud.Size = new Size(1892, 740);
            tabControlCrud.SizeMode = TabSizeMode.Fixed;
            tabControlCrud.TabIndex = 0;
            // 
            // tcGroups
            // 
            tcGroups.BackColor = Color.FromArgb(118, 168, 228);
            tcGroups.Controls.Add(panel2);
            tcGroups.Controls.Add(lbUsersInGroup);
            tcGroups.Controls.Add(groupBox3);
            tcGroups.Controls.Add(lvGroups);
            tcGroups.Location = new Point(8, 58);
            tcGroups.Margin = new Padding(6, 5, 6, 5);
            tcGroups.Name = "tcGroups";
            tcGroups.Padding = new Padding(20);
            tcGroups.Size = new Size(1876, 674);
            tcGroups.TabIndex = 7;
            tcGroups.Text = "Groups";
            // 
            // panel2
            // 
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(1283, 20);
            panel2.Name = "panel2";
            panel2.Size = new Size(31, 460);
            panel2.TabIndex = 7;
            // 
            // lbUsersInGroup
            // 
            lbUsersInGroup.Dock = DockStyle.Right;
            lbUsersInGroup.FormattingEnabled = true;
            lbUsersInGroup.ItemHeight = 51;
            lbUsersInGroup.Location = new Point(1314, 20);
            lbUsersInGroup.Name = "lbUsersInGroup";
            lbUsersInGroup.Size = new Size(542, 460);
            lbUsersInGroup.TabIndex = 6;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.FromArgb(118, 168, 228);
            groupBox3.Controls.Add(btnDeleteGroup);
            groupBox3.Controls.Add(btnEditMembers);
            groupBox3.Controls.Add(btnAddGroup);
            groupBox3.Dock = DockStyle.Bottom;
            groupBox3.Location = new Point(20, 480);
            groupBox3.Margin = new Padding(6, 5, 6, 5);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(6, 5, 6, 5);
            groupBox3.Size = new Size(1836, 174);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            // 
            // btnDeleteGroup
            // 
            btnDeleteGroup.Dock = DockStyle.Fill;
            btnDeleteGroup.Location = new Point(1165, 54);
            btnDeleteGroup.Margin = new Padding(6, 5, 6, 5);
            btnDeleteGroup.Name = "btnDeleteGroup";
            btnDeleteGroup.Size = new Size(665, 115);
            btnDeleteGroup.TabIndex = 4;
            btnDeleteGroup.Text = "Delete";
            btnDeleteGroup.UseVisualStyleBackColor = true;
            btnDeleteGroup.Click += btnDeleteGroup_Click;
            // 
            // btnEditMembers
            // 
            btnEditMembers.Dock = DockStyle.Left;
            btnEditMembers.Location = new Point(573, 54);
            btnEditMembers.Margin = new Padding(6, 5, 6, 5);
            btnEditMembers.Name = "btnEditMembers";
            btnEditMembers.Size = new Size(592, 115);
            btnEditMembers.TabIndex = 3;
            btnEditMembers.Text = "Add User";
            btnEditMembers.UseVisualStyleBackColor = true;
            btnEditMembers.Click += btnEditMembers_Click;
            // 
            // btnAddGroup
            // 
            btnAddGroup.Dock = DockStyle.Left;
            btnAddGroup.Location = new Point(6, 54);
            btnAddGroup.Margin = new Padding(6, 5, 6, 5);
            btnAddGroup.Name = "btnAddGroup";
            btnAddGroup.Size = new Size(567, 115);
            btnAddGroup.TabIndex = 2;
            btnAddGroup.Text = "Add";
            btnAddGroup.UseVisualStyleBackColor = true;
            btnAddGroup.Click += btnAddGroup_Click;
            // 
            // lvGroups
            // 
            lvGroups.Columns.AddRange(new ColumnHeader[] { chGroupID, chGroupName });
            lvGroups.Dock = DockStyle.Fill;
            lvGroups.FullRowSelect = true;
            lvGroups.GridLines = true;
            lvGroups.Location = new Point(20, 20);
            lvGroups.Margin = new Padding(6, 5, 6, 5);
            lvGroups.MultiSelect = false;
            lvGroups.Name = "lvGroups";
            lvGroups.Size = new Size(1836, 634);
            lvGroups.TabIndex = 1;
            lvGroups.UseCompatibleStateImageBehavior = false;
            lvGroups.View = View.Details;
            lvGroups.SelectedIndexChanged += lvGroups_SelectedIndexChanged;
            // 
            // chGroupID
            // 
            chGroupID.Text = "ID";
            chGroupID.Width = 55;
            // 
            // chGroupName
            // 
            chGroupName.Text = "Name";
            chGroupName.Width = 1772;
            // 
            // CRUD
            // 
            AutoScaleDimensions = new SizeF(25F, 51F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(118, 168, 228);
            ClientSize = new Size(1892, 870);
            Controls.Add(tabControlCrud);
            Controls.Add(panelNavBar);
            Font = new Font("Microsoft Sans Serif", 16.125F);
            Margin = new Padding(6, 5, 6, 5);
            Name = "CRUD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CRUD";
            WindowState = FormWindowState.Maximized;
            Load += CRUD_Load;
            Resize += CRUD_Resize;
            panelNavBar.ResumeLayout(false);
            tcGetReviews.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            tcUpdateHeroes.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tcUsers.ResumeLayout(false);
            gbCrudDepartment.ResumeLayout(false);
            tcProducts.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            tabControlCrud.ResumeLayout(false);
            tcGroups.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ColumnHeader columnHeader14;
        private ColumnHeader columnHeader15;
        private ColumnHeader columnHeader16;
        private Button btnNavEmployees;
        private Panel panelNavBar;
        private CustomComponents.cButton btnNavEmployees1;
        private CustomComponents.cButton btnNavProducts1;
        private CustomComponents.cButton btnNavUpdateHeroes;
        private TabPage tcGetReviews;
        private GroupBox groupBox1;
        private Button btnDeleteReview;
        private Button btnEditReview;
        private Button btnAddReview;
        private ListView lvReviews;
        private ColumnHeader chReviewsID;
        private ColumnHeader chReviewTitle;
        private ColumnHeader chReviewDescription;
        private ColumnHeader chReviewLocation;
        private ColumnHeader chReviewPersonPosted;
        private TabPage tcUpdateHeroes;
        private ListView lvHeroes;
        private ColumnHeader chHeroID;
        private ColumnHeader chHeroDateChanged;
        private ColumnHeader chHeroRole;
        private ColumnHeader chHeroDesc;
        private CustomComponents.cButton cbtnTESTADDHERO;
        private TabPage tcUsers;
        private GroupBox gbCrudDepartment;
        private Button btnDeleteUser;
        private Button btnEditUser;
        private Button btnCreateUser;
        private ListView lvUsers;
        private ColumnHeader chDepartmentID;
        private ColumnHeader chUserName;
        private ColumnHeader chEmail;
        private ColumnHeader chBattleTag;
        private TabPage tcProducts;
        private GroupBox groupBox2;
        private Button btnDeleteProduct;
        private Button btnEditProduct;
        private Button btnAddProduct;
        private ListView lvProducts;
        private ColumnHeader chID;
        private ColumnHeader chName;
        private ColumnHeader chDescription;
        private ColumnHeader chPrice;
        private ColumnHeader chDiscount;
        private ColumnHeader chType;
        private ColumnHeader chSize;
        private TabControl tabControlCrud;
        private CustomComponents.cButton btnNavReviews;
        private Panel panel1;
        private ComboBox comboBox1;
        private Button btnFilter;
        private CustomComponents.cButton btnNavGroups;
        private TabPage tcGroups;
        private GroupBox groupBox3;
        private Button btnDeleteGroup;
        private Button button2;
        private Button btnAddGroup;
        private ListView lvGroups;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader chGroupID;
        private Button btnEditMembers;
        private ColumnHeader chGroupName;
        private Panel panel2;
        private ListBox lbUsersInGroup;
        private Panel panel3;
        private ListBox lbGroups;
    }
}