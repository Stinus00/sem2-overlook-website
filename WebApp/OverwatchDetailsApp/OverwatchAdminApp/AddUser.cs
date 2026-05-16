using ManagersLibrary;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UsersLibrary;

namespace OverwatchAdminApp
{
    public partial class AddUser : Form
    {
        private GroupManager groupManager;
        private UserManager userManager;
        private List<User> users;
        private int id;
        public AddUser(GroupManager groupManager, UserManager userManager, int id)
        {
            this.groupManager = groupManager;
            this.userManager = userManager;
            users = this.userManager.GetUsers();
            this.id = id;
            InitializeComponent();
        }

        private void cbtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(comboBox1.Text))
                    throw new Exception("Please fill in all fields");

                foreach (User user in users)
                {
                    if(user.GetEmail() == comboBox1.Text)
                    {
                        groupManager.AddUserToGroup(user.GetID(), id);
                        break;
                    }
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddUser_Load(object sender, EventArgs e)
        {
            foreach(User user in users)
            {
                comboBox1.Items.Add(user.GetEmail());
            }
        }
    }
}
