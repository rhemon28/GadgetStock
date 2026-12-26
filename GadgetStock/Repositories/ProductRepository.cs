using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GadgetStock
{
    public class ProductRepository : IProductRepository
    {
        // প্রোডাক্ট আনার সাধারণ SQL (ক্যাটাগরি ও সাপ্লায়ারের নামসহ, JOIN দিয়ে)
        private string selectSql =
            "SELECT p.ProductId, p.Name, p.Brand, p.Price, p.Quantity, p.CategoryId, p.SupplierId, " +
            "c.Name AS CategoryName, s.Name AS SupplierName " +
            "FROM Products p " +
            "JOIN Categories c ON p.CategoryId = c.CategoryId " +
            "JOIN Suppliers s ON p.SupplierId = s.SupplierId ";

        // database-এর এক সারি থেকে একটা Product object বানানো
        // ProductFactory ক্যাটাগরি দেখে ঠিক করে MobilePhone, Headphone নাকি অন্য কিছু
        private Product MakeProduct(SqlDataReader reader)
        {
            int id = Convert.ToInt32(reader["ProductId"]);
            string name = reader["Name"].ToString();
            string brand = reader["Brand"].ToString();
            decimal price = Convert.ToDecimal(reader["Price"]);
            int quantity = Convert.ToInt32(reader["Quantity"]);
            int categoryId = Convert.ToInt32(reader["CategoryId"]);
            int supplierId = Convert.ToInt32(reader["SupplierId"]);
            string categoryName = reader["CategoryName"].ToString();

            Product p = ProductFactory.Create(id, name, brand, price, quantity, categoryId, supplierId, categoryName);
            p.SupplierName = reader["SupplierName"].ToString();
            return p;
        }

        // সব প্রোডাক্ট আনা
        public List<Product> GetAll()
        {
            List<Product> list = new List<Product>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "ORDER BY p.Name";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(MakeProduct(reader));
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // id দিয়ে একটা প্রোডাক্ট আনা (না পেলে null)
        public Product GetById(int id)
        {
            Product p = null;

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "WHERE p.ProductId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                p = MakeProduct(reader);
            }

            reader.Close();
            conn.Close();
            return p;
        }

        // নতুন প্রোডাক্ট যোগ
        public void Add(Product product)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "INSERT INTO Products (Name, Brand, Price, Quantity, CategoryId, SupplierId) " +
                         "VALUES (@name, @brand, @price, @quantity, @categoryId, @supplierId)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@brand", product.Brand);
            cmd.Parameters.AddWithValue("@price", product.Price);
            cmd.Parameters.AddWithValue("@quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@categoryId", product.CategoryId);
            cmd.Parameters.AddWithValue("@supplierId", product.SupplierId);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // প্রোডাক্টের তথ্য বদলানো।
        // Quantity এখানে বদলায় না, ওটা শুধু Stock In/Out দিয়ে বদলায়
        public void Update(Product product)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "UPDATE Products SET Name=@name, Brand=@brand, Price=@price, " +
                         "CategoryId=@categoryId, SupplierId=@supplierId WHERE ProductId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", product.Name);
            cmd.Parameters.AddWithValue("@brand", product.Brand);
            cmd.Parameters.AddWithValue("@price", product.Price);
            cmd.Parameters.AddWithValue("@categoryId", product.CategoryId);
            cmd.Parameters.AddWithValue("@supplierId", product.SupplierId);
            cmd.Parameters.AddWithValue("@id", product.Id);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // প্রোডাক্ট মুছে ফেলা (স্টকের হিস্ট্রি থাকলে মোছা যাবে না)
        public void Delete(int id)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string checkSql = "SELECT COUNT(*) FROM StockLog WHERE ProductId=@id";
            SqlCommand checkCmd = new SqlCommand(checkSql, conn);
            checkCmd.Parameters.AddWithValue("@id", id);
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count > 0)
            {
                conn.Close();
                throw new InvalidOperationException("Cannot delete: this product has stock history.");
            }

            string sql = "DELETE FROM Products WHERE ProductId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // নাম বা ব্র্যান্ড দিয়ে খোঁজা
        public List<Product> Search(string keyword)
        {
            List<Product> list = new List<Product>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "WHERE p.Name LIKE @key OR p.Brand LIKE @key ORDER BY p.Name";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(MakeProduct(reader));
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // Method overloading: নাম/ব্র্যান্ড আর ক্যাটাগরি, দুটো মিলিয়ে খোঁজা
        public List<Product> Search(string keyword, int categoryId)
        {
            List<Product> list = new List<Product>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql +
                         "WHERE (p.Name LIKE @key OR p.Brand LIKE @key) AND p.CategoryId=@categoryId " +
                         "ORDER BY p.Name";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
            cmd.Parameters.AddWithValue("@categoryId", categoryId);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(MakeProduct(reader));
            }

            reader.Close();
            conn.Close();
            return list;
        }
    }
}