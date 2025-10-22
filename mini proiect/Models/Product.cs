using System;

namespace InventoryManagementSystem.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public int ReorderLevel { get; set; }

        // Proprietate pentru afișare în ComboBox
        public string CategoryName { get; set; }
    }
}