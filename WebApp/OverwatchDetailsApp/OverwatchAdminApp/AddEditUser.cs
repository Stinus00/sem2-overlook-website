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

namespace OverwatchAdminApp
{
    public partial class AddEditUser : Form
    {
        UserManager userManager;
        CRUD crud;
        User? user;
        string? oldemail;
        public AddEditUser(CRUD crud, UserManager userManager, User? user = null)
        {
            InitializeComponent();
            this.crud = crud;
            this.userManager = userManager;
            this.user = user;

            cbtnAdd.Text = "Edit";
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if(user != null) 
            {
                ctbUname.Texts = user.GetName();
                ctbEmail.Texts = user.GetEmail();

                oldemail = user.GetEmail();
            }
        }

        private string GeneratePassword()
        {

            // Creating object of random class 
            Random rand = new Random();

            // Choosing the size of string 
            // Using Next() string 
            int stringlen = rand.Next(8, 12);
            int randValue;
            string str = "";
            char letter;
            for (int i = 0; i < stringlen; i++)
            {

                // Generating a random number. 
                randValue = rand.Next(0, 26);

                // Generating random character by converting 
                // the random number into character. 
                letter = Convert.ToChar(randValue + 65);

                // Appending the letter to string. 
                str = str + letter;
            }
            return str;
        }

        private void cbtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var textBoxCollection = new[] { ctbUname, ctbEmail };
                bool atleastOneTextboxEmpty = textBoxCollection
                                                   .Any(t => String.IsNullOrWhiteSpace(t.Texts));

                if (atleastOneTextboxEmpty)
                {
                    throw new Exception("Please fill in all fields.");
                }

                var textBox = new[] { ctbUname.Texts, ctbEmail.Texts };
                for (int i = textBox.Length - 1; i >= 0; i--)
                {
                    bool hasSpace = textBox[i].Contains(" ");
                    if (hasSpace) throw new Exception("Username/Email can't have a space.");
                }


                string strRegex = "^[\\w\\-\\.]+@([\\w-]+\\.)+[\\w-]{2,}$";
                Regex regex = new Regex(strRegex);

                if (!regex.IsMatch(ctbEmail.Texts))
                {
                    throw new Exception("Email is not in Email Format.");
                }

                if (user != null)
                {
                    userManager.EditUser(ctbUname.Texts, ctbEmail.Texts, oldemail);
                }
                else
                {
                    userManager.RegisterUser(ctbUname.Texts, GeneratePassword(), ctbEmail.Texts);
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
    }
}
