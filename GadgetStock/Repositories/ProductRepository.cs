using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace GadgetStock
{
    public class ProductRepository : IRepository<Product>, ISearchable<Product>
    {
        private const string SelectSql =
            "SELECT p.ProductId, p.Name, p.Brand, p.Price, p.Quantity, p.CategoryId, p.SupplierId, " +
            "c.Name AS CategoryName, s.Name AS SupplierName " +
            "FROM Products p " +
            "JOIN Categories c ON p.CategoryId = c.CategoryId " +
            "JOIN Suppliers s ON p.SupplierId = s.SupplierId ";

        public List<Product> GetAll()
        {
            return Query(SelectSql + "ORDER BY p.Name");
        }

        public Product GetById(int id)
        {
            var list = Query(SelectSql + "WHERE p.ProductId=@id", new SQLiteParameter("@id", id));
            return list.Count > 0 ? list[0] : null;
        }

        public void Add(Product p)
        {
            Execute("INSERT INTO Products (Name, Brand, Price, Quantity, CategoryId, SupplierId) " +
                    "VALUES (@n, @b, @pr, @q, @c, @s)",
                    new SQLiteParameter("@n", p.Name),
                    new SQLiteParameter("@b", p.Brand),
                    new SQLiteParameter("@pr", (double)p.Price),
                    new SQLiteParameter("@q", p.Quantity),
                    new SQLiteParameter("@c", p.CategoryId),
                    new SQLiteParameter("@s", p.SupplierId));
        }

        // Quantity এখানে বদলায় না, ওটা শুধু Stock In/Out দিয়ে বদলাবে
        public void Update(Product p)
        {
            Execute("UPDATE Products SET Name=@n, Brand=@b, Price=@pr, CategoryId=@c, SupplierId=@s " +
                    "WHERE ProductId=@id",
                    new SQLiteParameter("@n", p.Name),
                    new SQLiteParameter("@b", p.Brand),
                    new SQLiteParameter("@pr", (double)p.Price),
                    new SQLiteParameter("@c", p.CategoryId),
                    new SQLiteParameter("@s", p.SupplierId),
                    new SQLiteParameter("@id", p.Id));
        }

        public void Delete(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var chk = new SQLiteCommand("SELECT COUNT(*) FROM StockLog WHERE ProductId=@id", conn);
                chk.Parameters.AddWithValue("@id", id);
                if ((long)chk.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Cannot delete: this product has stock history.");
            }
            Execute("DELETE FROM Products WHERE ProductId=@id", new SQLiteParameter("@id", id));
        }

        // ISearchable<Product>
        public List<Product> Search(string keyword)
        {
            return Query(SelectSql + "WHERE p.Name LIKE @k OR p.Brand LIKE @k ORDER BY p.Name",
                         new SQLiteParameter("@k", "%" + keyword + "%"));
        }

        // Method overloading
        public List<Product> Search(string keyword, int categoryId)
        {
            return Query(SelectSql + "WHERE (p.Name LIKE @k OR p.Brand LIKE @k) AND p.CategoryId=@c ORDER BY p.Name",
                         new SQLiteParameter("@k", "%" + keyword + "%"),
                         new SQLiteParameter("@c", categoryId));
        }

        private Product Map(SQLiteDataReader r)
        {
            var p = ProductFactory.Create(
                Convert.ToInt32(r["ProductId"]),
                r["Name"].ToString(),
                r["Brand"] == DBNull.Value ? "" : r["Brand"].ToString(),
                Convert.ToDecimal(r["Price"]),
                Convert.ToInt32(r["Quantity"]),
                Convert.ToInt32(r["CategoryId"]),
                Convert.ToInt32(r["SupplierId"]),
                r["CategoryName"].ToString());
            p.SupplierName = r["SupplierName"].ToString();
            return p;
        }

        private List<Product> Query(string sql, params SQLiteParameter[] ps)
        {
            var list = new List<Product>();   // আসলে MobilePhone, Headphone ইত্যাদির মিশ্রণ থাকবে
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(ps);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(Map(r));
                    }
                }
            }
            return list;
        }

        private void Execute(string sql, params SQLiteParameter[] ps)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(ps);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}