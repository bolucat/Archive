using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Box.Installer
{
    public sealed class LegacyData : IDisposable
    {
        [DllImport("winsqlite3.dll")]
        private static extern int sqlite3_open_v2(byte[] filename, out IntPtr db, int flags, IntPtr vfs);

        [DllImport("winsqlite3.dll")]
        private static extern int sqlite3_busy_timeout(IntPtr db, int milliseconds);

        [DllImport("winsqlite3.dll")]
        private static extern int sqlite3_prepare_v2(IntPtr db, byte[] sql, int length, out IntPtr statement, IntPtr tail);

        [DllImport("winsqlite3.dll")]
        private static extern int sqlite3_step(IntPtr statement);

        [DllImport("winsqlite3.dll")]
        private static extern int sqlite3_finalize(IntPtr statement);

        [DllImport("winsqlite3.dll")]
        private static extern int sqlite3_close(IntPtr db);

        [DllImport("winsqlite3.dll")]
        private static extern IntPtr sqlite3_backup_init(IntPtr dest, byte[] destName, IntPtr source, byte[] sourceName);

        [DllImport("winsqlite3.dll")]
        private static extern int sqlite3_backup_step(IntPtr backup, int pages);

        [DllImport("winsqlite3.dll")]
        private static extern int sqlite3_backup_finish(IntPtr backup);

        private IntPtr db;

        private LegacyData(string path, int flags)
        {
            if (sqlite3_open_v2(Encoding.UTF8.GetBytes(path + "\0"), out db, flags, IntPtr.Zero) != 0)
            {
                Dispose();
                throw new InvalidOperationException();
            }
            sqlite3_busy_timeout(db, 2000);
        }

        public void Dispose()
        {
            if (db != IntPtr.Zero) sqlite3_close(db);
            db = IntPtr.Zero;
        }

        public static void Copy(string source, string destination)
        {
            using (var src = new LegacyData(source, 1))
            using (var dst = new LegacyData(destination, 6))
            {
                var main = Encoding.ASCII.GetBytes("main\0");
                var copy = sqlite3_backup_init(dst.db, main, src.db, main);
                if (copy == IntPtr.Zero) throw new InvalidOperationException();
                int result = sqlite3_backup_step(copy, -1);
                if (sqlite3_backup_finish(copy) != 0 || result != 101) throw new InvalidOperationException();
            }
        }

        private bool Query(string query)
        {
            IntPtr statement = IntPtr.Zero;
            try
            {
                byte[] sql = Encoding.UTF8.GetBytes(query);
                if (sqlite3_prepare_v2(db, sql, sql.Length, out statement, IntPtr.Zero) != 0)
                    throw new InvalidOperationException();
                switch (sqlite3_step(statement))
                {
                    case 100: return true;
                    case 101: return false;
                    default: throw new InvalidOperationException();
                }
            }
            finally
            {
                if (statement != IntPtr.Zero) sqlite3_finalize(statement);
            }
        }

        public static int Check(string path, string backup)
        {
            using (var data = new LegacyData(path, 1))
            {
                if (!String.IsNullOrEmpty(backup))
                {
                    data.Query("ATTACH DATABASE '" + backup.Replace("'", "''") + "' AS original");
                    data.Query("BEGIN");
                    if (data.Query(@"
                        SELECT 1 WHERE (SELECT count(*) FROM main.profiles) < (SELECT count(*) FROM original.profiles)
                            OR (SELECT count(*) FROM main.remote_servers) < (SELECT count(*) FROM original.remote_servers)
                        UNION ALL
                        SELECT 1 FROM original.profiles o LEFT JOIN main.profiles n ON n.id = o.id
                        WHERE n.id IS NULL OR (length(o.remote_url) > 0 AND coalesce(length(trim(n.remote_url)), 0) = 0)
                        UNION ALL
                        SELECT 1 FROM original.remote_servers o LEFT JOIN main.remote_servers n ON n.id = o.id
                        WHERE n.id IS NULL OR (length(o.url) > 0 AND coalesce(length(trim(n.url)), 0) = 0)
                            OR n.secret IS NULL OR (o.secret NOT GLOB 'safe-storage:*' AND n.secret != o.secret)
                        UNION ALL
                        SELECT 1 FROM original.preferences o LEFT JOIN main.preferences n ON n.name = o.name
                        WHERE o.name = 'github_token' AND CAST(o.data AS TEXT) GLOB '""safe-storage:*'
                            AND (n.name IS NULL OR CAST(n.data AS TEXT) NOT GLOB '""?*""')
                        LIMIT 1"))
                        return 4;
                }
                return data.Query(@"
                    SELECT 1 FROM main.profiles WHERE remote_url GLOB 'safe-storage:*'
                    UNION ALL
                    SELECT 1 FROM main.remote_servers WHERE url GLOB 'safe-storage:*' OR secret GLOB 'safe-storage:*'
                    UNION ALL
                    SELECT 1 FROM main.preferences WHERE name = 'github_token' AND CAST(data AS TEXT) GLOB '""safe-storage:*'
                    LIMIT 1") ? 1 : 0;
            }
        }
    }
}
