using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace GadgetStock
{
    public class UserRepository : IRepository<User>, IAuthService
    {
        public User Login(string username, string password)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "SELECT UserId, Username, Password FROM Users WHERE Username=@u AND Password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                        return new User(Convert.ToInt32(r["UserId"]),
                                        r["Username"].ToString(),
                                        r["Password"].ToString());
                }
            }
            return null;
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT UserId, Username, Password FROM Users", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(new User(Convert.ToInt32(r["UserId"]),
                                          r["Username"].ToString(),
                                          r["Password"].ToString()));
                }
            }
            return list;
        }

        public User GetById(int id)
        {
            foreach (var u in GetAll())
                if (u.Id == id) return u;
            return null;
        }

        public void Add(User user)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("INSERT INTO Users (Username, Password) VALUES (@u, @p)", conn);
                cmd.Parameters.AddWithValue("@u", user.Username);
                cmd.Parameters.AddWithValue("@p", user.Password);
                cmd.ExecuteNonQuery();
            }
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