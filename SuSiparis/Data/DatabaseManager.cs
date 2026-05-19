using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using SuSiparis.Models;

namespace SuSiparis.Data
{
    public class DatabaseManager
    {
        private static readonly string DbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "susiparis.db");

        private static string ConnectionString =>
            $"Data Source={DbPath};Version=3;";

        // ─── Init ────────────────────────────────────────────────────────────
        public static void Initialize()
        {
            if (!File.Exists(DbPath))
                SQLiteConnection.CreateFile(DbPath);

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();

                string createCustomers = @"
                    CREATE TABLE IF NOT EXISTS Customers (
                        Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Phone    TEXT NOT NULL UNIQUE,
                        Address  TEXT,
                        Note     TEXT
                    );";

                string createOrders = @"
                    CREATE TABLE IF NOT EXISTS Orders (
                        Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                        CustomerId INTEGER NOT NULL,
                        Quantity   INTEGER NOT NULL,
                        OrderDate  TEXT    NOT NULL,
                        FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
                    );";

                using (var cmd = new SQLiteCommand(createCustomers, conn))
                    cmd.ExecuteNonQuery();

                using (var cmd = new SQLiteCommand(createOrders, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        // ─── Customers ───────────────────────────────────────────────────────
        public static Customer GetCustomerByPhone(string phone)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Customers WHERE Phone = @phone LIMIT 1;";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@phone", phone);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapCustomer(reader);
                    }
                }
            }
            return null;
        }

        public static int SaveCustomer(Customer c)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Customers (FullName, Phone, Address, Note)
                    VALUES (@name, @phone, @address, @note);
                    SELECT last_insert_rowid();";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name",    c.FullName ?? "");
                    cmd.Parameters.AddWithValue("@phone",   c.Phone    ?? "");
                    cmd.Parameters.AddWithValue("@address", c.Address  ?? "");
                    cmd.Parameters.AddWithValue("@note",    c.Note     ?? "");
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateCustomer(Customer c)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    UPDATE Customers
                    SET FullName=@name, Address=@address, Note=@note
                    WHERE Id=@id;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name",    c.FullName ?? "");
                    cmd.Parameters.AddWithValue("@address", c.Address  ?? "");
                    cmd.Parameters.AddWithValue("@note",    c.Note     ?? "");
                    cmd.Parameters.AddWithValue("@id",      c.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Customer> GetAllCustomers()
        {
            var list = new List<Customer>();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Customers ORDER BY FullName;";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapCustomer(reader));
                }
            }
            return list;
        }

        // ─── Orders ──────────────────────────────────────────────────────────
        public static void SaveOrder(Order o)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Orders (CustomerId, Quantity, OrderDate)
                    VALUES (@cid, @qty, @date);";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid",  o.CustomerId);
                    cmd.Parameters.AddWithValue("@qty",  o.Quantity);
                    cmd.Parameters.AddWithValue("@date", o.OrderDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static Order GetLastOrder(int customerId)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT o.*, c.FullName
                    FROM Orders o
                    JOIN Customers c ON c.Id = o.CustomerId
                    WHERE o.CustomerId = @cid
                    ORDER BY o.OrderDate DESC
                    LIMIT 1;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapOrder(reader);
                    }
                }
            }
            return null;
        }

        public static List<Order> GetOrdersByCustomer(int customerId)
        {
            var list = new List<Order>();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT o.*, c.FullName
                    FROM Orders o
                    JOIN Customers c ON c.Id = o.CustomerId
                    WHERE o.CustomerId = @cid
                    ORDER BY o.OrderDate DESC;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", customerId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapOrder(reader));
                    }
                }
            }
            return list;
        }

        public static List<Order> GetAllOrders()
        {
            var list = new List<Order>();
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT o.*, c.FullName
                    FROM Orders o
                    JOIN Customers c ON c.Id = o.CustomerId
                    ORDER BY o.OrderDate DESC;";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapOrder(reader));
                }
            }
            return list;
        }

        // ─── Helpers ─────────────────────────────────────────────────────────
        private static Customer MapCustomer(IDataReader r)
        {
            return new Customer
            {
                Id       = Convert.ToInt32(r["Id"]),
                FullName = r["FullName"].ToString(),
                Phone    = r["Phone"].ToString(),
                Address  = r["Address"].ToString(),
                Note     = r["Note"].ToString()
            };
        }

        private static Order MapOrder(IDataReader r)
        {
            return new Order
            {
                Id           = Convert.ToInt32(r["Id"]),
                CustomerId   = Convert.ToInt32(r["CustomerId"]),
                Quantity     = Convert.ToInt32(r["Quantity"]),
                OrderDate    = DateTime.Parse(r["OrderDate"].ToString()),
                CustomerName = r["FullName"].ToString()
            };
        }
    }
}
