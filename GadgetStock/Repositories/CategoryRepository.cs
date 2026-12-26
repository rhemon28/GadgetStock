using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GadgetStock
{
    // ICategoryRepository interface-এর সব মেথড এখানে লিখতেই হবে
    public sealed class CategoryRepository : ICategoryRepository
    {
        // সব ক্যাটাগরি আনা
        public List<Category> GetAll()
        {
            List<Category> list = new List<Category>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "SELECT CategoryId, Name FROM Categories ORDER BY Name";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["CategoryId"]);
                string name = reader["Name"].ToString();
                Category c = new Category(id, name);
                list.Add(c);
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // id দিয়ে একটা ক্যাটাগরি আনা (না পেলে null)
        public Category GetById(int id)
        {
            Category c = null;

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "SELECT CategoryId, Name FROM Categories WHERE CategoryId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                c = new Category(Convert.ToInt32(reader["CategoryId"]), reader["Name"].ToString());
            }

            reader.Close();
            conn.Close();
            return c;
        }

        // নতুন ক্যাটাগরি যোগ
        public void Add(Category category)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "INSERT INTO Categories (Name) VALUES (@name)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", category.Name);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // ক্যাটাগরির নাম বদলানো
        public void Update(Category category)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "UPDATE Categories SET Name=@name WHERE CategoryId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", category.Name);
            cmd.Parameters.AddWithValue("@id", category.Id);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // ক্যাটাগরি মুছে ফেলা (প্রোডাক্ট থাকলে মোছা যাবে না)
        public void Delete(int id)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            // আগে দেখা এই ক্যাটাগরিতে কয়টা প্রোডাক্ট আছে
            string checkSql = "SELECT COUNT(*) FROM Products WHERE CategoryId=@id";
            SqlCommand checkCmd = new SqlCommand(checkSql, conn);
            checkCmd.Parameters.AddWithValue("@id", id);
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count > 0)
            {
                conn.Close();
                throw new InvalidOperationException("Cannot delete: products exist in this category.");
            }

            string sql = "DELETE FROM Categories WHERE CategoryId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // নাম দিয়ে খোঁজা (লেখার অংশ মিললেই হবে)
        public List<Category> Search(string keyword)
        {
            List<Category> list = new List<Category>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "SELECT CategoryId, Name FROM Categories WHERE Name LIKE @key ORDER BY Name";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["CategoryId"]);
                string name = reader["Name"].ToString();
                list.Add(new Category(id, name));
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // Method overloading: একই নাম Search, কিন্তু প্যারামিটার আলাদা।
        // exactMatch true হলে নাম হুবহু মিলতে হবে
        public List<Category> Search(string keyword, bool exactMatch)
        {
            if (exactMatch == false)
            {
                return Search(keyword);
            }

            List<Category> list = new List<Category>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "SELECT CategoryId, Name FROM Categories WHERE Name = @key";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@key", keyword);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["CategoryId"]);
                string name = reader["Name"].ToString();
                list.Add(new Category(id, name));
            }

            reader.Close();
            conn.Close();
            return list;
        }
    }
}