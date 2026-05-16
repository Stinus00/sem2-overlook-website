using OverwatchAdminApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassesLibrary;
using SharedLibrary;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using UsersLibrary;
using SharedLibrary.Models;
using RanksLibrary.Heroes;
using Newtonsoft.Json;
using ManagersLibrary;
using System.Net;
using SharedLibrary.Interface;
using SharedLibrary.Enums;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp
{
    public partial class CRUD : Form
    {
        private ProductManager productManager;
        private UserManager userManager;
        private HeroManager heroManager;
        private ReviewManager reviewManager;
        private GroupManager groupManager;
        private Dictionary<int, User> UserDictionary;
        public CRUD(IDBGetAllProducts getAllProducts, IDBInsertProduct insertProduct,
                    IDBGetUserData getUserData, IDBChangeUserData changeUserData,
                    IDBGetAllHeroes getAllHeroes, IDBInsertHeroInfo insertHeroInfo,
                    IDBGetAllReviews getAllReviews, IDBInsertReview insertReview,
                    IDBGroups groups
            )
        {
            InitializeComponent();
            this.productManager = new ProductManager(insertProduct, getAllProducts);
            this.userManager = new UserManager(changeUserData, getUserData);
            this.heroManager = new HeroManager(insertHeroInfo, getAllHeroes);
            this.reviewManager = new ReviewManager(insertReview, getAllReviews);
            this.groupManager = new GroupManager(groups);
            this.UserDictionary = new Dictionary<int, User>();
        }

        private void CRUD_Load(object sender, EventArgs e)
        {
            RefreshCrud();
            FitListviews();

            tabControlCrud.SizeMode = TabSizeMode.Fixed;
            tabControlCrud.ItemSize = new Size(tabControlCrud.Width, 1);
            tabControlCrud.Padding = new Point(0, 50);

            RemoveTabPages();
            tabControlCrud.TabPages.Add(tcUsers);
            tabControlCrud.SelectedTab = tcUsers;
            SelectedTab();
            btnNavEmployees1.BackColor = Color.FromArgb(88, 149, 222);

            comboBox1.DataSource = Enum.GetValues(typeof(ClassEnum)); ;

            //AutoScaleDimensions = new System.Drawing.SizeF(16F, 23F);

        }

        private void FitListviews()
        {
            int width = -2;
            for (int i = 0; i < lvUsers.Columns.Count; i++)
            {
                lvUsers.Columns[i].Width = width;
            }
            for (int i = 0; i < lvProducts.Columns.Count; i++)
            {
                lvProducts.Columns[i].Width = width;
            }
            for (int i = 0; i < lvHeroes.Columns.Count; i++)
            {
                lvHeroes.Columns[i].Width = width;
            }
            for (int i = 0; i < lvReviews.Columns.Count; i++)
            {
                lvReviews.Columns[i].Width = width;
            }
            for (int i = 0; i < lvGroups.Columns.Count; i++)
            {
                lvGroups.Columns[i].Width = width;
            }
        }

        public void RefreshCrud(List<HeroDetails>? heroDetails = null)
        {
            try
            {
                lvProducts.Items.Clear();
                lvUsers.Items.Clear();
                lvHeroes.Items.Clear();
                lvReviews.Items.Clear();
                lvGroups.Items.Clear();
                UserDictionary.Clear();

                foreach (User user in userManager.GetUsers())
                {
                    UserDictionary.Add(user.GetID(), user);
                    ListViewItem lvi = new ListViewItem(user.GetInfo());
                    lvUsers.Items.Add(lvi);
                }

                foreach (Product product in productManager.GetProducts())
                {
                    ListViewItem lvi = new ListViewItem(product.GetInfo());
                    lvProducts.Items.Add(lvi);
                }

                if (heroDetails == null)
                {
                    heroDetails = heroManager.GetAllHeroes();
                }
                foreach (HeroDetails heroDetailSingle in heroDetails)
                {
                    ListViewItem lvi = new ListViewItem(heroDetailSingle.GetInfo());
                    lvHeroes.Items.Add(lvi);
                }

                foreach (Review review in reviewManager.GetAllReviews())
                {
                    ListViewItem lvi = new ListViewItem(review.GetInfo());
                    lvi.SubItems.RemoveAt(4);
                    lvReviews.Items.Add(lvi);
                }

                foreach (Groups group in groupManager.GetAllGroups())
                {
                    ListViewItem lvi = new ListViewItem(group.GetInfo());
                    lvGroups.Items.Add(lvi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            AddEditProduct addEditProduct = new AddEditProduct(this, productManager);
            addEditProduct.ShowDialog();
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvProducts.SelectedItems.Count == 0)
                    throw new Exception("Please select an item.");
                int index = lvProducts.SelectedIndices[0];
                AddEditProduct addEditProduct = new AddEditProduct(this, productManager, index);
                addEditProduct.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_DeleteProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvProducts.SelectedItems.Count == 0)
                    throw new Exception("Please select an item.");
                productManager.RemoveProduct(Convert.ToInt32(lvProducts.SelectedItems[0].Text));
                RefreshCrud();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            AddEditUser form2 = new AddEditUser(this, userManager);
            form2.ShowDialog();
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(lvUsers.SelectedItems[0].SubItems[0].Text);
                User user = UserDictionary[id];
                AddEditUser form2 = new AddEditUser(this, userManager, user);
                form2.ShowDialog();
            }
            catch
            {
                MessageBox.Show("Please select an item.");
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvUsers.SelectedItems.Count == 0)
                    throw new Exception("Please select an item");
               
                userManager.DeleteUser(lvUsers.SelectedItems[0].SubItems[2].Text);
                RefreshCrud();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
}

        private void RemoveTabPages()
        {
            tabControlCrud.TabPages.Clear();

        }

        private void btnNavEmployee_Click(object sender, EventArgs e)
        {
            RemoveTabPages();
            tabControlCrud.TabPages.Add(tcUsers);
            tabControlCrud.SelectedTab = tcUsers;
            SelectedTab();
            btnNavEmployees1.BackColor = Color.FromArgb(88, 149, 222);
        }

        private void btnNavProducts1_Click(object sender, EventArgs e)
        {
            RemoveTabPages();
            tabControlCrud.TabPages.Add(tcProducts);
            tabControlCrud.SelectedTab = tcProducts;
            SelectedTab();
            btnNavProducts1.BackColor = Color.FromArgb(88, 149, 222);
        }

        private void SelectedTab()
        {
            btnNavProducts1.BackColor = Color.FromArgb(118, 168, 228);
            btnNavEmployees1.BackColor = Color.FromArgb(118, 168, 228);
            btnNavUpdateHeroes.BackColor = Color.FromArgb(118, 168, 228);
            btnNavReviews.BackColor = Color.FromArgb(118, 168, 228);
            btnNavGroups.BackColor = Color.FromArgb(118, 168, 228);
        }

        private void CRUD_Resize(object sender, EventArgs e)
        {
            int widthCrudButtons = this.Width / 3;
            btnCreateUser.Width = widthCrudButtons;
            btnEditUser.Width = widthCrudButtons;
            btnDeleteUser.Width = widthCrudButtons;

            btnAddProduct.Width = widthCrudButtons;
            btnEditProduct.Width = widthCrudButtons;
            btnDeleteProduct.Width = widthCrudButtons;

            btnAddReview.Width = widthCrudButtons;
            btnEditReview.Width = widthCrudButtons;
            btnDeleteReview.Width = widthCrudButtons;

            btnAddGroup.Width = widthCrudButtons;
            btnEditMembers.Width = widthCrudButtons;
            btnDeleteGroup.Width = widthCrudButtons;

            int widthNavButtons = this.Width / 5;
            btnNavEmployees1.Width = widthNavButtons;
            btnNavProducts1.Width = widthNavButtons;
            btnNavUpdateHeroes.Width = widthNavButtons;
            btnNavReviews.Width = widthNavButtons;
            btnNavGroups.Width = widthNavButtons;
        }

        private void cButton1_Click(object sender, EventArgs e)
        {
            RemoveTabPages();
            tabControlCrud.TabPages.Add(tcUpdateHeroes);
            tabControlCrud.SelectedTab = tcUpdateHeroes;
            SelectedTab();
            btnNavUpdateHeroes.BackColor = Color.FromArgb(88, 149, 222);
        }

        private void cbtnTESTADDHERO_Click(object sender, EventArgs e)
        {
            using (var w = new WebClient()) //Convert WebClient to HttpClient
            {
                string json = w.DownloadString("https://overfast-api.tekrop.fr/heroes?locale=en-us");
                List<Hero> heroList = JsonConvert.DeserializeObject<List<Hero>>(json)!;

                LoadingBar loadingBar = new LoadingBar(heroList, heroManager);
                loadingBar.ShowDialog();

                RefreshCrud();
            }
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnReviews_Click(object sender, EventArgs e)
        {
            RemoveTabPages();
            tabControlCrud.TabPages.Add(tcGetReviews);
            tabControlCrud.SelectedTab = tcGetReviews;
            SelectedTab();
            btnNavReviews.BackColor = Color.FromArgb(88, 149, 222);
        }

        private void btnAddReview_Click(object sender, EventArgs e)
        {
            int id = 1;
            if (reviewManager.GetAllReviews().Count > 0)
            {
                id = Convert.ToInt32(reviewManager.GetAllReviews()[lvReviews.Items.Count - 1].GetInfo()[0]) + 1;
            }
            AddEditReview form2 = new AddEditReview(id, this, reviewManager, userManager);
            form2.ShowDialog();
        }

        private void btnEditReview_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvReviews.SelectedItems.Count == 0)
                    throw new Exception("Please select an item.");

                int index = lvReviews.SelectedIndices[0];
                AddEditReview form2 = new AddEditReview(this, reviewManager, userManager, index);
                form2.ShowDialog();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteReview_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvReviews.SelectedItems.Count == 0)
                    throw new Exception("Please select an item.");

                reviewManager.RemoveReview(Convert.ToInt32(lvReviews.SelectedItems[0].SubItems[0].Text));
                RefreshCrud();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string filterString = comboBox1.Text;

            ISortingClasses sortingClasses;

            switch (filterString)
            {

                case "Support":
                    sortingClasses = new FilteringSupport();
                    break;

                case "Damage":
                    sortingClasses = new FilteringDamage();
                    break;

                case "Tank":
                    sortingClasses = new FilteringTank();
                    break;

                default:
                    sortingClasses = new FilteringAll();
                    break;
            }

            RefreshCrud(sortingClasses.filter(heroManager.GetAllHeroes()));
        }

        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            AddGroup group = new AddGroup(groupManager);
            group.ShowDialog();
            RefreshCrud();
        }

        private void btnEditMembers_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvGroups.SelectedItems.Count == 0)
                    throw new Exception("Please select an item.");

                AddUser user = new AddUser(groupManager, userManager, Convert.ToInt32(lvGroups.SelectedItems[0].SubItems[0].Text));
                user.ShowDialog();
                RefreshCrud();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteGroup_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvGroups.SelectedItems.Count == 0)
                    throw new Exception("Please select an item.");

                groupManager.DeleteGroup(Convert.ToInt32(lvGroups.SelectedItems[0].SubItems[0].Text));
                RefreshCrud();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNavGroups_Click(object sender, EventArgs e)
        {
            RemoveTabPages();
            tabControlCrud.TabPages.Add(tcGroups);
            tabControlCrud.SelectedTab = tcGroups;
            SelectedTab();
            btnNavGroups.BackColor = Color.FromArgb(88, 149, 222);
        }

        private void lvGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvGroups.SelectedItems != null && lvGroups.SelectedItems.Count != 0)
            {
                lbUsersInGroup.Items.Clear();
                foreach (User user in groupManager.GetUsersInGroup(Convert.ToInt32(lvGroups.SelectedItems[0].Text)))
                {
                    lbUsersInGroup.Items.Add(user.GetName());
                }
            }
        }

        private void lvProducts_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvUsers.SelectedItems != null && lvUsers.SelectedItems.Count != 0)
            {
                lbGroups.Items.Clear();
                foreach (Groups group in userManager.GetGroupsInUser(Convert.ToInt32(lvUsers.SelectedItems[0].Text)))
                {
                    lbGroups.Items.Add(group.GetInfo()[1]);
                }
            }
        }
    }
}
