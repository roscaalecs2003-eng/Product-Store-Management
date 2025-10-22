using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.DAL
{
    public class ProductDAL
    {
        private readonly DatabaseManager dbManager;

        public ProductDAL()
        {
            dbManager = new DatabaseManager();
        }

        // Obține toate produsele
        public DataTable GetAllProducts()
        {
            string query = @"SELECT p.ProductID, p.ProductName, p.CategoryID, c.CategoryName, 
                           p.Price, p.QuantityInStock, p.ReorderLevel
                           FROM Products p
                           INNER JOIN Categories c ON p.CategoryID = c.CategoryID
                           ORDER BY p.ProductName";

            return dbManager.ExecuteQuery(query);
        }

        // Adaugă un produs nou
        public int AddProduct(Product product)
        {
            string query = @"INSERT INTO Products (ProductName, CategoryID, Price, QuantityInStock, ReorderLevel) 
                           VALUES (@ProductName, @CategoryID, @Price, @QuantityInStock, @ReorderLevel)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ProductName", product.ProductName),
                new SqlParameter("@CategoryID", product.CategoryID),
                new SqlParameter("@Price", product.Price),
                new SqlParameter("@QuantityInStock", product.QuantityInStock),
                new SqlParameter("@ReorderLevel", product.ReorderLevel)
            };

            return dbManager.ExecuteNonQuery(query, parameters);
        }

        // Actualizează un produs
        public int UpdateProduct(Product product)
        {
            string query = @"UPDATE Products 
                           SET ProductName = @ProductName, 
                               CategoryID = @CategoryID, 
                               Price = @Price, 
                               QuantityInStock = @QuantityInStock, 
                               ReorderLevel = @ReorderLevel
                           WHERE ProductID = @ProductID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ProductID", product.ProductID),
                new SqlParameter("@ProductName", product.ProductName),
                new SqlParameter("@CategoryID", product.CategoryID),
                new SqlParameter("@Price", product.Price),
                new SqlParameter("@QuantityInStock", product.QuantityInStock),
                new SqlParameter("@ReorderLevel", product.ReorderLevel)
            };

            return dbManager.ExecuteNonQuery(query, parameters);
        }

        // Șterge un produs
        public int DeleteProduct(int productId)
        {
            string query = "DELETE FROM Products WHERE ProductID = @ProductID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ProductID", productId)
            };

            return dbManager.ExecuteNonQuery(query, parameters);
        }

        // Caută produse după nume
        public DataTable SearchProducts(string searchTerm)
        {
            string query = @"SELECT p.ProductID, p.ProductName, p.CategoryID, c.CategoryName, 
                           p.Price, p.QuantityInStock, p.ReorderLevel
                           FROM Products p
                           INNER JOIN Categories c ON p.CategoryID = c.CategoryID
                           WHERE p.ProductName LIKE @SearchTerm OR c.CategoryName LIKE @SearchTerm
                           ORDER BY p.ProductName";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SearchTerm", "%" + searchTerm + "%")
            };

            return dbManager.ExecuteQuery(query, parameters);
        }
    }
}