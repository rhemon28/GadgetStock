using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class RegistrationForm : Form
    {
        private string _role;      
        private bool _hasExtra;    

        
        public RegistrationForm()
        {
            InitializeComponent();
            _role = "Customer";
            SetupForRole();
        }

        
        public RegistrationForm(string role)
        {
            InitializeComponent();
            _role = role;
            SetupForRole();
        }

        
        private void SetupForRole()
        {
            lbltitle.Text = "Register as " + _role;
            this.Text = _role + " Registration";

            _hasExtra = true;

            if (_role == "Store Manager")
            {
                lblextra.Text = "Branch";
                cmbextra.Items.Add("Mirpur Branch");
                cmbextra.Items.Add("Gulshan Branch");
                cmbextra.Items.Add("Uttara Branch");
                cmbextra.Items.Add("Dhanmondi Branch");
            }
            else if (_role == "Stock Keeper")
            {
                lblextra.Text = "Shift";
                cmbextra.Items.Add("Day");
                cmbextra.Items.Add("Night");
            }
            else if (_role == "Salesperson")
            {
                lblextra.Text = "Counter";
                cmbextra.Items.Add("Counter 1");
                cmbextra.Items.Add("Counter 2");
                cmbextra.Items.Add("Counter 3");
                cmbextra.Items.Add("Counter 4");
                cmbextra.Items.Add("Counter 5");
            }
            else
            {
               
                _hasExtra = false;
            }

            if (_hasExtra == false)
            {
                lblextra.Visible = false;
                cmbextra.Visible = false;
                lblerrorextra.Visible = false;
                btnregister.Top = 485;
                this.ClientSize = new System.Drawing.Size(680, 545);
            }
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
           
            lblerrorname.Text = "";
            lblerrorusername.Text = "";
            lblerroremail.Text = "";
            lblerrorphone.Text = "";
            lblerrorpass.Text = "";
            lblerrorconfirm.Text = "";
            lblerrordob.Text = "";
            lblerrorgender.Text = "";
            lblerroraddress.Text = "";
            lblerrorextra.Text = "";

            
            string name = txtname.Text.Trim();
            string username = txtusername.Text.Trim();
            string email = txtemail.Text.Trim();
            string phone = txtphone.Text.Trim();
            string address = rtbaddress.Text.Trim();

            
            bool ok = true;

            
            if (name == "")
            {
                lblerrorname.Text = "Please enter name";
                ok = false;
            }

            if (username == "")
            {
                lblerrorusername.Text = "Please enter username";
                ok = false;
            }

            
            if (!email.Contains("@") || !email.Contains(".") || email.StartsWith("@") || email.EndsWith("."))
            {
                lblerroremail.Text = "Please enter a valid email";
                ok = false;
            }

            
            bool phoneOk = true;
            if (phone.Length != 11 || !phone.StartsWith("01"))
            {
                phoneOk = false;
            }
            for (int i = 0; i < phone.Length; i++)
            {
                if (!char.IsDigit(phone[i]))
                {
                    phoneOk = false;
                }
            }
            if (phoneOk == false)
            {
                lblerrorphone.Text = "Phone must be 11 digits and start with 01";
                ok = false;
            }

            if (txtpass.Text.Length < 6)
            {
                lblerrorpass.Text = "Minimum 6 characters";
                ok = false;
            }

            if (txtconfirm.Text != txtpass.Text)
            {
                lblerrorconfirm.Text = "Password does not match";
                ok = false;
            }

            
            if (dtpdob.Value.Date > DateTime.Today.AddYears(-18))
            {
                lblerrordob.Text = "Must be at least 18 years old";
                ok = false;
            }

            if (rbmale.Checked == false && rbfemale.Checked == false)
            {
                lblerrorgender.Text = "Please select gender";
                ok = false;
            }

            if (address == "")
            {
                lblerroraddress.Text = "Please enter address";
                ok = false;
            }

            
            if (_hasExtra == true && cmbextra.Text == "")
            {
                lblerrorextra.Text = "Please select an option";
                ok = false;
            }

            
            if (ok == false)
            {
                return;
            }

            
            string gender = "Female";
            if (rbmale.Checked)
            {
                gender = "Male";
            }

            string extra = "";
            if (_hasExtra == true)
            {
                extra = cmbextra.Text;
            }

            
            try
            {
                User user = UserFactory.Create(_role, 0, name, username, txtpass.Text,
                                               email, phone, dtpdob.Value.Date, gender, address, extra);

                UserRepository repo = new UserRepository();
                repo.Add(user);

                MessageBox.Show(_role + " registered successfully!");
                this.Close();
            }
            catch (Exception ex)
            {
                
                if (ex.Message.Contains("UNIQUE"))
                {
                    lblerrorusername.Text = "Username already taken";
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}