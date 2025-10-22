using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.DAL
{
    public class CategoryDAL
    {
        private readonly DatabaseManager dbManager;

        public CategoryDAL()
        {
            dbManager = new DatabaseManager();
        }

        // Obține toate categoriile
        public List<Category> GetAllCategories()
        {
            string query = "SELECT CategoryID, CategoryName, Description FROM Categories ORDER BY CategoryName";
            DataTable dataTable = dbManager.ExecuteQuery(query);

            List<Category> categories = new List<Category>();

            foreach (DataRow row in dataTable.Rows)
            {
                categories.Add(new Category
                {
                    CategoryID = Convert.ToInt32(row["CategoryID"]),
                    CategoryName = row["CategoryName"].ToString(),
                    Description = row["Description"].ToString()
                });
            }

            return categories;
        }

        // Adaugă o categorie nouă
        public int AddCategory(Category category)
        {
            string query = "INSERT INTO Categories (CategoryName, Description) VALUES (@CategoryName, @Description)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@CategoryName", category.CategoryName),
                new SqlParameter("@Description", (object)category.Description ?? DBNull.Value)
            };

            return dbManager.ExecuteNonQuery(query, parameters);
        }

        // Actualizează o categorie
        public int UpdateCategory(Category category)
        {
            string query = "UPDATE Categories SET CategoryName = @CategoryName, Description = @Description WHERE CategoryID = @CategoryID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@CategoryID", category.CategoryID),
                new SqlParameter("@CategoryName", category.CategoryName),
                new SqlParameter("@Description", (object)category.Description ?? DBNull.Value)
            };

            return dbManager.ExecuteNonQuery(query, parameters);
        }

        // Șterge o categorie
        public int DeleteCategory(int categoryId)
        {
            // Verifică mai întâi dacă există produse asociate
            string checkQuery = "SELECT COUNT(*) FROM Products WHERE CategoryID = @CategoryID";
            SqlParameter[] checkParams = new SqlParameter[]
            {
                new SqlParameter("@CategoryID", categoryId)
            };

            int count = Convert.ToInt32(dbManager.ExecuteScalar(checkQuery, checkParams));

            if (count > 0)
            {
                // Există produse asociate, returnam -1 pentru a indica eroarea
                return -1;
            }

            string query = "DELETE FROM Categories WHERE CategoryID = @CategoryID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@CategoryID", categoryId)
            };

            return dbManager.ExecuteNonQuery(query, parameters);
        }
    }
}