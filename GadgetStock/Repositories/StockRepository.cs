using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GadgetStock
{
    public class StockRepository : IStockRepository
    {
        // হিস্ট্রি আনার সাধারণ SQL (প্রোডাক্টের নামসহ)
        private string selectSql =
            "SELECT l.LogId, l.ProductId, l.Type, l.Quantity, l.LogDate, p.Name AS ProductName " +
            "FROM StockLog l JOIN Products p ON l.ProductId = p.ProductId ";

        // database-এর এক সারি থেকে StockIn বা StockOut বানানো
        private StockTransaction MakeTransaction(SqlDataReader reader)
        {
            int id = Convert.ToInt32(reader["LogId"]);
            int productId = Convert.ToInt32(reader["ProductId"]);
            int quantity = Convert.ToInt32(reader["Quantity"]);
            DateTime date = Convert.ToDateTime(reader["LogDate"]);

            StockTransaction t;
            if (reader["Type"].ToString() == "IN")
            {
                t = new StockIn(id, productId, quantity, date);
            }
            else
            {
                t = new StockOut(id, productId, quantity, date);
            }

            t.ProductName = reader["ProductName"].ToString();
            return t;
        }

        // সব হিস্ট্রি (নতুন আগে)
        public List<StockTransaction> GetAll()
        {
            List<StockTransaction> list = new List<StockTransaction>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "ORDER BY l.LogId DESC";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(MakeTransaction(reader));
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // Method overloading: শুধু একটা প্রোডাক্টের হিস্ট্রি
        public List<StockTransaction> GetAll(int productId)
        {
            List<StockTransaction> list = new List<StockTransaction>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "WHERE l.ProductId=@productId ORDER BY l.LogId DESC";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@productId", productId);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(MakeTransaction(reader));
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // id দিয়ে একটা লেনদেন আনা (না পেলে null)
        public StockTransaction GetById(int id)
        {
            StockTransaction t = null;

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "WHERE l.LogId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                t = MakeTransaction(reader);
            }

            reader.Close();
            conn.Close();
            return t;
        }

        // নতুন লেনদেন: স্টক আপডেট করা আর হিস্ট্রিতে লিখে রাখা
        public void Add(StockTransaction t)
        {
            // ধাপ ১: প্রোডাক্টটা database থেকে আনা
            ProductRepository productRepo = new ProductRepository();
            Product product = productRepo.GetById(t.ProductId);

            if (product == null)
            {
                throw new InvalidOperationException("Product not found.");
            }

            // ধাপ ২: স্টক বাড়ানো বা কমানো।
            // t যদি StockIn হয় তাহলে বাড়ে, StockOut হলে কমে (polymorphism)।
            // স্টক কম থাকলে এখানেই InsufficientStockException আসবে, database-এ কিছু যাবে না
            t.Apply(product);

            // ধাপ ৩: নতুন Quantity আর হিস্ট্রির লাইন database-এ সেভ করা
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "UPDATE Products SET Quantity=@quantity WHERE ProductId=@id; " +
                         "INSERT INTO StockLog (ProductId, Type, Quantity) VALUES (@productId, @type, @qty)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@id", product.Id);
            cmd.Parameters.AddWithValue("@productId", t.ProductId);
            cmd.Parameters.AddWithValue("@type", t.Type.ToString());   // "IN" বা "OUT"
            cmd.Parameters.AddWithValue("@qty", t.Quantity);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // স্টকের হিস্ট্রি বদলানো যায় না
        public void Update(StockTransaction transaction)
        {
            throw new NotSupportedException("Stock history cannot be edited.");
        }

        // স্টকের হিস্ট্রি মোছা যায় না
        public void Delete(int id)
        {
            throw new NotSupportedException("Stock history cannot be deleted.");
        }
    }
}