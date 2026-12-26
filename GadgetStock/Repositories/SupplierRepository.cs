using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GadgetStock
{
    public class SupplierRepository : ISupplierRepository
    {
        // সব সাপ্লায়ার আনা
        public List<Supplier> GetAll()
        {
            List<Supplier> list = new List<Supplier>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "SELECT SupplierId, Name, Phone FROM Suppliers ORDER BY Name";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["SupplierId"]);
                string name = reader["Name"].ToString();
                string phone = reader["Phone"].ToString();
                list.Add(new Supplier(id, name, phone));
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // id দিয়ে একজন সাপ্লায়ার আনা (না পেলে null)
        public Supplier GetById(int id)
        {
            Supplier s = null;

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "SELECT SupplierId, Name, Phone FROM Suppliers WHERE SupplierId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                s = new Supplier(Convert.ToInt32(reader["SupplierId"]),
                                 reader["Name"].ToString(),
                                 reader["Phone"].ToString());
            }

            reader.Close();
            conn.Close();
            return s;
        }

        // নতুন সাপ্লায়ার যোগ
        public void Add(Supplier supplier)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "INSERT INTO Suppliers (Name, Phone) VALUES (@name, @phone)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", supplier.Name);
            cmd.Parameters.AddWithValue("@phone", supplier.Phone);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // সাপ্লায়ারের তথ্য বদলানো
        public void Update(Supplier supplier)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "UPDATE Suppliers SET Name=@name, Phone=@phone WHERE SupplierId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", supplier.Name);
            cmd.Parameters.AddWithValue("@phone", supplier.Phone);
            cmd.Parameters.AddWithValue("@id", supplier.Id);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // সাপ্লায়ার মুছে ফেলা (তার প্রোডাক্ট থাকলে মোছা যাবে না)
        public void Delete(int id)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string checkSql = "SELECT COUNT(*) FROM Products WHERE SupplierId=@id";
            SqlCommand checkCmd = new SqlCommand(checkSql, conn);
            checkCmd.Parameters.AddWithValue("@id", id);
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count > 0)
            {
                conn.Close();
                throw new InvalidOperationException("Cannot delete: products exist for this supplier.");
            }

            string sql = "DELETE FROM Suppliers WHERE SupplierId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // নাম বা ফোন দিয়ে খোঁজা
        public List<Supplier> Search(string keyword)
        {
            List<Supplier> list = new List<Supplier>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "SELECT SupplierId, Name, Phone FROM Suppliers " +
                         "WHERE Name LIKE @key OR Phone LIKE @key ORDER BY Name";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["SupplierId"]);
                string name = reader["Name"].ToString();
                string phone = reader["Phone"].ToString();
                list.Add(new Supplier(id, name, phone));
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // Method overloading: exactMatch true হলে নাম হুবহু মিলতে হবে
        public List<Supplier> Search(string keyword, bool exactMatch)
        {
            if (exactMatch == false)
            {
                return Search(keyword);
            }

            List<Supplier> list = new List<Supplier>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "SELECT SupplierId, Name, Phone FROM Suppliers WHERE Name = @key";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@key", keyword);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["SupplierId"]);
                string name = reader["Name"].ToString();
                string phone = reader["Phone"].ToString();
                list.Add(new Supplier(id, name, phone));
            }

            reader.Close();
            conn.Close();
            return list;
        }
    }
}