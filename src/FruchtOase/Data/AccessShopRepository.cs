using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using FruchtOase.Models;

namespace FruchtOase.Data
{
    /// <summary>Thrown when a product name is already taken.</summary>
    public sealed class DuplicateProductException : Exception
    {
        public DuplicateProductException(string productName)
            : base(string.Format(CultureInfo.CurrentCulture, "Ein Artikel mit dem Namen „{0}“ existiert bereits.", productName))
        {
        }
    }

    /// <summary>
    /// Stores data in a Microsoft Access (.accdb) file through the ACE OLE DB provider.
    /// Every query is parameterized and every connection is closed right after use.
    /// </summary>
    public sealed class AccessShopRepository : IShopRepository
    {
        public const string ProviderName = "Microsoft.ACE.OLEDB.12.0";

        private const int AppStateId = 1;

        private readonly string _databasePath;
        private readonly string _connectionString;

        public AccessShopRepository(string databasePath)
        {
            if (string.IsNullOrWhiteSpace(databasePath))
            {
                throw new ArgumentException("A database path is required.", "databasePath");
            }

            _databasePath = databasePath;
            var builder = new OleDbConnectionStringBuilder
            {
                Provider = ProviderName,
                DataSource = databasePath,
            };
            _connectionString = builder.ConnectionString;
        }

        public string DatabasePath
        {
            get { return _databasePath; }
        }

        /// <summary>
        /// Creates the database file, its tables and a few sample products
        /// if the file does not exist yet.
        /// </summary>
        public void EnsureCreated()
        {
            if (File.Exists(_databasePath))
            {
                return;
            }

            string directory = Path.GetDirectoryName(_databasePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            CreateEmptyDatabaseFile();
            try
            {
                CreateSchemaAndSampleData();
            }
            catch
            {
                // Don't leave a half-initialized database behind.
                TryDeleteFile(_databasePath);
                throw;
            }
        }

        public IList<Product> GetProducts()
        {
            var products = new List<Product>();
            using (var connection = OpenConnection())
            using (var command = CreateCommand(connection, "SELECT Id, ProductName, PricePerKg FROM Products ORDER BY ProductName"))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    products.Add(new Product(
                        Convert.ToInt32(reader["Id"], CultureInfo.InvariantCulture),
                        Convert.ToString(reader["ProductName"], CultureInfo.InvariantCulture),
                        Convert.ToDecimal(reader["PricePerKg"], CultureInfo.InvariantCulture)));
                }
            }

            return products;
        }

        public void AddProduct(string name, decimal pricePerKg)
        {
            name = ValidateProduct(name, pricePerKg);
            using (var connection = OpenConnection())
            {
                EnsureNameIsFree(connection, name, excludeId: null);
                using (var command = CreateCommand(connection, "INSERT INTO Products (ProductName, PricePerKg) VALUES (?, ?)"))
                {
                    AddParameter(command, OleDbType.VarWChar, name);
                    AddParameter(command, OleDbType.Currency, pricePerKg);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProduct(int id, string name, decimal pricePerKg)
        {
            name = ValidateProduct(name, pricePerKg);
            using (var connection = OpenConnection())
            {
                EnsureNameIsFree(connection, name, excludeId: id);
                using (var command = CreateCommand(connection, "UPDATE Products SET ProductName = ?, PricePerKg = ? WHERE Id = ?"))
                {
                    AddParameter(command, OleDbType.VarWChar, name);
                    AddParameter(command, OleDbType.Currency, pricePerKg);
                    AddParameter(command, OleDbType.Integer, id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProduct(int id)
        {
            using (var connection = OpenConnection())
            using (var command = CreateCommand(connection, "DELETE FROM Products WHERE Id = ?"))
            {
                AddParameter(command, OleDbType.Integer, id);
                command.ExecuteNonQuery();
            }
        }

        public int GetNextInvoiceNumber()
        {
            using (var connection = OpenConnection())
            using (var command = CreateCommand(connection, "SELECT NextInvoiceNumber FROM AppState WHERE Id = ?"))
            {
                AddParameter(command, OleDbType.Integer, AppStateId);
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value
                    ? 1
                    : Convert.ToInt32(result, CultureInfo.InvariantCulture);
            }
        }

        public void SetNextInvoiceNumber(int number)
        {
            if (number < 1)
            {
                throw new ArgumentOutOfRangeException("number", "Invoice numbers start at 1.");
            }

            using (var connection = OpenConnection())
            using (var command = CreateCommand(connection, "UPDATE AppState SET NextInvoiceNumber = ? WHERE Id = ?"))
            {
                AddParameter(command, OleDbType.Integer, number);
                AddParameter(command, OleDbType.Integer, AppStateId);
                command.ExecuteNonQuery();
            }
        }

        private static string ValidateProduct(string name, decimal pricePerKg)
        {
            name = (name ?? string.Empty).Trim();
            if (name.Length == 0)
            {
                throw new ArgumentException("A product name is required.", "name");
            }

            if (pricePerKg < 0m)
            {
                throw new ArgumentOutOfRangeException("pricePerKg", "The price must not be negative.");
            }

            return name;
        }

        private static void EnsureNameIsFree(OleDbConnection connection, string name, int? excludeId)
        {
            // Access compares text case-insensitively, so "tomaten" and "Tomaten" count as the same product.
            using (var command = CreateCommand(connection, "SELECT COUNT(*) FROM Products WHERE ProductName = ? AND Id <> ?"))
            {
                AddParameter(command, OleDbType.VarWChar, name);
                AddParameter(command, OleDbType.Integer, excludeId ?? -1);
                if (Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) > 0)
                {
                    throw new DuplicateProductException(name);
                }
            }
        }

        private void CreateEmptyDatabaseFile()
        {
            // ADOX ships with Windows; the ACE provider creates the actual .accdb file.
            Type catalogType = Type.GetTypeFromProgID("ADOX.Catalog");
            if (catalogType == null)
            {
                throw new InvalidOperationException("ADOX (Microsoft ActiveX Data Objects) is not available on this computer.");
            }

            dynamic catalog = Activator.CreateInstance(catalogType);
            try
            {
                catalog.Create(_connectionString);

                // Close the connection ADOX keeps open, otherwise the file stays locked.
                dynamic activeConnection = catalog.ActiveConnection;
                if (activeConnection != null)
                {
                    activeConnection.Close();
                }
            }
            finally
            {
                Marshal.FinalReleaseComObject(catalog);
            }
        }

        private void CreateSchemaAndSampleData()
        {
            using (var connection = OpenConnection())
            {
                Execute(connection,
                    "CREATE TABLE Products (" +
                    "Id COUNTER CONSTRAINT PK_Products PRIMARY KEY, " +
                    "ProductName TEXT(100) NOT NULL, " +
                    "PricePerKg CURRENCY NOT NULL)");
                Execute(connection, "CREATE UNIQUE INDEX UX_Products_ProductName ON Products (ProductName)");

                Execute(connection,
                    "CREATE TABLE AppState (" +
                    "Id INTEGER CONSTRAINT PK_AppState PRIMARY KEY, " +
                    "NextInvoiceNumber INTEGER NOT NULL)");

                using (var command = CreateCommand(connection, "INSERT INTO AppState (Id, NextInvoiceNumber) VALUES (?, ?)"))
                {
                    AddParameter(command, OleDbType.Integer, AppStateId);
                    AddParameter(command, OleDbType.Integer, 1);
                    command.ExecuteNonQuery();
                }

                foreach (var sample in SampleProducts)
                {
                    using (var command = CreateCommand(connection, "INSERT INTO Products (ProductName, PricePerKg) VALUES (?, ?)"))
                    {
                        AddParameter(command, OleDbType.VarWChar, sample.Key);
                        AddParameter(command, OleDbType.Currency, sample.Value);
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>A small starter price list so the app is usable right after installation.</summary>
        private static readonly KeyValuePair<string, decimal>[] SampleProducts =
        {
            new KeyValuePair<string, decimal>("Äpfel", 2.49m),
            new KeyValuePair<string, decimal>("Bananen", 1.79m),
            new KeyValuePair<string, decimal>("Birnen", 2.99m),
            new KeyValuePair<string, decimal>("Gurken", 1.49m),
            new KeyValuePair<string, decimal>("Karotten", 1.19m),
            new KeyValuePair<string, decimal>("Kartoffeln", 0.99m),
            new KeyValuePair<string, decimal>("Paprika rot", 3.99m),
            new KeyValuePair<string, decimal>("Tomaten", 2.79m),
            new KeyValuePair<string, decimal>("Weintrauben", 3.49m),
            new KeyValuePair<string, decimal>("Zwiebeln", 1.29m),
        };

        private OleDbConnection OpenConnection()
        {
            var connection = new OleDbConnection(_connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private static OleDbCommand CreateCommand(OleDbConnection connection, string sql)
        {
            return new OleDbCommand(sql, connection);
        }

        private static void Execute(OleDbConnection connection, string sql)
        {
            using (var command = CreateCommand(connection, sql))
            {
                command.ExecuteNonQuery();
            }
        }

        /// <summary>OLE DB parameters are positional (<c>?</c>), so they must be added in query order.</summary>
        private static void AddParameter(OleDbCommand command, OleDbType type, object value)
        {
            command.Parameters.Add(new OleDbParameter { OleDbType = type, Value = value ?? DBNull.Value });
        }

        private static void TryDeleteFile(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
