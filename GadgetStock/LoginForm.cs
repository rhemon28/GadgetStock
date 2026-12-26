using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // ফর্ম খোলার সময় এই মেথড চলে (এখন কিছু করার নেই, তবে Designer এটা জুড়ে রেখেছে)
        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                // interface দিয়ে ব্যবহার: ফর্ম জানে না ভেতরে কোন ক্লাস কাজ করছে
                IAuthService auth = new UserRepository();
                User user = auth.Login(username, password);

                if (user == null)
                {
                    MessageBox.Show("Invalid username or password.");
                    txtPassword.Text = "";
                    txtPassword.Focus();
                    return;
                }

                // লগইন সফল: ইউজারকে Session-এ রেখে Dashboard খোলা
                Session.Login(user);
                this.Hide();

                DashboardForm dash = new DashboardForm();
                dash.ShowDialog();   // Dashboard বন্ধ না হওয়া পর্যন্ত এখানে অপেক্ষা করবে

                // Dashboard বন্ধ হওয়ার পর এখান থেকে চলবে
                if (dash.LoggedOut)
                {
                    // Logout করলে আবার Login ফর্ম দেখানো
                    Session.Logout();
                    txtPassword.Text = "";
                    this.Show();
                }
                else
                {
                    // X চেপে বন্ধ করলে পুরো অ্যাপ বন্ধ
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCustomerRegister_Click(object sender, EventArgs e)
        {
            RegistrationForm form = new RegistrationForm("Customer");
            form.ShowDialog();
        }
    }
}