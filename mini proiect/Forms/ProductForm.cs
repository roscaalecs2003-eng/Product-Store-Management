using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Forms
{
    public partial class ProductForm : UserControl
    {
        // Controale pentru interfață
        private DataGridView dgvProducts;
        private Panel searchPanel;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private GroupBox productDetailsGroup;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Label lblReorderLevel;
        private TextBox txtReorderLevel;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;

        // Variabile pentru logica aplicației
        private readonly ProductDAL productDAL;
        private readonly CategoryDAL categoryDAL;
        private int selectedProductId = 0;

        public ProductForm()
        {
            // Inițializează DAL
            productDAL = new ProductDAL();
            categoryDAL = new CategoryDAL();

            // Inițializează componentele UI
            InitializeComponent();

            // Înregistrează evenimentele
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // Încarcă categoriile în combobox
            LoadCategories();
        }

        private void InitializeComponent()
        {
            // Configurare control principal
            this.Size = new Size(800, 600);
            this.Dock = DockStyle.Fill;

            // Panoul de căutare
            searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10)
            };

            txtSearch = new TextBox
            {
                Location = new Point(10, 15),
                Size = new Size(200, 25)
            };
            // Adăugăm placeholder manual pentru a fi compatibil cu .NET Framework
            txtSearch.Text = "Enter search term...";
            txtSearch.ForeColor = SystemColors.GrayText;
            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "Enter search term...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = SystemColors.WindowText;
                }
            };
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Enter search term...";
                    txtSearch.ForeColor = SystemColors.GrayText;
                }
            };

            btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(220, 15),
                Size = new Size(80, 25)
            };

            btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(310, 15),
                Size = new Size(80, 25)
            };

            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);

            // DataGridView pentru produse
            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window
            };

            // Grup pentru detaliile produsului
            productDetailsGroup = new GroupBox
            {
                Text = "Product Details",
                Dock = DockStyle.Bottom,
                Height = 180,
                Padding = new Padding(10)
            };

            // Layout pentru detaliile produsului
            TableLayoutPanel detailsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 4
            };

            // Configurare coloane
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

            // Configurare rânduri
            for (int i = 0; i < 4; i++)
            {
                detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            }

            // Controls pentru detaliile produsului
            lblProductName = new Label { Text = "Product Name:", Anchor = AnchorStyles.Left | AnchorStyles.Right };
            txtProductName = new TextBox { Dock = DockStyle.Fill };

            lblCategory = new Label { Text = "Category:", Anchor = AnchorStyles.Left | AnchorStyles.Right };
            cmbCategory = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };

            lblPrice = new Label { Text = "Price:", Anchor = AnchorStyles.Left | AnchorStyles.Right };
            txtPrice = new TextBox { Dock = DockStyle.Fill };

            lblQuantity = new Label { Text = "Quantity:", Anchor = AnchorStyles.Left | AnchorStyles.Right };
            txtQuantity = new TextBox { Dock = DockStyle.Fill };

            lblReorderLevel = new Label { Text = "Reorder Level:", Anchor = AnchorStyles.Left | AnchorStyles.Right };
            txtReorderLevel = new TextBox { Dock = DockStyle.Fill, Text = "10" };

            // Adaugă controalele în TableLayoutPanel
            detailsLayout.Controls.Add(lblProductName, 0, 0);
            detailsLayout.Controls.Add(txtProductName, 1, 0);
            detailsLayout.Controls.Add(lblCategory, 2, 0);
            detailsLayout.Controls.Add(cmbCategory, 3, 0);
            detailsLayout.Controls.Add(lblPrice, 0, 1);
            detailsLayout.Controls.Add(txtPrice, 1, 1);
            detailsLayout.Controls.Add(lblQuantity, 2, 1);
            detailsLayout.Controls.Add(txtQuantity, 3, 1);
            detailsLayout.Controls.Add(lblReorderLevel, 0, 2);
            detailsLayout.Controls.Add(txtReorderLevel, 1, 2);

            // Panoul cu butoane
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 5, 0, 0),
                Anchor = AnchorStyles.None,
                AutoSize = true
            };

            btnAdd = new Button
            {
                Text = "Add Product",
                Size = new Size(120, 30),
                Margin = new Padding(10, 3, 10, 3)
            };

            btnDelete = new Button
            {
                Text = "Delete",
                Size = new Size(120, 30),
                Margin = new Padding(10, 3, 10, 3),
                Enabled = false
            };

            btnClear = new Button
            {
                Text = "Clear",
                Size = new Size(120, 30),
                Margin = new Padding(10, 3, 10, 3)
            };

            buttonPanel.Controls.Add(btnAdd);
            buttonPanel.Controls.Add(btnDelete);
            buttonPanel.Controls.Add(btnClear);

            detailsLayout.Controls.Add(buttonPanel, 0, 3);
            detailsLayout.SetColumnSpan(buttonPanel, 4);

            productDetailsGroup.Controls.Add(detailsLayout);

            // Adaugă controalele în control principal
            this.Controls.Add(productDetailsGroup);
            this.Controls.Add(dgvProducts);
            this.Controls.Add(searchPanel);
        }

        public void LoadData()
        {
            // Încarcă toate produsele în grid
            DataTable productsTable = productDAL.GetAllProducts();
            dgvProducts.DataSource = productsTable;

            // Configurează grid-ul
            ConfigureProductsGrid();

            // Resetează selecția
            ClearFields();
        }

        private void LoadCategories()
        {
            cmbCategory.DataSource = categoryDAL.GetAllCategories();
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
        }

        private void ConfigureProductsGrid()
        {
            // Asigură-te că DataGridView are coloane
            if (dgvProducts.Columns.Count == 0 || dgvProducts.DataSource == null)
                return;

            // Configurează vizibilitatea și width-ul coloanelor
            if (dgvProducts.Columns["ProductID"] != null)
                dgvProducts.Columns["ProductID"].Visible = false;

            if (dgvProducts.Columns["CategoryID"] != null)
                dgvProducts.Columns["CategoryID"].Visible = false;

            if (dgvProducts.Columns["ProductName"] != null)
                dgvProducts.Columns["ProductName"].HeaderText = "Product Name";

            if (dgvProducts.Columns["CategoryName"] != null)
                dgvProducts.Columns["CategoryName"].HeaderText = "Category";

            if (dgvProducts.Columns["Price"] != null)
            {
                dgvProducts.Columns["Price"].HeaderText = "Price";
                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "C2";
            }

            if (dgvProducts.Columns["QuantityInStock"] != null)
                dgvProducts.Columns["QuantityInStock"].HeaderText = "Stock";

            if (dgvProducts.Columns["ReorderLevel"] != null)
                dgvProducts.Columns["ReorderLevel"].HeaderText = "Reorder Level";
        }

        private void ClearFields()
        {
            txtProductName.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
            txtReorderLevel.Text = "10";
            selectedProductId = 0;
            btnAdd.Text = "Add Product";
            btnDelete.Enabled = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validare
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter a product name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtReorderLevel.Text, out int reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter a valid reorder level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verifică dacă există o categorie selectată
            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Creează obiectul Product
            Product product = new Product
            {
                ProductName = txtProductName.Text,
                CategoryID = (int)cmbCategory.SelectedValue,
                Price = price,
                QuantityInStock = quantity,
                ReorderLevel = reorderLevel
            };

            try
            {
                if (selectedProductId == 0)
                {
                    // Adaugă produs nou
                    productDAL.AddProduct(product);
                    MessageBox.Show("Product added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Actualizează produs existent
                    product.ProductID = selectedProductId;
                    productDAL.UpdateProduct(product);
                    MessageBox.Show("Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Reîncarcă datele
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    productDAL.DeleteProduct(selectedProductId);
                    MessageBox.Show("Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reîncarcă datele
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            // Skip searching if the placeholder text is still there
            if (searchTerm == "Enter search term..." || string.IsNullOrEmpty(searchTerm))
            {
                LoadData();
                return;
            }

            try
            {
                DataTable results = productDAL.SearchProducts(searchTerm);
                dgvProducts.DataSource = results;
                ConfigureProductsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "Enter search term...";
            txtSearch.ForeColor = SystemColors.GrayText;
            LoadData();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvProducts.Rows.Count)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                if (row.Cells["ProductID"].Value != null)
                {
                    selectedProductId = Convert.ToInt32(row.Cells["ProductID"].Value);
                    txtProductName.Text = row.Cells["ProductName"].Value.ToString();

                    // Setează categoria corectă
                    int categoryId = Convert.ToInt32(row.Cells["CategoryID"].Value);
                    for (int i = 0; i < cmbCategory.Items.Count; i++)
                    {
                        if (cmbCategory.Items[i] is Category category && category.CategoryID == categoryId)
                        {
                            cmbCategory.SelectedIndex = i;
                            break;
                        }
                    }

                    txtPrice.Text = Convert.ToDecimal(row.Cells["Price"].Value).ToString("0.00");
                    txtQuantity.Text = row.Cells["QuantityInStock"].Value.ToString();
                    txtReorderLevel.Text = row.Cells["ReorderLevel"].Value.ToString();

                    btnAdd.Text = "Update Product";
                    btnDelete.Enabled = true;
                }
            }
        }
    }
}