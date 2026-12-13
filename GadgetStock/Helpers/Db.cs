using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace GadgetStock
{
    // Static class + static constructor
    public static class Db
    {
        private static readonly string dbPath;

        static Db()
        {
            dbPath = Path.Combine(Application.StartupPath, "gadgetstock.db");
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection("Data Source=" + dbPath + ";Version=3;");
        }
    }
}