using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class DashboardForm : Form
    {
        public bool LoggedOut { get; private set; }

        public DashboardForm()
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + Session.CurrentUser.Username;
        }

        private void btnCategories_Click(object sender, EventArgs e) { new CategoryForm().ShowDialog(); }
        private void btnSuppliers_Click(object sender, EventArgs e) { new SupplierForm().ShowDialog(); }
        private void btnProducts_Click(object sender, EventArgs e) { new ProductForm().ShowDialog(); }
        private void btnStock_Click(object sender, EventArgs e) { new StockForm().ShowDialog(); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            this.Close();
        }
    }
}