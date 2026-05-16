using ManagersLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OverwatchAdminApp
{
    public partial class AddGroup : Form
    {
        GroupManager groupManager;
        public AddGroup(GroupManager groupManager)
        {
            InitializeComponent();
            this.groupManager = groupManager;
        }

        private void cbtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ctbUname.Texts))
                    throw new Exception("Please fill in all fields.");
                groupManager.InsertGroup(ctbUname.Texts);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lblUName_Click(object sender, EventArgs e)
        {

        }
    }
}
