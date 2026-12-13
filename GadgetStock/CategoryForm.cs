using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace GadgetStock
{
    public partial class CategoryForm : Form
    {
        private readonly CategoryRepository _repo = new CategoryRepository();
        private int _selectedId = 0;

        public CategoryForm()
        {
            InitializeComponent();
            this.Load += (s, e) => LoadData();
            dgvCategories.CellClick += dgvCategories_CellClick;
        }

        private void LoadData()
        {
            dgvCategories.DataSource = _repo.GetAll();   // List<Category>
            _selectedId = 0;
            txtName.Clear();
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var c = dgvCategories.Rows[e.RowIndex].DataBoundItem as Category;
            if (c == null) return;
            _selectedId = c.Id;
            txtName.Text = c.Name;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _repo.Add(new Category(txtName.Text));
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
                _repo.Update(new Category(_selectedId, txtName.Text));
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
            _selectedId = 0;
            txtName.Clear();
        }
    }
}