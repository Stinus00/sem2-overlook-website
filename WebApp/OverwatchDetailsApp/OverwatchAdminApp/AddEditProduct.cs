using ClassesLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OverwatchAdminApp
{
    public partial class AddEditProduct : Form
    {
        ProductManager productManager;
        CRUD crud;

        int index = -1;
        string? oldname;

        public AddEditProduct(CRUD crud, ProductManager productManager)
        {
            InitializeComponent();
            this.productManager = productManager;
            this.crud = crud;
        }
        
        public AddEditProduct(CRUD crud, ProductManager productManager, int index)
        {
            InitializeComponent();
            this.productManager = productManager;
            this.crud = crud;
            this.index = index;
        }

        private void AddEditProduct_Load(object sender, EventArgs e)
        {
            RefreshForm();
        }

        private void LoadData()
        {
            Product product = productManager.GetProducts()[index];
            string[] info = product.GetInfo();
            ctbPname.Texts = info[1];
            ctbDesc.Texts = info[2];
            ctbPrice.Texts = info[3];
            cbType.Text = info[5];
            cbSize.Text = info[6];

            oldname = info[1];
            cbtnAddEdit.Text = "Edit";
        }

        private void RefreshForm()
        {
            cbSize.Items.Clear();
            cbType.Items.Clear();

            cbSize.DataSource = Enum.GetValues(typeof(SizeEnum));
            cbType.DataSource = Enum.GetValues(typeof(TypeEnum));

            if (index != -1)
            {
                LoadData();
            }
            else
            {
                cbSize.SelectedIndex = 0;
                cbType.SelectedIndex = 0;
            }

            ChangedProductValue();
        }

        private void ChangedProductValue()
        {
            TypeEnum typeEnum;
            Enum.TryParse(cbType.SelectedValue!.ToString(), out typeEnum);
            if (TypeEnum.Poster == typeEnum)
            {
                cbSize.Enabled = true;
            }
            else
            {
                cbSize.Enabled = false;
            }
        }

        private void cbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangedProductValue();
        }

        private void cbtnAddEdit_Click(object sender, EventArgs e)
        {
            try
            {
                var textBoxCollection = new[] { ctbPname, ctbPrice, ctbDesc };
                bool atleastOneTextboxEmpty = textBoxCollection
                                                   .Any(t => String.IsNullOrWhiteSpace(t.Texts));

                if (atleastOneTextboxEmpty)
                {
                    throw new Exception("Please fill in all fields.");
                }

                string? size;
                if(cbSize.Enabled)
                {
                    size = cbSize.Text;

                }
                else
                {
                    size = null;
                }

                if(index != -1)
                {
                    productManager.EditProduct(oldname, ctbPname.Texts, ctbDesc.Texts, Convert.ToDouble(ctbPrice.Texts), cbType.Text, size);
                }
                else
                {
                    productManager.AddProduct(ctbPname.Texts, ctbDesc.Texts, Convert.ToDouble(ctbPrice.Texts), cbType.Text, size);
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
