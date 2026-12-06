using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace GadgetStock
{
    public static class Db
    {
        private static string dbPath = Path.Combine(Application.StartupPath, "gadgetstock.db");

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection("Data Source=" + dbPath + ";Version=3;");
        }
    }
}