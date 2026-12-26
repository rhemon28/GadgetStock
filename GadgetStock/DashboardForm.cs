using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class DashboardForm : Form
    {
        private bool _loggedOut = false;

        // বাইরে থেকে শুধু দেখা যায়: ইউজার Logout চেপেছে কিনা
        public bool LoggedOut
        {
            get { return _loggedOut; }
        }

        public DashboardForm()
        {
            InitializeComponent();

            User user = Session.CurrentUser;
            lblWelcome.Text = "Welcome, " + user.FullName;
            this.Text = "GadgetStock - " + user.GetRole();

            // রোল অনুযায়ী বাটন দেখানো। দেখানো বাটনগুলো ওপর থেকে নিচে সাজানো হয়
            int y = 70;

            if (user.CanManageCategories())
            {
                btnCategories.Top = y;
                y = y + 60;
            }
            else
            {
                btnCategories.Visible = false;
            }

            if (user.CanManageSuppliers())
            {
                btnSuppliers.Top = y;
                y = y + 60;
            }
            else
            {
                btnSuppliers.Visible = false;
            }

            // Products সবাই দেখতে পারবে
            btnProducts.Top = y;
            y = y + 60;

            if (user.CanStockIn() || user.CanStockOut() || user.CanViewStockHistory())
            {
                btnStock.Top = y;
                y = y + 60;
            }
            else
            {
                btnStock.Visible = false;
            }

            // শুধু Admin নতুন ইউজার রেজিস্টার করতে পারবে
            if (user.CanRegisterUsers())
            {
                btnRegister.Top = y;
                y = y + 60;
            }
            else
            {
                btnRegister.Visible = false;
            }

            btnLogout.Top = y + 10;

            // বাটন কম-বেশি হলে ফর্মের উচ্চতাও মানিয়ে নেওয়া
            this.ClientSize = new System.Drawing.Size(400, y + 70);
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            CategoryForm form = new CategoryForm();
            form.ShowDialog();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            SupplierForm form = new SupplierForm();
            form.ShowDialog();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductForm form = new ProductForm();
            form.ShowDialog();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            StockForm form = new StockForm();
            form.ShowDialog();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterMenuForm form = new RegisterMenuForm();
            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _loggedOut = true;
            this.Close();
        }
    }
}