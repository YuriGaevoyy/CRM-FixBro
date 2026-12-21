using System;
using System.Collections.Generic;
using System.IO;
using CRM_FixBro.Models;
using Microsoft.Data.Sqlite;

namespace CRM_FixBro.Database
{
    public static class DatabaseHelper
    {
        private static string _dbPath;

        public static string DbPath
        {
            get
            {
                if (_dbPath != null) return _dbPath;
                var folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "CRM FixBro");
                Directory.CreateDirectory(folder);
                _dbPath = Path.Combine(folder, "fixbro.db");
                return _dbPath;
            }
        }

        private static string ConnectionString => $"Data Source={DbPath}";

        public static void Initialize()
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Login TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        Role TEXT NOT NULL,
                        Fio TEXT,
                        BirthDate TEXT,
                        Phone TEXT,
                        Address TEXT
                    );
                    CREATE TABLE IF NOT EXISTS Services (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Description TEXT,
                        Price REAL NOT NULL,
                        DurationMinutes INTEGER DEFAULT 60,
                        IsActive INTEGER DEFAULT 1
                    );
                    CREATE TABLE IF NOT EXISTS ServiceSlots (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ServiceId INTEGER NOT NULL,
                        SlotDate TEXT NOT NULL,
                        TimeStart TEXT NOT NULL,
                        TimeEnd TEXT NOT NULL,
                        IsAvailable INTEGER DEFAULT 1,
                        FOREIGN KEY (ServiceId) REFERENCES Services(Id)
                    );
                    CREATE TABLE IF NOT EXISTS Employees (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Fio TEXT NOT NULL,
                        Position TEXT,
                        RatePerHour REAL DEFAULT 0,
                        RatePerService REAL DEFAULT 0,
                        Bonus REAL DEFAULT 0,
                        Phone TEXT,
                        Email TEXT,
                        Specialization TEXT,
                        IsActive INTEGER DEFAULT 1
                    );
                    CREATE TABLE IF NOT EXISTS Orders (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ClientId INTEGER NOT NULL,
                        ServiceId INTEGER NOT NULL,
                        EmployeeId INTEGER,
                        Address TEXT,
                        Status TEXT DEFAULT 'Новая',
                        ScheduledDate TEXT,
                        ScheduledTime TEXT,
                        ArrivalTime TEXT,
                        Price REAL,
                        Description TEXT,
                        CreatedAt TEXT,
                        CompletedAt TEXT,
                        FOREIGN KEY (ClientId) REFERENCES Users(Id),
                        FOREIGN KEY (ServiceId) REFERENCES Services(Id),
                        FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
                    );
                    CREATE TABLE IF NOT EXISTS Expenses (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Amount REAL NOT NULL,
                        ExpenseDate TEXT,
                        Category TEXT,
                        Description TEXT
                    );
                    CREATE TABLE IF NOT EXISTS Incomes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Amount REAL NOT NULL,
                        IncomeDate TEXT,
                        OrderId INTEGER,
                        Description TEXT
                    );
                    CREATE TABLE IF NOT EXISTS Notifications (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Title TEXT,
                        Message TEXT,
                        CreatedAt TEXT,
                        IsRead INTEGER DEFAULT 0,
                        FOREIGN KEY (UserId) REFERENCES Users(Id)
                    );
                    CREATE TABLE IF NOT EXISTS Ratings (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        OrderId INTEGER NOT NULL UNIQUE,
                        ClientId INTEGER NOT NULL,
                        Score INTEGER NOT NULL,
                        Comment TEXT,
                        CreatedAt TEXT,
                        FOREIGN KEY (OrderId) REFERENCES Orders(Id),
                        FOREIGN KEY (ClientId) REFERENCES Users(Id)
                    );");

                SeedData(conn);
            }
        }

        private static void SeedData(SqliteConnection conn)
        {
            if (ScalarInt(conn, "SELECT COUNT(*) FROM Users") > 0) return;

            ExecuteNonQuery(conn, @"
                INSERT INTO Users (Login, Password, Role, Fio, BirthDate, Phone, Address) VALUES
                ('admin', '1234', 'admin', 'Администратор', '01.01.1980', '+7 (900) 000-00-01', 'Офис FixBro'),
                ('user', '1234', 'client', 'Иванов И.И.', '15.03.1990', '+7 (900) 111-22-33', 'ул. Ленина, д. 10, кв. 5');

                INSERT INTO Services (Name, Description, Price, DurationMinutes) VALUES
                ('Диагностика ПК', 'Полная диагностика компьютера на дому', 1500, 60),
                ('Установка Windows', 'Установка и настройка ОС Windows', 2500, 120),
                ('Чистка от пыли', 'Чистка системного блока и замена термопасты', 1200, 45),
                ('Удаление вирусов', 'Проверка и удаление вредоносного ПО', 1800, 90),
                ('Настройка Wi-Fi', 'Настройка роутера и сети', 1000, 30);

                INSERT INTO Employees (Fio, Position, RatePerHour, RatePerService, Bonus, Phone, Email, Specialization) VALUES
                ('Петров П.П.', 'Мастер', 500, 800, 5000, '+7 (900) 222-33-44', 'petrov@fixbro.ru', 'Ремонт ПК'),
                ('Сидоров С.С.', 'Старший мастер', 700, 1200, 8000, '+7 (900) 333-44-55', 'sidorov@fixbro.ru', 'Сети и ПО'),
                ('Козлов К.К.', 'Мастер', 500, 800, 3000, '+7 (900) 444-55-66', 'kozlov@fixbro.ru', 'Ноутбуки');

                INSERT INTO ServiceSlots (ServiceId, SlotDate, TimeStart, TimeEnd, IsAvailable) VALUES
                (1, date('now', '+1 day'), '10:00', '11:00', 1),
                (1, date('now', '+1 day'), '14:00', '15:00', 1),
                (2, date('now', '+2 day'), '10:00', '12:00', 1),
                (3, date('now', '+1 day'), '16:00', '17:00', 1),
                (4, date('now', '+3 day'), '11:00', '12:30', 1),
                (5, date('now', '+2 day'), '15:00', '15:30', 1);

                INSERT INTO Orders (ClientId, ServiceId, EmployeeId, Address, Status, ScheduledDate, ScheduledTime, ArrivalTime, Price, Description, CreatedAt) VALUES
                (2, 1, 1, 'ул. Ленина, д. 10, кв. 5', 'Выполнена', date('now', '-5 day'), '10:00', '10:15', 1500, 'Компьютер не включается', datetime('now', '-10 day')),
                (2, 3, 2, 'ул. Ленина, д. 10, кв. 5', 'Одобрена', date('now', '+2 day'), '14:00', '', 1200, 'Сильный перегрев', datetime('now', '-2 day')),
                (2, 2, 1, 'ул. Ленина, д. 10, кв. 5', 'Новая', date('now', '+5 day'), '11:00', '', 2500, 'Переустановка Windows 11', datetime('now', '-1 day'));

                INSERT INTO Expenses (Title, Amount, ExpenseDate, Category, Description) VALUES
                ('Закупка термопасты', 3500, date('now', '-7 day'), 'Материалы', '10 тюбиков термопасты'),
                ('Бензин (выезды)', 4200, date('now', '-3 day'), 'Транспорт', 'Выезды мастеров'),
                ('Реклама ВКонтакте', 5000, date('now', '-14 day'), 'Маркетинг', 'Таргет на месяц');

                INSERT INTO Incomes (Title, Amount, IncomeDate, OrderId, Description) VALUES
                ('Оплата заявки #1', 1500, date('now', '-5 day'), 1, 'Диагностика ПК'),
                ('Оплата заявки #2', 1200, date('now', '-1 day'), 2, 'Частичная предоплата');

                INSERT INTO Notifications (UserId, Title, Message, CreatedAt, IsRead) VALUES
                (2, 'Заявка одобрена', 'Ваша заявка #2 на услугу «Чистка от пыли» одобрена администратором. Мастер приедет 14:00.', datetime('now', '-1 day'), 0),
                (2, 'Новая заявка принята', 'Заявка #3 принята в обработку. Ожидайте подтверждения.', datetime('now', '-12 hours'), 0);

                INSERT INTO Ratings (OrderId, ClientId, Score, Comment, CreatedAt) VALUES
                (1, 2, 5, 'Отличная работа, мастер приехал вовремя!', datetime('now', '-4 day'));");
        }

        private static void ExecuteNonQuery(SqliteConnection conn, string sql, params (string name, object value)[] parameters)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                foreach (var p in parameters)
                {
                    cmd.Parameters.AddWithValue(p.name, p.value ?? DBNull.Value);
                }
                cmd.ExecuteNonQuery();
            }
        }

        private static int ScalarInt(SqliteConnection conn, string sql)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static User Authenticate(string login, string password)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Login, Password, Role, Fio, BirthDate, Phone, Address FROM Users WHERE Login=@l AND Password=@p";
                    cmd.Parameters.AddWithValue("@l", login);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return MapUser(r);
                    }
                }
            }
        }

        public static bool RegisterUser(string login, string password, string fio, string birthDate)
        {
            try
            {
                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    ExecuteNonQuery(conn,
                        "INSERT INTO Users (Login, Password, Role, Fio, BirthDate) VALUES (@l, @p, 'client', @f, @b)",
                        ("@l", login), ("@p", password), ("@f", fio), ("@b", birthDate));
                }
                return true;
            }
            catch { return false; }
        }

        public static bool LoginExists(string login)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                return ScalarInt(conn, $"SELECT COUNT(*) FROM Users WHERE Login='{login.Replace("'", "''")}'") > 0;
            }
        }

        private static User MapUser(SqliteDataReader r) => new User
        {
            Id = r.GetInt32(0),
            Login = r.GetString(1),
            Password = r.GetString(2),
            Role = r.GetString(3),
            Fio = r.IsDBNull(4) ? "" : r.GetString(4),
            BirthDate = r.IsDBNull(5) ? "" : r.GetString(5),
            Phone = r.IsDBNull(6) ? "" : r.GetString(6),
            Address = r.IsDBNull(7) ? "" : r.GetString(7)
        };

        public static List<User> GetAllClients()
        {
            var list = new List<User>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Login, Password, Role, Fio, BirthDate, Phone, Address FROM Users WHERE Role='client'";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapUser(r));
                }
            }
            return list;
        }

        public static List<Service> GetServices(bool activeOnly = false)
        {
            var list = new List<Service>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = activeOnly
                        ? "SELECT Id, Name, Description, Price, DurationMinutes, IsActive FROM Services WHERE IsActive=1"
                        : "SELECT Id, Name, Description, Price, DurationMinutes, IsActive FROM Services";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Service
                            {
                                Id = r.GetInt32(0), Name = r.GetString(1),
                                Description = r.IsDBNull(2) ? "" : r.GetString(2),
                                Price = (decimal)r.GetDouble(3), DurationMinutes = r.GetInt32(4),
                                IsActive = r.GetInt32(5) == 1
                            });
                }
            }
            return list;
        }

        public static void SaveService(Service s)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                if (s.Id == 0)
                    ExecuteNonQuery(conn,
                        "INSERT INTO Services (Name, Description, Price, DurationMinutes, IsActive) VALUES (@n,@d,@p,@dur,@a)",
                        ("@n", s.Name), ("@d", s.Description), ("@p", s.Price), ("@dur", s.DurationMinutes), ("@a", s.IsActive ? 1 : 0));
                else
                    ExecuteNonQuery(conn,
                        "UPDATE Services SET Name=@n, Description=@d, Price=@p, DurationMinutes=@dur, IsActive=@a WHERE Id=@id",
                        ("@n", s.Name), ("@d", s.Description), ("@p", s.Price), ("@dur", s.DurationMinutes), ("@a", s.IsActive ? 1 : 0), ("@id", s.Id));
            }
        }

        public static void DeleteService(int id)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, "DELETE FROM ServiceSlots WHERE ServiceId=@id", ("@id", id));
                ExecuteNonQuery(conn, "DELETE FROM Services WHERE Id=@id", ("@id", id));
            }
        }

        public static List<ServiceSlot> GetServiceSlots(int? serviceId = null)
        {
            var list = new List<ServiceSlot>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT ss.Id, ss.ServiceId, s.Name, ss.SlotDate, ss.TimeStart, ss.TimeEnd, ss.IsAvailable, s.Price
                        FROM ServiceSlots ss JOIN Services s ON ss.ServiceId=s.Id" +
                        (serviceId.HasValue ? " WHERE ss.ServiceId=@sid" : "") + " ORDER BY ss.SlotDate, ss.TimeStart";
                    if (serviceId.HasValue) cmd.Parameters.AddWithValue("@sid", serviceId.Value);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new ServiceSlot
                            {
                                Id = r.GetInt32(0), ServiceId = r.GetInt32(1), ServiceName = r.GetString(2),
                                SlotDate = r.GetString(3), TimeStart = r.GetString(4), TimeEnd = r.GetString(5),
                                IsAvailable = r.GetInt32(6) == 1, Price = (decimal)r.GetDouble(7)
                            });
                }
            }
            return list;
        }

        public static void SaveServiceSlot(ServiceSlot slot)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                if (slot.Id == 0)
                    ExecuteNonQuery(conn,
                        "INSERT INTO ServiceSlots (ServiceId, SlotDate, TimeStart, TimeEnd, IsAvailable) VALUES (@s,@d,@ts,@te,@a)",
                        ("@s", slot.ServiceId), ("@d", slot.SlotDate), ("@ts", slot.TimeStart), ("@te", slot.TimeEnd), ("@a", slot.IsAvailable ? 1 : 0));
                else
                    ExecuteNonQuery(conn,
                        "UPDATE ServiceSlots SET ServiceId=@s, SlotDate=@d, TimeStart=@ts, TimeEnd=@te, IsAvailable=@a WHERE Id=@id",
                        ("@s", slot.ServiceId), ("@d", slot.SlotDate), ("@ts", slot.TimeStart), ("@te", slot.TimeEnd), ("@a", slot.IsAvailable ? 1 : 0), ("@id", slot.Id));
            }
        }

        public static void DeleteServiceSlot(int id)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, "DELETE FROM ServiceSlots WHERE Id=@id", ("@id", id));
            }
        }

        public static List<Employee> GetEmployees()
        {
            var list = new List<Employee>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Fio, Position, RatePerHour, RatePerService, Bonus, Phone, Email, Specialization, IsActive FROM Employees";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Employee
                            {
                                Id = r.GetInt32(0), Fio = r.GetString(1),
                                Position = r.IsDBNull(2) ? "" : r.GetString(2),
                                RatePerHour = (decimal)r.GetDouble(3), RatePerService = (decimal)r.GetDouble(4),
                                Bonus = (decimal)r.GetDouble(5), Phone = r.IsDBNull(6) ? "" : r.GetString(6),
                                Email = r.IsDBNull(7) ? "" : r.GetString(7),
                                Specialization = r.IsDBNull(8) ? "" : r.GetString(8),
                                IsActive = r.GetInt32(9) == 1
                            });
                }
            }
            return list;
        }

        public static void SaveEmployee(Employee e)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                if (e.Id == 0)
                    ExecuteNonQuery(conn,
                        "INSERT INTO Employees (Fio, Position, RatePerHour, RatePerService, Bonus, Phone, Email, Specialization, IsActive) VALUES (@f,@p,@rh,@rs,@b,@ph,@em,@sp,@a)",
                        ("@f", e.Fio), ("@p", e.Position), ("@rh", e.RatePerHour), ("@rs", e.RatePerService),
                        ("@b", e.Bonus), ("@ph", e.Phone), ("@em", e.Email), ("@sp", e.Specialization), ("@a", e.IsActive ? 1 : 0));
                else
                    ExecuteNonQuery(conn,
                        "UPDATE Employees SET Fio=@f, Position=@p, RatePerHour=@rh, RatePerService=@rs, Bonus=@b, Phone=@ph, Email=@em, Specialization=@sp, IsActive=@a WHERE Id=@id",
                        ("@f", e.Fio), ("@p", e.Position), ("@rh", e.RatePerHour), ("@rs", e.RatePerService),
                        ("@b", e.Bonus), ("@ph", e.Phone), ("@em", e.Email), ("@sp", e.Specialization), ("@a", e.IsActive ? 1 : 0), ("@id", e.Id));
            }
        }

        public static void DeleteEmployee(int id)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, "DELETE FROM Employees WHERE Id=@id", ("@id", id));
            }
        }

        public static List<Order> GetOrders(int? clientId = null)
        {
            var list = new List<Order>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT o.Id, o.ClientId, u.Fio, o.ServiceId, s.Name, o.EmployeeId, COALESCE(e.Fio,''),
                        o.Address, o.Status, o.ScheduledDate, o.ScheduledTime, o.ArrivalTime, o.Price, o.Description, o.CreatedAt, o.CompletedAt
                        FROM Orders o
                        JOIN Users u ON o.ClientId=u.Id
                        JOIN Services s ON o.ServiceId=s.Id
                        LEFT JOIN Employees e ON o.EmployeeId=e.Id" +
                        (clientId.HasValue ? " WHERE o.ClientId=@cid" : "") + " ORDER BY o.Id DESC";
                    if (clientId.HasValue) cmd.Parameters.AddWithValue("@cid", clientId.Value);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(MapOrder(r));
                }
            }
            return list;
        }

        private static Order MapOrder(SqliteDataReader r) => new Order
        {
            Id = r.GetInt32(0), ClientId = r.GetInt32(1), ClientFio = r.GetString(2),
            ServiceId = r.GetInt32(3), ServiceName = r.GetString(4),
            EmployeeId = r.IsDBNull(5) ? (int?)null : r.GetInt32(5),
            EmployeeFio = r.IsDBNull(6) ? "" : r.GetString(6),
            Address = r.IsDBNull(7) ? "" : r.GetString(7), Status = r.IsDBNull(8) ? "" : r.GetString(8),
            ScheduledDate = r.IsDBNull(9) ? "" : r.GetString(9), ScheduledTime = r.IsDBNull(10) ? "" : r.GetString(10),
            ArrivalTime = r.IsDBNull(11) ? "" : r.GetString(11), Price = r.IsDBNull(12) ? 0 : (decimal)r.GetDouble(12),
            Description = r.IsDBNull(13) ? "" : r.GetString(13), CreatedAt = r.IsDBNull(14) ? "" : r.GetString(14),
            CompletedAt = r.IsDBNull(15) ? "" : r.GetString(15)
        };

        public static void SaveOrder(Order o)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                if (o.Id == 0)
                {
                    ExecuteNonQuery(conn,
                        @"INSERT INTO Orders (ClientId, ServiceId, EmployeeId, Address, Status, ScheduledDate, ScheduledTime, ArrivalTime, Price, Description, CreatedAt)
                          VALUES (@ci,@si,@ei,@a,@st,@sd,@stt,@at,@p,@d,@ca)",
                        ("@ci", o.ClientId), ("@si", o.ServiceId), ("@ei", (object)o.EmployeeId ?? DBNull.Value),
                        ("@a", o.Address), ("@st", o.Status), ("@sd", o.ScheduledDate), ("@stt", o.ScheduledTime),
                        ("@at", o.ArrivalTime), ("@p", o.Price), ("@d", o.Description), ("@ca", DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
                }
                else
                {
                    if (o.Status == "Выполнена" && string.IsNullOrEmpty(o.CompletedAt))
                        o.CompletedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                    ExecuteNonQuery(conn,
                        @"UPDATE Orders SET ClientId=@ci, ServiceId=@si, EmployeeId=@ei, Address=@a, Status=@st,
                          ScheduledDate=@sd, ScheduledTime=@stt, ArrivalTime=@at, Price=@p, Description=@d, CompletedAt=@comp WHERE Id=@id",
                        ("@ci", o.ClientId), ("@si", o.ServiceId), ("@ei", (object)o.EmployeeId ?? DBNull.Value),
                        ("@a", o.Address), ("@st", o.Status), ("@sd", o.ScheduledDate), ("@stt", o.ScheduledTime),
                        ("@at", o.ArrivalTime), ("@p", o.Price), ("@d", o.Description), ("@comp", o.CompletedAt), ("@id", o.Id));
                }
            }
        }

        public static void DeleteOrder(int id)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, "DELETE FROM Ratings WHERE OrderId=@id", ("@id", id));
                ExecuteNonQuery(conn, "DELETE FROM Orders WHERE Id=@id", ("@id", id));
            }
        }

        public static void AddNotification(int userId, string title, string message)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn,
                    "INSERT INTO Notifications (UserId, Title, Message, CreatedAt, IsRead) VALUES (@u,@t,@m,@c,0)",
                    ("@u", userId), ("@t", title), ("@m", message), ("@c", DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
            }
        }

        public static List<Notification> GetNotifications(int userId)
        {
            var list = new List<Notification>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, UserId, Title, Message, CreatedAt, IsRead FROM Notifications WHERE UserId=@u ORDER BY Id DESC";
                    cmd.Parameters.AddWithValue("@u", userId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Notification
                            {
                                Id = r.GetInt32(0), UserId = r.GetInt32(1), Title = r.GetString(2),
                                Message = r.IsDBNull(3) ? "" : r.GetString(3), CreatedAt = r.GetString(4),
                                IsRead = r.GetInt32(5) == 1
                            });
                }
            }
            return list;
        }

        public static void MarkNotificationRead(int id)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, "UPDATE Notifications SET IsRead=1 WHERE Id=@id", ("@id", id));
            }
        }

        public static List<Expense> GetExpenses()
        {
            var list = new List<Expense>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Title, Amount, ExpenseDate, Category, Description FROM Expenses ORDER BY Id DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Expense
                            {
                                Id = r.GetInt32(0), Title = r.GetString(1), Amount = (decimal)r.GetDouble(2),
                                ExpenseDate = r.IsDBNull(3) ? "" : r.GetString(3),
                                Category = r.IsDBNull(4) ? "" : r.GetString(4),
                                Description = r.IsDBNull(5) ? "" : r.GetString(5)
                            });
                }
            }
            return list;
        }

        public static void SaveExpense(Expense e)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                if (e.Id == 0)
                    ExecuteNonQuery(conn, "INSERT INTO Expenses (Title, Amount, ExpenseDate, Category, Description) VALUES (@t,@a,@d,@c,@ds)",
                        ("@t", e.Title), ("@a", e.Amount), ("@d", e.ExpenseDate), ("@c", e.Category), ("@ds", e.Description));
                else
                    ExecuteNonQuery(conn, "UPDATE Expenses SET Title=@t, Amount=@a, ExpenseDate=@d, Category=@c, Description=@ds WHERE Id=@id",
                        ("@t", e.Title), ("@a", e.Amount), ("@d", e.ExpenseDate), ("@c", e.Category), ("@ds", e.Description), ("@id", e.Id));
            }
        }

        public static void DeleteExpense(int id)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, "DELETE FROM Expenses WHERE Id=@id", ("@id", id));
            }
        }

        public static List<Income> GetIncomes()
        {
            var list = new List<Income>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Title, Amount, IncomeDate, OrderId, Description FROM Incomes ORDER BY Id DESC";
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Income
                            {
                                Id = r.GetInt32(0), Title = r.GetString(1), Amount = (decimal)r.GetDouble(2),
                                IncomeDate = r.IsDBNull(3) ? "" : r.GetString(3),
                                OrderId = r.IsDBNull(4) ? (int?)null : r.GetInt32(4),
                                Description = r.IsDBNull(5) ? "" : r.GetString(5)
                            });
                }
            }
            return list;
        }

        public static void SaveIncome(Income i)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                if (i.Id == 0)
                    ExecuteNonQuery(conn, "INSERT INTO Incomes (Title, Amount, IncomeDate, OrderId, Description) VALUES (@t,@a,@d,@o,@ds)",
                        ("@t", i.Title), ("@a", i.Amount), ("@d", i.IncomeDate), ("@o", (object)i.OrderId ?? DBNull.Value), ("@ds", i.Description));
                else
                    ExecuteNonQuery(conn, "UPDATE Incomes SET Title=@t, Amount=@a, IncomeDate=@d, OrderId=@o, Description=@ds WHERE Id=@id",
                        ("@t", i.Title), ("@a", i.Amount), ("@d", i.IncomeDate), ("@o", (object)i.OrderId ?? DBNull.Value), ("@ds", i.Description), ("@id", i.Id));
            }
        }

        public static void DeleteIncome(int id)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn, "DELETE FROM Incomes WHERE Id=@id", ("@id", id));
            }
        }

        public static List<Rating> GetRatings(int? clientId = null)
        {
            var list = new List<Rating>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT r.Id, r.OrderId, r.ClientId, r.Score, r.Comment, r.CreatedAt, s.Name, o.ScheduledDate
                        FROM Ratings r JOIN Orders o ON r.OrderId=o.Id JOIN Services s ON o.ServiceId=s.Id" +
                        (clientId.HasValue ? " WHERE r.ClientId=@c" : "") + " ORDER BY r.Id DESC";
                    if (clientId.HasValue) cmd.Parameters.AddWithValue("@c", clientId.Value);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Rating
                            {
                                Id = r.GetInt32(0), OrderId = r.GetInt32(1), ClientId = r.GetInt32(2),
                                Score = r.GetInt32(3), Comment = r.IsDBNull(4) ? "" : r.GetString(4),
                                CreatedAt = r.GetString(5), ServiceName = r.GetString(6), OrderDate = r.GetString(7)
                            });
                }
            }
            return list;
        }

        public static List<Order> GetCompletedOrdersWithoutRating(int clientId)
        {
            var list = new List<Order>();
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT o.Id, o.ClientId, u.Fio, o.ServiceId, s.Name, o.EmployeeId, COALESCE(e.Fio,''),
                        o.Address, o.Status, o.ScheduledDate, o.ScheduledTime, o.ArrivalTime, o.Price, o.Description, o.CreatedAt, o.CompletedAt
                        FROM Orders o JOIN Users u ON o.ClientId=u.Id JOIN Services s ON o.ServiceId=s.Id
                        LEFT JOIN Employees e ON o.EmployeeId=e.Id
                        LEFT JOIN Ratings r ON r.OrderId=o.Id
                        WHERE o.ClientId=@c AND o.Status='Выполнена' AND r.Id IS NULL";
                    cmd.Parameters.AddWithValue("@c", clientId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapOrder(r));
                }
            }
            return list;
        }

        public static void SaveRating(Rating rating)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                ExecuteNonQuery(conn,
                    "INSERT OR REPLACE INTO Ratings (OrderId, ClientId, Score, Comment, CreatedAt) VALUES (@o,@c,@s,@cm,@ca)",
                    ("@o", rating.OrderId), ("@c", rating.ClientId), ("@s", rating.Score),
                    ("@cm", rating.Comment), ("@ca", DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
            }
        }

        public static decimal GetTotalIncome() => SumColumn("Incomes", "Amount");
        public static decimal GetTotalExpenses() => SumColumn("Expenses", "Amount");

        private static decimal SumColumn(string table, string column)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"SELECT COALESCE(SUM({column}),0) FROM {table}";
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        public static int CountOrders(string status = null)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = status == null
                        ? "SELECT COUNT(*) FROM Orders"
                        : "SELECT COUNT(*) FROM Orders WHERE Status=@s";
                    if (status != null) cmd.Parameters.AddWithValue("@s", status);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static int CountClients()
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                return ScalarInt(conn, "SELECT COUNT(*) FROM Users WHERE Role='client'");
            }
        }

        public static int CountEmployees() => CountTable("Employees");
        public static int CountServices() => CountTable("Services");

        private static int CountTable(string table)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                return ScalarInt(conn, $"SELECT COUNT(*) FROM {table}");
            }
        }
    }
}
