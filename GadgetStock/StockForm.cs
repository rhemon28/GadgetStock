using System;
using System.Windows.Forms;

namespace GadgetStock
{
    public partial class StockForm : Form
    {
        private StockRepository _repo = new StockRepository();
        private ProductRepository _productRepo = new ProductRepository();

        public StockForm()
        {
            InitializeComponent();

            // রোল অনুযায়ী বাটন চালু বা বন্ধ (Stock Keeper শুধু In, Salesperson শুধু Out)
            btnStockIn.Enabled = Session.CurrentUser.CanStockIn();
            btnStockOut.Enabled = Session.CurrentUser.CanStockOut();
        }

        private void StockForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadLog();
        }

        // ড্রপডাউনে সব প্রোডাক্ট আনা
        private void LoadProducts()
        {
            cmbProduct.DataSource = _productRepo.GetAll();
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
            ShowCurrentQty();
        }

        // গ্রিডে স্টকের হিস্ট্রি দেখানো
        private void LoadLog()
        {
            dgvLog.DataSource = _repo.GetAll();
        }

        // প্রোডাক্ট বদলালে বর্তমান স্টক দেখানো
        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowCurrentQty();
        }

        private void ShowCurrentQty()
        {
            Product product = (Product)cmbProduct.SelectedItem;

            if (product == null)
            {
                lblCurrentQty.Text = "";
            }
            else
            {
                lblCurrentQty.Text = "Current stock: " + product.Quantity;
            }
        }

        // Stock In বা Out-এর সাধারণ কাজ
        private void DoStock(StockType type)
        {
            Product product = (Product)cmbProduct.SelectedItem;

            if (product == null)
            {
                MessageBox.Show("Select a product.");
                return;
            }

            int quantity = Convert.ToInt32(numQty.Value);

            try
            {
                StockTransaction transaction;

                if (type == StockType.IN)
                {
                    transaction = new StockIn(product.Id, quantity);
                }
                else
                {
                    transaction = new StockOut(product.Id, quantity);
                }

                _repo.Add(transaction);
                MessageBox.Show("Stock updated.");

                // সফল হলে প্রোডাক্টের নতুন স্টক ও হিস্ট্রি আবার দেখানো
                int selectedId = product.Id;
                LoadProducts();
                cmbProduct.SelectedValue = selectedId;
                ShowCurrentQty();
                LoadLog();
            }
            catch (InsufficientStockException ex)
            {
                // স্টকের চেয়ে বেশি বের করতে চাইলে
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            DoStock(StockType.IN);
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            DoStock(StockType.OUT);
        }
    }
}