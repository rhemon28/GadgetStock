using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace GadgetStock
{
    public class SupplierRepository : IRepository<Supplier>, ISearchable<Supplier>
    {
        private const string SelectSql = "SELECT SupplierId, Name, Phone FROM Suppliers ";

        public List<Supplier> GetAll()
        {
            return Query(SelectSql + "ORDER BY Name");
        }

        public Supplier GetById(int id)
        {
            var list = Query(SelectSql + "WHERE SupplierId=@id", new SQLiteParameter("@id", id));
            return list.Count > 0 ? list[0] : null;
        }

        public void Add(Supplier s)
        {
            Execute("INSERT INTO Suppliers (Name, Phone) VALUES (@n, @p)",
                    new SQLiteParameter("@n", s.Name),
                    new SQLiteParameter("@p", s.Phone));
        }

        public void Update(Supplier s)
        {
            Execute("UPDATE Suppliers SET Name=@n, Phone=@p WHERE SupplierId=@id",
                    new SQLiteParameter("@n", s.Name),
                    new SQLiteParameter("@p", s.Phone),
                    new SQLiteParameter("@id", s.Id));
        }

        public void Delete(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var chk = new SQLiteCommand("SELECT COUNT(*) FROM Products WHERE SupplierId=@id", conn);
                chk.Parameters.AddWithValue("@id", id);
                if ((long)chk.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Cannot delete: products exist for this supplier.");
            }
            Execute("DELETE FROM Suppliers WHERE SupplierId=@id", new SQLiteParameter("@id", id));
        }

        // ISearchable<Supplier>: নাম বা ফোন দিয়ে
        public List<Supplier> Search(string keyword)
        {
            return Query(SelectSql + "WHERE Name LIKE @k OR Phone LIKE @k ORDER BY Name",
                         new SQLiteParameter("@k", "%" + keyword + "%"));
        }

        // Method overloading
        public List<Supplier> Search(string keyword, bool exactMatch)
        {
            if (!exactMatch) return Search(keyword);
            return Query(SelectSql + "WHERE Name = @k", new SQLiteParameter("@k", keyword));
        }

        private List<Supplier> Query(string sql, params SQLiteParameter[] ps)
        {
            var list = new List<Supplier>();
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
                            list.Add(new Supplier(
                                Convert.ToInt32(r["SupplierId"]),
                                r["Name"].ToString(),
                                r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString()));
                        }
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