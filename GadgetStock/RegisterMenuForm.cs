using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class RegisterMenuForm : Form
    {
        public RegisterMenuForm()
        {
            InitializeComponent();
        }

        // প্রতিটা বাটন একই RegistrationForm খোলে, শুধু রোলের নাম আলাদা
        private void btnAdmin_Click(object sender, EventArgs e)
        {
            RegistrationForm form = new RegistrationForm("Admin");
            form.ShowDialog();
        }

        private void btnManager_Click(object sender, EventArgs e)
        {
            RegistrationForm form = new RegistrationForm("Store Manager");
            form.ShowDialog();
        }

        private void btnKeeper_Click(object sender, EventArgs e)
        {
            RegistrationForm form = new RegistrationForm("Stock Keeper");
            form.ShowDialog();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            RegistrationForm form = new RegistrationForm("Salesperson");
            form.ShowDialog();
        }
    }
}