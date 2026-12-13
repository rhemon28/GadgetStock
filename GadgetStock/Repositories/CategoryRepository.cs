using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace GadgetStock
{
    public class CategoryRepository : IRepository<Category>, ISearchable<Category>
    {
        private const string SelectSql = "SELECT CategoryId, Name FROM Categories ";

        public List<Category> GetAll()
        {
            return Query(SelectSql + "ORDER BY Name");
        }

        public Category GetById(int id)
        {
            var list = Query(SelectSql + "WHERE CategoryId=@id", new SQLiteParameter("@id", id));
            return list.Count > 0 ? list[0] : null;
        }

        public void Add(Category c)
        {
            Execute("INSERT INTO Categories (Name) VALUES (@n)", new SQLiteParameter("@n", c.Name));
        }

        public void Update(Category c)
        {
            Execute("UPDATE Categories SET Name=@n WHERE CategoryId=@id",
                    new SQLiteParameter("@n", c.Name),
                    new SQLiteParameter("@id", c.Id));
        }

        public void Delete(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var chk = new SQLiteCommand("SELECT COUNT(*) FROM Products WHERE CategoryId=@id", conn);
                chk.Parameters.AddWithValue("@id", id);
                if ((long)chk.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Cannot delete: products exist in this category.");
            }
            Execute("DELETE FROM Categories WHERE CategoryId=@id", new SQLiteParameter("@id", id));
        }

        // ISearchable<Category>
        public List<Category> Search(string keyword)
        {
            return Query(SelectSql + "WHERE Name LIKE @k ORDER BY Name",
                         new SQLiteParameter("@k", "%" + keyword + "%"));
        }

        // Method overloading
        public List<Category> Search(string keyword, bool exactMatch)
        {
            if (!exactMatch) return Search(keyword);
            return Query(SelectSql + "WHERE Name = @k", new SQLiteParameter("@k", keyword));
        }

        private List<Category> Query(string sql, params SQLiteParameter[] ps)
        {
            var list = new List<Category>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(ps);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(new Category(Convert.ToInt32(r["CategoryId"]), r["Name"].ToString()));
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