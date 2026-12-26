using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class SupplierForm : Form
    {
        private SupplierRepository _repo = new SupplierRepository();
        private int _selectedId = 0;

        public SupplierForm()
        {
            InitializeComponent();
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // গ্রিডে সব সাপ্লায়ার দেখানো ও ঘর খালি করা
        private void LoadData()
        {
            dgvSuppliers.DataSource = _repo.GetAll();
            ClearInputs();
        }

        private void ClearInputs()
        {
            _selectedId = 0;
            txtName.Text = "";
            txtPhone.Text = "";
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Supplier supplier = new Supplier(txtName.Text, txtPhone.Text);
                _repo.Add(supplier);
                LoadData();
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
                Supplier supplier = new Supplier(_selectedId, txtName.Text, txtPhone.Text);
                _repo.Update(supplier);
                LoadData();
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
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }
    }
}