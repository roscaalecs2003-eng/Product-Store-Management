using System;
using System.Data;
using System.Data.SqlClient;

namespace InventoryManagementSystem.DAL
{
    public class DatabaseManager
    {
        private readonly string connectionString;

        public DatabaseManager()
        {
            // Folosim string-ul de conexiune direct, fără ConfigurationManager
            connectionString = @"Data Source=DESKTOP-SGFII2H\TEW_SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True";

            // Opțional: Verifică și creează baza de date dacă nu există
            // TryCreateDatabase();
        }

        // Metodă opțională pentru a crea baza de date dacă nu există
        private void TryCreateDatabase()
        {
            try
            {
                // Conectare la master pentru a verifica/crea baza de date
                string masterConnection = @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True";

                using (SqlConnection connection = new SqlConnection(masterConnection))
                {
                    connection.Open();

                    // Verifică dacă baza de date există
                    string checkDbQuery = "SELECT COUNT(*) FROM sys.databases WHERE name = 'InventoryDB'";
                    SqlCommand checkCommand = new SqlCommand(checkDbQuery, connection);
                    int dbExists = (int)checkCommand.ExecuteScalar();

                    if (dbExists == 0)
                    {
                        // Creează baza de date dacă nu există
                        string createDbQuery = "CREATE DATABASE InventoryDB";
                        SqlCommand createDbCommand = new SqlCommand(createDbQuery, connection);
                        createDbCommand.ExecuteNonQuery();

                        // Creează tabelele
                        CreateTables();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating database: {ex.Message}");
                // Nu aruncăm excepția mai departe, încercăm să continuăm
            }
        }

        private void CreateTables()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Creează tabela Categories
                    string createCategoriesTable = @"
                        CREATE TABLE Categories (
                            CategoryID INT PRIMARY KEY IDENTITY(1,1),
                            CategoryName NVARCHAR(50) NOT NULL,
                            Description NVARCHAR(200)
                        )";

                    // Creează tabela Products - FĂRĂ coloana Discontinued
                    string createProductsTable = @"
                        CREATE TABLE Products (
                            ProductID INT PRIMARY KEY IDENTITY(1,1),
                            ProductName NVARCHAR(100) NOT NULL,
                            CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
                            Price DECIMAL(10,2) NOT NULL,
                            QuantityInStock INT NOT NULL,
                            ReorderLevel INT DEFAULT 10
                        )";

                    // Execută comenzile
                    SqlCommand cmd1 = new SqlCommand(createCategoriesTable, connection);
                    cmd1.ExecuteNonQuery();

                    SqlCommand cmd2 = new SqlCommand(createProductsTable, connection);
                    cmd2.ExecuteNonQuery();

                    // Adaugă câteva date de test
                    string insertCategories = @"
                        INSERT INTO Categories (CategoryName, Description)
                        VALUES 
                            ('Electronice', 'Echipamente electronice și gadget-uri'),
                            ('Mobilier', 'Mobilă pentru casă și birou'),
                            ('Cărți', 'Cărți educaționale și literatură'),
                            ('Îmbrăcăminte', 'Haine și accesorii')";

                    SqlCommand cmd3 = new SqlCommand(insertCategories, connection);
                    cmd3.ExecuteNonQuery();

                    // Adaugă câteva produse de test
                    string insertProducts = @"
                        INSERT INTO Products (ProductName, CategoryID, Price, QuantityInStock, ReorderLevel)
                        VALUES 
                            ('Laptop Dell XPS 13', 1, 4999.99, 15, 5),
                            ('Smartphone Samsung S22', 1, 3499.99, 25, 8),
                            ('Birou Office Deluxe', 2, 899.50, 10, 3),
                            ('Scaun ergonomic', 2, 549.99, 20, 5),
                            ('Carte C# Programming', 3, 129.99, 50, 15),
                            ('Tricou programatori', 4, 49.99, 100, 20)";

                    SqlCommand cmd4 = new SqlCommand(insertProducts, connection);
                    cmd4.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating tables: {ex.Message}");
                throw; // Re-aruncă excepția pentru a putea fi tratată în UI
            }
        }

        // Metodă pentru executarea unui query și returnarea unui DataTable
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable);
                    }
                    catch (Exception ex)
                    {
                        // În producție ar trebui să folosim logging
                        Console.WriteLine($"Error executing query: {ex.Message}");
                        throw;
                    }
                }
            }

            return dataTable;
        }

        // Metodă pentru executarea unui command (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int result = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        result = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // În producție ar trebui să folosim logging
                        Console.WriteLine($"Error executing non-query: {ex.Message}");
                        throw;
                    }
                }
            }

            return result;
        }

        // Metodă pentru executarea unui scalar (de ex. COUNT)
        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        result = command.ExecuteScalar();
                    }
                    catch (Exception ex)
                    {
                        // În producție ar trebui să folosim logging
                        Console.WriteLine($"Error executing scalar: {ex.Message}");
                        throw;
                    }
                }
            }

            return result;
        }
    }
}