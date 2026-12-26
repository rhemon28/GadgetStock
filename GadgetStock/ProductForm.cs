using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class ProductForm : Form
    {
        private ProductRepository _repo = new ProductRepository();
        private int _selectedId = 0;

        public ProductForm()
        {
            InitializeComponent();
        }

        // ফর্ম খোলার সময়: ড্রপডাউন ভরা, গ্রিডে প্রোডাক্ট দেখানো, রোল অনুযায়ী বাটন ঠিক করা
        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadData();
            ApplyRole();
        }

        // ক্যাটাগরি ও সাপ্লায়ারের ড্রপডাউন ভরা
        private void LoadCombos()
        {
            CategoryRepository categoryRepo = new CategoryRepository();
            cmbCategory.DataSource = categoryRepo.GetAll();
            cmbCategory.DisplayMember = "Name";   // ড্রপডাউনে যে লেখা দেখাবে
            cmbCategory.ValueMember = "Id";       // ভেতরে যে মান রাখবে

            SupplierRepository supplierRepo = new SupplierRepository();
            cmbSupplier.DataSource = supplierRepo.GetAll();
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "Id";
        }

        // গ্রিডে সব প্রোডাক্ট দেখানো
        private void LoadData()
        {
            dgvProducts.DataSource = _repo.GetAll();

            // ID-র কলাম দুটো দেখানোর দরকার নেই, নামের কলাম আছে
            if (dgvProducts.Columns["CategoryId"] != null)
            {
                dgvProducts.Columns["CategoryId"].Visible = false;
            }
            if (dgvProducts.Columns["SupplierId"] != null)
            {
                dgvProducts.Columns["SupplierId"].Visible = false;
            }

            ClearInputs();
        }

        private void ClearInputs()
        {
            _selectedId = 0;
            txtName.Text = "";
            txtBrand.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
            txtQuantity.Enabled = Session.CurrentUser.CanManageProducts();
        }

        // গ্রিডের সারিতে ক্লিক করলে তথ্য ওপরের ঘরে আসবে
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtBrand.Text = row.Cells["Brand"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
            cmbCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
            cmbSupplier.SelectedValue = Convert.ToInt32(row.Cells["SupplierId"].Value);

            // Quantity শুধু Stock ফর্ম থেকে বদলানো যাবে
            txtQuantity.Enabled = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem == null || cmbSupplier.SelectedItem == null)
            {
                MessageBox.Show("Please select a category and a supplier.");
                return;
            }

            try
            {
                decimal price = Convert.ToDecimal(txtPrice.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);

                Category category = (Category)cmbCategory.SelectedItem;
                Supplier supplier = (Supplier)cmbSupplier.SelectedItem;

                // ProductFactory ক্যাটাগরির নাম দেখে ঠিক করে MobilePhone নাকি Headphone ইত্যাদি
                Product product = ProductFactory.Create(0, txtName.Text, txtBrand.Text, price, quantity,
                                                        category.Id, supplier.Id, category.Name);
                _repo.Add(product);
                LoadData();
            }
            catch (FormatException)
            {
                // দাম বা সংখ্যা ঘরে অক্ষর লিখলে
                MessageBox.Show("Price and quantity must be numbers.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Select a row first.");
                return;
            }

            try
            {
                decimal price = Convert.ToDecimal(txtPrice.Text);

                Category category = (Category)cmbCategory.SelectedItem;
                Supplier supplier = (Supplier)cmbSupplier.SelectedItem;

                // Quantity এখানে 0 দিচ্ছি, কারণ Update করার সময় Quantity বদলায় না
                Product product = ProductFactory.Create(_selectedId, txtName.Text, txtBrand.Text, price, 0,
                                                        category.Id, supplier.Id, category.Name);
                _repo.Update(product);
                LoadData();
            }
            catch (FormatException)
            {
                MessageBox.Show("Price must be a number.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Select a row first.");
                return;
            }

            try
            {
                _repo.Delete(_selectedId);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                // স্টকের হিস্ট্রি থাকলে মোছা যায় না
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (keyword == "")
            {
                dgvProducts.DataSource = _repo.GetAll();
            }
            else
            {
                dgvProducts.DataSource = _repo.Search(keyword);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            txtSearch.Text = "";
            dgvProducts.DataSource = _repo.GetAll();
        }

        // রোল অনুযায়ী ঘর ও বাটন চালু বা বন্ধ করা
        private void ApplyRole()
        {
            bool canManage = Session.CurrentUser.CanManageProducts();

            txtName.Enabled = canManage;
            txtBrand.Enabled = canManage;
            txtPrice.Enabled = canManage;
            txtQuantity.Enabled = canManage;
            cmbCategory.Enabled = canManage;
            cmbSupplier.Enabled = canManage;
            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;
        }
    }
}