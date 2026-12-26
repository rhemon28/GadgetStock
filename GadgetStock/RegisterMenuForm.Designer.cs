namespace GadgetStock
{
    partial class RegisterMenuForm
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
            this.lblmenu = new System.Windows.Forms.Label();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.btnManager = new System.Windows.Forms.Button();
            this.btnKeeper = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblmenu
            // 
            this.lblmenu.AutoSize = true;
            this.lblmenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblmenu.Location = new System.Drawing.Point(40, 20);
            this.lblmenu.Name = "lblmenu";
            this.lblmenu.Text = "Register a new user as:";
            // 
            // btnAdmin
            // 
            this.btnAdmin.Location = new System.Drawing.Point(40, 65);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(280, 45);
            this.btnAdmin.Text = "Admin";
            this.btnAdmin.UseVisualStyleBackColor = true;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            // 
            // btnManager
            // 
            this.btnManager.Location = new System.Drawing.Point(40, 125);
            this.btnManager.Name = "btnManager";
            this.btnManager.Size = new System.Drawing.Size(280, 45);
            this.btnManager.Text = "Store Manager";
            this.btnManager.UseVisualStyleBackColor = true;
            this.btnManager.Click += new System.EventHandler(this.btnManager_Click);
            // 
            // btnKeeper
            // 
            this.btnKeeper.Location = new System.Drawing.Point(40, 185);
            this.btnKeeper.Name = "btnKeeper";
            this.btnKeeper.Size = new System.Drawing.Size(280, 45);
            this.btnKeeper.Text = "Stock Keeper";
            this.btnKeeper.UseVisualStyleBackColor = true;
            this.btnKeeper.Click += new System.EventHandler(this.btnKeeper_Click);
            // 
            // btnSales
            // 
            this.btnSales.Location = new System.Drawing.Point(40, 245);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(280, 45);
            this.btnSales.Text = "Salesperson";
            this.btnSales.UseVisualStyleBackColor = true;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // RegisterMenuForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(360, 320);
            this.Controls.Add(this.lblmenu);
            this.Controls.Add(this.btnAdmin);
            this.Controls.Add(this.btnManager);
            this.Controls.Add(this.btnKeeper);
            this.Controls.Add(this.btnSales);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RegisterMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Register User";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblmenu;
        private System.Windows.Forms.Button btnAdmin;
        private System.Windows.Forms.Button btnManager;
        private System.Windows.Forms.Button btnKeeper;
        private System.Windows.Forms.Button btnSales;
    }
}