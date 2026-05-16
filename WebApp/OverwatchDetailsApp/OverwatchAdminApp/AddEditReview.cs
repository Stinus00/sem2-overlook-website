using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SharedLibrary.Models;
using CustomComponents;
using UsersLibrary;
using WinFormsApp;
using System.Text.RegularExpressions;
using ManagersLibrary;

namespace OverwatchAdminApp
{
    public partial class AddEditReview : Form
    {
        private ReviewManager reviewManager;
        private UserManager userManager;
        private CRUD crud;
        private int index = -1;
        public AddEditReview(int id, CRUD crud, ReviewManager reviewManager, UserManager userManager)
        {
            InitializeComponent();
            ctbID.Texts = id.ToString();
            this.crud = crud;
            this.reviewManager = reviewManager;
            this.userManager = userManager;
        }
        public AddEditReview(CRUD crud, ReviewManager reviewManager, UserManager userManager, int index)
        {
            InitializeComponent();
            this.crud = crud;
            this.reviewManager = reviewManager;
            this.userManager = userManager;
            this.index = index;

            cbtnAdd.Text = "Edit";
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            foreach (User user in userManager.GetUsers())
                cbPerson.Items.Add(user.GetName());

            if (index != -1)
            {
                Review review = reviewManager.GetAllReviews()[index];
                ctbID.Texts = review.GetInfo()[0];
                ctbTitle.Texts = review.GetInfo()[1];
                rtbDescription.Text = review.GetInfo()[2];
                cbPerson.Text = review.GetInfo()[3];
                ctbLocation.Texts = review.GetInfo()[5];
            }
        }

        private void cbtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var textBoxCollection = new[] { ctbTitle, ctbLocation };
                bool atleastOneTextboxEmpty = textBoxCollection
                                                   .Any(t => String.IsNullOrWhiteSpace(t.Texts));

                var richTextBoxCollection = new[] { rtbDescription };
                bool atleastOneRichTextBoxEmtpy = richTextBoxCollection
                                                    .Any(t => String.IsNullOrWhiteSpace(t.Text));

                if (atleastOneTextboxEmpty || atleastOneRichTextBoxEmtpy || string.IsNullOrEmpty(cbPerson.Text))
                {
                    throw new Exception("Please fill in all fields.");
                }

                int userID = -1;
                foreach (User user in userManager.GetUsers())
                {
                    if (user.GetName() == cbPerson.Text)
                    {
                        userID = user.GetID();
                        break;
                    }
                }

                if (index != -1)
                {
                    reviewManager.EditReview(Convert.ToInt32(ctbID.Texts), ctbTitle.Texts, rtbDescription.Text, userID, ctbLocation.Texts);
                }
                else
                {
                    reviewManager.AddReview(ctbTitle.Texts, rtbDescription.Text, userID, ctbLocation.Texts);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                crud.RefreshCrud();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
