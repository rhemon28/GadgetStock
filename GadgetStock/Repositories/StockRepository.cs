using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;

namespace GadgetStock
{
    // Custom delegate
    public delegate void StockChangedHandler(StockTransaction transaction, Product product);

    public class StockRepository : IRepository<StockTransaction>
    {
        // Event: স্টক বদলালে ফর্ম নিজে রিফ্রেশ হবে
        public event StockChangedHandler StockChanged;

        private const string SelectSql =
            "SELECT l.LogId, l.ProductId, l.Type, l.Quantity, l.LogDate, p.Name AS ProductName " +
            "FROM StockLog l JOIN Products p ON l.ProductId = p.ProductId ";

        public List<StockTransaction> GetAll()
        {
            return Query(SelectSql + "ORDER BY l.LogId DESC");
        }

        // Method overloading: একটা প্রোডাক্টের হিস্ট্রি
        public List<StockTransaction> GetAll(int productId)
        {
            return Query(SelectSql + "WHERE l.ProductId=@pid ORDER BY l.LogId DESC",
                         new SQLiteParameter("@pid", productId));
        }

        public StockTransaction GetById(int id)
        {
            var list = Query(SelectSql + "WHERE l.LogId=@id", new SQLiteParameter("@id", id));
            return list.Count > 0 ? list[0] : null;
        }

        public void Add(StockTransaction t)
        {
            Process(t);
        }

        public void Update(StockTransaction t)
        {
            throw new NotSupportedException("Stock history cannot be edited.");
        }

        public void Delete(int id)
        {
            throw new NotSupportedException("Stock history cannot be deleted.");
        }

        private void Process(StockTransaction t)
        {
            Product product = new ProductRepository().GetById(t.ProductId);
            if (product == null)
                throw new InvalidOperationException("Product not found.");

            // Polymorphism: StockIn হলে বাড়বে, StockOut হলে কমবে
            t.Apply(product);

            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    var upd = new SQLiteCommand("UPDATE Products SET Quantity=@q WHERE ProductId=@id", conn, tx);
                    upd.Parameters.AddWithValue("@q", product.Quantity);
                    upd.Parameters.AddWithValue("@id", product.Id);
                    upd.ExecuteNonQuery();

                    var ins = new SQLiteCommand(
                        "INSERT INTO StockLog (ProductId, Type, Quantity) VALUES (@p, @t, @q)", conn, tx);
                    ins.Parameters.AddWithValue("@p", t.ProductId);
                    ins.Parameters.AddWithValue("@t", t.Type.ToString());   // "IN" বা "OUT"
                    ins.Parameters.AddWithValue("@q", t.Quantity);
                    ins.ExecuteNonQuery();

                    tx.Commit();
                }
            }

            if (StockChanged != null)
                StockChanged(t, product);   // event চালু
        }

        private List<StockTransaction> Query(string sql, params SQLiteParameter[] ps)
        {
            var list = new List<StockTransaction>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(ps);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["LogId"]);
                            int pid = Convert.ToInt32(r["ProductId"]);
                            int qty = Convert.ToInt32(r["Quantity"]);
                            DateTime date = DateTime.Parse(r["LogDate"].ToString(), CultureInfo.InvariantCulture);

                            StockTransaction t;
                            if (r["Type"].ToString() == "IN")
                                t = new StockIn(id, pid, qty, date);
                            else
                                t = new StockOut(id, pid, qty, date);

                            t.ProductName = r["ProductName"].ToString();
                            list.Add(t);
                        }
                    }
                }
            }
            return list;
        }
    }
}