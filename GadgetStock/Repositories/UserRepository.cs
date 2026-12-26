using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GadgetStock
{
    // একই ক্লাস দুটো interface মানছে: IUserRepository ও IAuthService
    public class UserRepository : IUserRepository, IAuthService
    {
        private string selectSql =
            "SELECT UserId, FullName, Username, Password, Email, Phone, DOB, Gender, Address, Role, ExtraInfo " +
            "FROM Users ";

        // database-এর এক সারি থেকে সঠিক রোলের User object বানানো
        private User MakeUser(SqlDataReader reader)
        {
            string role = reader["Role"].ToString();
            int id = Convert.ToInt32(reader["UserId"]);
            string fullName = reader["FullName"].ToString();
            string username = reader["Username"].ToString();
            string password = reader["Password"].ToString();
            string email = reader["Email"].ToString();
            string phone = reader["Phone"].ToString();
            DateTime dob = Convert.ToDateTime(reader["DOB"]);
            string gender = reader["Gender"].ToString();
            string address = reader["Address"].ToString();
            string extraInfo = reader["ExtraInfo"].ToString();

            User user = UserFactory.Create(role, id, fullName, username, password,
                                           email, phone, dob, gender, address, extraInfo);
            return user;
        }

        // IAuthService-এর মেথড: username আর password মিললে User ফেরত, না মিললে null
        public User Login(string username, string password)
        {
            User user = null;

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "WHERE Username=@username AND Password=@password";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                user = MakeUser(reader);
            }

            reader.Close();
            conn.Close();
            return user;
        }

        // সব ইউজার আনা
        public List<User> GetAll()
        {
            List<User> list = new List<User>();

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "ORDER BY UserId";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(MakeUser(reader));
            }

            reader.Close();
            conn.Close();
            return list;
        }

        // id দিয়ে একজন ইউজার আনা (না পেলে null)
        public User GetById(int id)
        {
            User user = null;

            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = selectSql + "WHERE UserId=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                user = MakeUser(reader);
            }

            reader.Close();
            conn.Close();
            return user;
        }

        // নতুন ইউজার সেভ করা
        public void Add(User user)
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

            string sql = "INSERT INTO Users (FullName, Username, Email, Phone, Password, DOB, Gender, Address, Role, ExtraInfo) " +
                         "VALUES (@fullName, @username, @email, @phone, @password, @dob, @gender, @address, @role, @extraInfo)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fullName", user.FullName);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@phone", user.Phone);
            cmd.Parameters.AddWithValue("@password", user.Password);
            cmd.Parameters.AddWithValue("@dob", user.DOB.Date);
            cmd.Parameters.AddWithValue("@gender", user.Gender);
            cmd.Parameters.AddWithValue("@address", user.Address);
            cmd.Parameters.AddWithValue("@role", user.GetRole());   // রোলের নাম সাবক্লাস নিজে বলে দেয় (polymorphism)
            cmd.Parameters.AddWithValue("@extraInfo", user.ExtraInfo);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // ইউজার বদলানো যায় না (এখনো বানানো হয়নি)
        public void Update(User user)
        {
            throw new NotSupportedException("User update is not supported.");
        }

        // ইউজার মোছা যায় না (এখনো বানানো হয়নি)
        public void Delete(int id)
        {
            throw new NotSupportedException("User delete is not supported.");
        }
    }
}