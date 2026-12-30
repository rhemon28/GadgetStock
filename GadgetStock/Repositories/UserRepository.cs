using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GadgetStock
{
   
    public class UserRepository : IUserRepository, IAuthService
    {
        private string selectSql =
            "SELECT UserId, FullName, Username, Password, Email, Phone, DOB, Gender, Address, Role, ExtraInfo " +
            "FROM Users ";

       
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

        
        public User[] GetAll()
        {
            SqlConnection conn = Db.GetConnection();
            conn.Open();

           
            SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
            int total = Convert.ToInt32(countCmd.ExecuteScalar());

            
            User[] users = new User[total];

            
            string sql = selectSql + "ORDER BY UserId";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            int i = 0;
            while (reader.Read())
            {
                users[i] = MakeUser(reader);
                i = i + 1;
            }

            reader.Close();
            conn.Close();
            return users;
        }

       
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
            cmd.Parameters.AddWithValue("@role", user.GetRole());   
            cmd.Parameters.AddWithValue("@extraInfo", user.ExtraInfo);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

    
        public void Update(User user)
        {
            throw new NotSupportedException("User update is not supported.");
        }

       
        public void Delete(int id)
        {
            throw new NotSupportedException("User delete is not supported.");
        }
    }
}