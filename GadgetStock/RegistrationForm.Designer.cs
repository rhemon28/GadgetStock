namespace GadgetStock
{
    partial class RegistrationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lbltitle = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.lblerrorname = new System.Windows.Forms.Label();
            this.lblusername = new System.Windows.Forms.Label();
            this.lblerrorusername = new System.Windows.Forms.Label();
            this.lblemail = new System.Windows.Forms.Label();
            this.lblerroremail = new System.Windows.Forms.Label();
            this.lblphone = new System.Windows.Forms.Label();
            this.lblerrorphone = new System.Windows.Forms.Label();
            this.lblpass = new System.Windows.Forms.Label();
            this.lblerrorpass = new System.Windows.Forms.Label();
            this.lblconfirm = new System.Windows.Forms.Label();
            this.lblerrorconfirm = new System.Windows.Forms.Label();
            this.lbldob = new System.Windows.Forms.Label();
            this.lblerrordob = new System.Windows.Forms.Label();
            this.lblgender = new System.Windows.Forms.Label();
            this.lblerrorgender = new System.Windows.Forms.Label();
            this.lbladdress = new System.Windows.Forms.Label();
            this.lblerroraddress = new System.Windows.Forms.Label();
            this.lblextra = new System.Windows.Forms.Label();
            this.lblerrorextra = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtusername = new System.Windows.Forms.TextBox();
            this.txtemail = new System.Windows.Forms.TextBox();
            this.txtphone = new System.Windows.Forms.TextBox();
            this.txtpass = new System.Windows.Forms.TextBox();
            this.txtconfirm = new System.Windows.Forms.TextBox();
            this.dtpdob = new System.Windows.Forms.DateTimePicker();
            this.rbmale = new System.Windows.Forms.RadioButton();
            this.rbfemale = new System.Windows.Forms.RadioButton();
            this.rtbaddress = new System.Windows.Forms.RichTextBox();
            this.cmbextra = new System.Windows.Forms.ComboBox();
            this.btnregister = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbltitle.Location = new System.Drawing.Point(30, 20);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Text = "Register";
            // 
            // name
            // 
            this.lblname.AutoSize = true;
            this.lblname.Location = new System.Drawing.Point(30, 78);
            this.lblname.Name = "lblname";
            this.lblname.Text = "Full Name";
            this.txtname.Location = new System.Drawing.Point(160, 75);
            this.txtname.MaxLength = 100;
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(240, 20);
            this.lblerrorname.AutoSize = true;
            this.lblerrorname.ForeColor = System.Drawing.Color.Red;
            this.lblerrorname.Location = new System.Drawing.Point(420, 78);
            this.lblerrorname.Name = "lblerrorname";
            // 
            // username
            // 
            this.lblusername.AutoSize = true;
            this.lblusername.Location = new System.Drawing.Point(30, 118);
            this.lblusername.Name = "lblusername";
            this.lblusername.Text = "Username";
            this.txtusername.Location = new System.Drawing.Point(160, 115);
            this.txtusername.MaxLength = 50;
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(240, 20);
            this.lblerrorusername.AutoSize = true;
            this.lblerrorusername.ForeColor = System.Drawing.Color.Red;
            this.lblerrorusername.Location = new System.Drawing.Point(420, 118);
            this.lblerrorusername.Name = "lblerrorusername";
            // 
            // email
            // 
            this.lblemail.AutoSize = true;
            this.lblemail.Location = new System.Drawing.Point(30, 158);
            this.lblemail.Name = "lblemail";
            this.lblemail.Text = "Email";
            this.txtemail.Location = new System.Drawing.Point(160, 155);
            this.txtemail.MaxLength = 100;
            this.txtemail.Name = "txtemail";
            this.txtemail.Size = new System.Drawing.Size(240, 20);
            this.lblerroremail.AutoSize = true;
            this.lblerroremail.ForeColor = System.Drawing.Color.Red;
            this.lblerroremail.Location = new System.Drawing.Point(420, 158);
            this.lblerroremail.Name = "lblerroremail";
            // 
            // phone
            // 
            this.lblphone.AutoSize = true;
            this.lblphone.Location = new System.Drawing.Point(30, 198);
            this.lblphone.Name = "lblphone";
            this.lblphone.Text = "Phone";
            this.txtphone.Location = new System.Drawing.Point(160, 195);
            this.txtphone.MaxLength = 11;
            this.txtphone.Name = "txtphone";
            this.txtphone.Size = new System.Drawing.Size(240, 20);
            this.lblerrorphone.AutoSize = true;
            this.lblerrorphone.ForeColor = System.Drawing.Color.Red;
            this.lblerrorphone.Location = new System.Drawing.Point(420, 198);
            this.lblerrorphone.Name = "lblerrorphone";
            // 
            // password
            // 
            this.lblpass.AutoSize = true;
            this.lblpass.Location = new System.Drawing.Point(30, 238);
            this.lblpass.Name = "lblpass";
            this.lblpass.Text = "Password";
            this.txtpass.Location = new System.Drawing.Point(160, 235);
            this.txtpass.MaxLength = 50;
            this.txtpass.Name = "txtpass";
            this.txtpass.Size = new System.Drawing.Size(240, 20);
            this.txtpass.UseSystemPasswordChar = true;
            this.lblerrorpass.AutoSize = true;
            this.lblerrorpass.ForeColor = System.Drawing.Color.Red;
            this.lblerrorpass.Location = new System.Drawing.Point(420, 238);
            this.lblerrorpass.Name = "lblerrorpass";
            // 
            // confirm password
            // 
            this.lblconfirm.AutoSize = true;
            this.lblconfirm.Location = new System.Drawing.Point(30, 278);
            this.lblconfirm.Name = "lblconfirm";
            this.lblconfirm.Text = "Confirm Password";
            this.txtconfirm.Location = new System.Drawing.Point(160, 275);
            this.txtconfirm.MaxLength = 50;
            this.txtconfirm.Name = "txtconfirm";
            this.txtconfirm.Size = new System.Drawing.Size(240, 20);
            this.txtconfirm.UseSystemPasswordChar = true;
            this.lblerrorconfirm.AutoSize = true;
            this.lblerrorconfirm.ForeColor = System.Drawing.Color.Red;
            this.lblerrorconfirm.Location = new System.Drawing.Point(420, 278);
            this.lblerrorconfirm.Name = "lblerrorconfirm";
            // 
            // date of birth
            // 
            this.lbldob.AutoSize = true;
            this.lbldob.Location = new System.Drawing.Point(30, 318);
            this.lbldob.Name = "lbldob";
            this.lbldob.Text = "Date of Birth";
            this.dtpdob.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdob.Location = new System.Drawing.Point(160, 315);
            this.dtpdob.Name = "dtpdob";
            this.dtpdob.Size = new System.Drawing.Size(240, 20);
            this.lblerrordob.AutoSize = true;
            this.lblerrordob.ForeColor = System.Drawing.Color.Red;
            this.lblerrordob.Location = new System.Drawing.Point(420, 318);
            this.lblerrordob.Name = "lblerrordob";
            // 
            // gender
            // 
            this.lblgender.AutoSize = true;
            this.lblgender.Location = new System.Drawing.Point(30, 358);
            this.lblgender.Name = "lblgender";
            this.lblgender.Text = "Gender";
            this.rbmale.AutoSize = true;
            this.rbmale.Location = new System.Drawing.Point(160, 355);
            this.rbmale.Name = "rbmale";
            this.rbmale.Text = "Male";
            this.rbfemale.AutoSize = true;
            this.rbfemale.Location = new System.Drawing.Point(250, 355);
            this.rbfemale.Name = "rbfemale";
            this.rbfemale.Text = "Female";
            this.lblerrorgender.AutoSize = true;
            this.lblerrorgender.ForeColor = System.Drawing.Color.Red;
            this.lblerrorgender.Location = new System.Drawing.Point(420, 358);
            this.lblerrorgender.Name = "lblerrorgender";
            // 
            // address
            // 
            this.lbladdress.AutoSize = true;
            this.lbladdress.Location = new System.Drawing.Point(30, 398);
            this.lbladdress.Name = "lbladdress";
            this.lbladdress.Text = "Address";
            this.rtbaddress.Location = new System.Drawing.Point(160, 395);
            this.rtbaddress.MaxLength = 200;
            this.rtbaddress.Name = "rtbaddress";
            this.rtbaddress.Size = new System.Drawing.Size(240, 70);
            this.rtbaddress.Text = "";
            this.lblerroraddress.AutoSize = true;
            this.lblerroraddress.ForeColor = System.Drawing.Color.Red;
            this.lblerroraddress.Location = new System.Drawing.Point(420, 398);
            this.lblerroraddress.Name = "lblerroraddress";
            // 
            // বাড়তি ঘর (Branch / Shift / Counter)
            // 
            this.lblextra.AutoSize = true;
            this.lblextra.Location = new System.Drawing.Point(30, 488);
            this.lblextra.Name = "lblextra";
            this.lblextra.Text = "Extra";
            this.cmbextra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbextra.Location = new System.Drawing.Point(160, 485);
            this.cmbextra.Name = "cmbextra";
            this.cmbextra.Size = new System.Drawing.Size(240, 21);
            this.lblerrorextra.AutoSize = true;
            this.lblerrorextra.ForeColor = System.Drawing.Color.Red;
            this.lblerrorextra.Location = new System.Drawing.Point(420, 488);
            this.lblerrorextra.Name = "lblerrorextra";
            // 
            // btnregister
            // 
            this.btnregister.Location = new System.Drawing.Point(160, 535);
            this.btnregister.Name = "btnregister";
            this.btnregister.Size = new System.Drawing.Size(110, 35);
            this.btnregister.Text = "Register";
            this.btnregister.UseVisualStyleBackColor = true;
            this.btnregister.Click += new System.EventHandler(this.btnregister_Click);
            // 
            // RegistrationForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(680, 600);
            this.Controls.Add(this.lbltitle);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblerrorname);
            this.Controls.Add(this.lblusername);
            this.Controls.Add(this.txtusername);
            this.Controls.Add(this.lblerrorusername);
            this.Controls.Add(this.lblemail);
            this.Controls.Add(this.txtemail);
            this.Controls.Add(this.lblerroremail);
            this.Controls.Add(this.lblphone);
            this.Controls.Add(this.txtphone);
            this.Controls.Add(this.lblerrorphone);
            this.Controls.Add(this.lblpass);
            this.Controls.Add(this.txtpass);
            this.Controls.Add(this.lblerrorpass);
            this.Controls.Add(this.lblconfirm);
            this.Controls.Add(this.txtconfirm);
            this.Controls.Add(this.lblerrorconfirm);
            this.Controls.Add(this.lbldob);
            this.Controls.Add(this.dtpdob);
            this.Controls.Add(this.lblerrordob);
            this.Controls.Add(this.lblgender);
            this.Controls.Add(this.rbmale);
            this.Controls.Add(this.rbfemale);
            this.Controls.Add(this.lblerrorgender);
            this.Controls.Add(this.lbladdress);
            this.Controls.Add(this.rtbaddress);
            this.Controls.Add(this.lblerroraddress);
            this.Controls.Add(this.lblextra);
            this.Controls.Add(this.cmbextra);
            this.Controls.Add(this.lblerrorextra);
            this.Controls.Add(this.btnregister);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registration";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblerrorname;
        private System.Windows.Forms.Label lblusername;
        private System.Windows.Forms.Label lblerrorusername;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.Label lblerroremail;
        private System.Windows.Forms.Label lblphone;
        private System.Windows.Forms.Label lblerrorphone;
        private System.Windows.Forms.Label lblpass;
        private System.Windows.Forms.Label lblerrorpass;
        private System.Windows.Forms.Label lblconfirm;
        private System.Windows.Forms.Label lblerrorconfirm;
        private System.Windows.Forms.Label lbldob;
        private System.Windows.Forms.Label lblerrordob;
        private System.Windows.Forms.Label lblgender;
        private System.Windows.Forms.Label lblerrorgender;
        private System.Windows.Forms.Label lbladdress;
        private System.Windows.Forms.Label lblerroraddress;
        private System.Windows.Forms.Label lblextra;
        private System.Windows.Forms.Label lblerrorextra;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.TextBox txtemail;
        private System.Windows.Forms.TextBox txtphone;
        private System.Windows.Forms.TextBox txtpass;
        private System.Windows.Forms.TextBox txtconfirm;
        private System.Windows.Forms.DateTimePicker dtpdob;
        private System.Windows.Forms.RadioButton rbmale;
        private System.Windows.Forms.RadioButton rbfemale;
        private System.Windows.Forms.RichTextBox rtbaddress;
        private System.Windows.Forms.ComboBox cmbextra;
        private System.Windows.Forms.Button btnregister;
    }
}