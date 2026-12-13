using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace GadgetStock
{
    public partial class SupplierForm : Form
    {
        private readonly SupplierRepository _repo = new SupplierRepository();
        private int _selectedId = 0;

        public SupplierForm()
        {
            InitializeComponent();
            this.Load += (s, e) => LoadData();
            dgvSuppliers.CellClick += dgvSuppliers_CellClick;
        }

        private void LoadData()
        {
            dgvSuppliers.DataSource = _repo.GetAll();   // List<Supplier>
            ClearInputs();
        }

        private void ClearInputs()
        {
            _selectedId = 0;
            txtName.Clear();
            txtPhone.Clear();
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var s = dgvSuppliers.Rows[e.RowIndex].DataBoundItem as Supplier;
            if (s == null) return;
            _selectedId = s.Id;
            txtName.Text = s.Name;
            txtPhone.Text = s.Phone;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _repo.Add(new Supplier(txtName.Text, txtPhone.Text));
                LoadData();
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { MessageBox.Show("Select a row first."); return; }
            try
            {
                _repo.Update(new Supplier(_selectedId, txtName.Text, txtPhone.Text));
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }
    }
}