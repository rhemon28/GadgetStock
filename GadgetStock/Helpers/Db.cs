using System.Data.SqlClient;

namespace GadgetStock
{
    // static ক্লাস: new করতে হয় না, সরাসরি Db.GetConnection() ডাকা যায়
    public static class Db
    {
        // নিজের PC-র server name এখানে দাও (ডেমোর দিন অন্য পিসিতে বদলাতে হবে)
        private static string connString =
            @"Data Source=DESKTOP-ORGR73L\SQLEXPRESS;Initial Catalog=GadgetStockDB;Integrated Security=True;";

        // নতুন connection বানিয়ে দেয় (খোলা বা বন্ধ করা যে ডাকছে তার কাজ)
        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(connString);
            return conn;
        }
    }
}