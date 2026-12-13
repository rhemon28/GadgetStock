using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace GadgetStock
{
    public partial class ProductForm : Form
    {
        private readonly ProductRepository _repo = new ProductRepository();
        private int _selectedId = 0;

        public ProductForm()
        {
            InitializeComponent();
            this.Load += (s, e) => { LoadCombos(); LoadData(); };
            dgvProducts.CellClick += dgvProducts_CellClick;
        }

        private void LoadCombos()
        {
            cmbCategory.DataSource = new CategoryRepository().GetAll();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";

            cmbSupplier.DataSource = new SupplierRepository().GetAll();
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "Id";
        }

        private void LoadData()
        {
            dgvProducts.DataSource = _repo.GetAll();
            if (dgvProducts.Columns["CategoryId"] != null) dgvProducts.Columns["CategoryId"].Visible = false;
            if (dgvProducts.Columns["SupplierId"] != null) dgvProducts.Columns["SupplierId"].Visible = false;
            ClearInputs();
        }

        private void ClearInputs()
        {
            _selectedId = 0;
            txtName.Clear(); txtBrand.Clear(); txtPrice.Clear(); txtQuantity.Clear();
            txtQuantity.Enabled = true;   // নতুন প্রোডাক্টে শুরুর Quantity দেওয়া যাবে
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var p = dgvProducts.Rows[e.RowIndex].DataBoundItem as Product;
            if (p == null) return;
            _selectedId = p.Id;
            txtName.Text = p.Name;
            txtBrand.Text = p.Brand;
            txtPrice.Text = p.Price.ToString();
            txtQuantity.Text = p.Quantity.ToString();
            txtQuantity.Enabled = false;   // Quantity শুধু Stock ফর্ম থেকে বদলাবে
            cmbCategory.SelectedValue = p.CategoryId;
            cmbSupplier.SelectedValue = p.SupplierId;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price; int qty;
            if (!decimal.TryParse(txtPrice.Text, out price)) { MessageBox.Show("Enter a valid price."); return; }
            if (!int.TryParse(txtQuantity.Text, out qty)) { MessageBox.Show("Enter a valid quantity."); return; }

            try
            {
                var cat = (Category)cmbCategory.SelectedItem;
                var sup = (Supplier)cmbSupplier.SelectedItem;

                // Factory দেখে ক্যাটাগরি অনুযায়ী সঠিক সাবক্লাস বানাবে
                Product p = ProductFactory.Create(0, txtName.Text, txtBrand.Text, price, qty, cat.Id, sup.Id, cat.Name);
                _repo.Add(p);
                LoadData();
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Select a row first."); return; }
            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price)) { MessageBox.Show("Enter a valid price."); return; }

            try
            {
                var cat = (Category)cmbCategory.SelectedItem;
                var sup = (Supplier)cmbSupplier.SelectedItem;
                Product p = ProductFactory.Create(_selectedId, txtName.Text, txtBrand.Text, price, 0, cat.Id, sup.Id, cat.Name);
                _repo.Update(p);
                LoadData();
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Select a row first."); return; }
            try
            {
                _repo.Delete(_selectedId);
                LoadData();
            }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string k = txtSearch.Text.Trim();
            dgvProducts.DataSource = (k == "") ? _repo.GetAll() : _repo.Search(k);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            txtSearch.Clear();
            dgvProducts.DataSource = _repo.GetAll();
        }
    }
}