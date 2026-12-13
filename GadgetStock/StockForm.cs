using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace GadgetStock
{
    public partial class StockForm : Form
    {
        private readonly StockRepository _repo = new StockRepository();
        private readonly ProductRepository _productRepo = new ProductRepository();

        public StockForm()
        {
            InitializeComponent();
            this.Load += (s, e) => { LoadProducts(); LoadLog(); };
            this.FormClosed += (s, e) => _repo.StockChanged -= OnStockChanged;
            _repo.StockChanged += OnStockChanged;   // event subscribe
            cmbProduct.SelectedIndexChanged += (s, e) => ShowCurrentQty();
        }

        private void LoadProducts()
        {
            cmbProduct.DataSource = _productRepo.GetAll();
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
            ShowCurrentQty();
        }

        private void LoadLog()
        {
            dgvLog.DataSource = _repo.GetAll();
        }

        private void ShowCurrentQty()
        {
            var p = cmbProduct.SelectedItem as Product;
            lblCurrentQty.Text = (p == null) ? "" : "Current stock: " + p.Quantity;
        }

        // Event handler: স্টক বদলালে নিজে থেকেই চলবে
        private void OnStockChanged(StockTransaction t, Product p)
        {
            LoadProducts();
            cmbProduct.SelectedValue = p.Id;
            ShowCurrentQty();
            LoadLog();
        }

        private void DoStock(StockType type)
        {
            var p = cmbProduct.SelectedItem as Product;
            if (p == null) { MessageBox.Show("Select a product."); return; }
            int qty = (int)numQty.Value;

            try
            {
                StockTransaction t;
                if (type == StockType.IN)
                    t = new StockIn(p.Id, qty);
                else
                    t = new StockOut(p.Id, qty);

                _repo.Add(t);
                MessageBox.Show("Stock updated.");
            }
            catch (InsufficientStockException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnStockIn_Click(object sender, EventArgs e) { DoStock(StockType.IN); }
        private void btnStockOut_Click(object sender, EventArgs e) { DoStock(StockType.OUT); }
    }
}