using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class RegistrationForm : Form
    {
        private string _role;      // এই ফর্ম কোন রোলের জন্য
        private bool _hasExtra;    // বাড়তি ঘর (Branch / Shift / Counter) আছে কিনা

        // constructor ১: রোল না দিলে Customer ধরা হবে
        public RegistrationForm()
        {
            InitializeComponent();
            _role = "Customer";
            SetupForRole();
        }

        // constructor ২: রোলের নাম দিয়ে (overloading)
        public RegistrationForm(string role)
        {
            InitializeComponent();
            _role = role;
            SetupForRole();
        }

        // রোল অনুযায়ী ফর্ম সাজানো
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
                // Admin ও Customer-এর বাড়তি ঘর নেই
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
            // ধাপ ১: আগের error মুছে ফেলা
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

            // ধাপ ২: textbox-এর লেখা variable-এ নেওয়া (Trim() = আগে-পিছের স্পেস কেটে ফেলে)
            string name = txtname.Text.Trim();
            string username = txtusername.Text.Trim();
            string email = txtemail.Text.Trim();
            string phone = txtphone.Text.Trim();
            string address = rtbaddress.Text.Trim();

            // ok = true মানে এখনো কোনো ভুল পাওয়া যায়নি
            bool ok = true;

            // ধাপ ৩: প্রতিটা ঘর check করা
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

            // email: @ ও . দুটোই থাকতে হবে, শুরুতে @ বা শেষে . থাকা যাবে না
            if (!email.Contains("@") || !email.Contains(".") || email.StartsWith("@") || email.EndsWith("."))
            {
                lblerroremail.Text = "Please enter a valid email";
                ok = false;
            }

            // phone: ১১ অঙ্ক, 01 দিয়ে শুরু, আর প্রতিটা অক্ষর অঙ্ক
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

            // জন্মতারিখ: ১৮ বছর আগের তারিখের পরে হলে বয়স ১৮ এর কম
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

            // বাড়তি ঘর থাকলে সেটাও বাছতে হবে
            if (_hasExtra == true && cmbextra.Text == "")
            {
                lblerrorextra.Text = "Please select an option";
                ok = false;
            }

            // ধাপ ৪: ভুল থাকলে থেমে যাও, database-এ যাবে না
            if (ok == false)
            {
                return;
            }

            // ধাপ ৫: gender ও extra বের করা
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

            // ধাপ ৬: রোল অনুযায়ী object বানিয়ে database-এ সেভ করা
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
                // একই username আগে থেকে থাকলে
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