using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class CategoryForm : Form
    {
        private CategoryRepository _repo = new CategoryRepository();
        private int _selectedId = 0;   // গ্রিডে কোন সারি বাছা হয়েছে (0 মানে কিছু বাছা হয়নি)

        public CategoryForm()
        {
            InitializeComponent();
        }

        // ফর্ম খোলার সময় এই মেথড নিজে চলে
        private void CategoryForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // গ্রিডে সব ক্যাটাগরি দেখানো ও ঘর খালি করা
        private void LoadData()
        {
            dgvCategories.DataSource = _repo.GetAll();
            _selectedId = 0;
            txtName.Text = "";
        }

        // গ্রিডের কোনো ঘরে ক্লিক করলে সেই সারির তথ্য ওপরের ঘরে আসবে
        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // হেডারে ক্লিক করলে RowIndex -1 হয়, তখন কিছু করার নেই
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Name"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Category category = new Category(txtName.Text);
                _repo.Add(category);
                LoadData();
            }
            catch (ArgumentException ex)
            {
                // নাম ফাঁকা থাকলে এই ভুল আসে
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("UNIQUE"))
                {
                    MessageBox.Show("This category already exists.");
                }
                else
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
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
                Category category = new Category(_selectedId, txtName.Text);
                _repo.Update(category);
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
                // প্রোডাক্ট থাকলে মোছা যায় না
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _selectedId = 0;
            txtName.Text = "";
        }
    }
}