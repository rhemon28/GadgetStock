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
                IAuthService auth = new UserRepository();
                User user = auth.Login(username, password);

                if (user == null)
                {
                    MessageBox.Show("Invalid username or password.");
                    txtPassword.Text = "";
                    txtPassword.Focus();
                    return;
                }

                Session.Login(user);
                this.Hide();

                DashboardForm dash = new DashboardForm();
                dash.ShowDialog();

                if (dash.LoggedOut)
                {
                    Session.Logout();
                    txtPassword.Text = "";
                    this.Show();
                }
                else
                {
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