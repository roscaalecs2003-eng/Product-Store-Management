using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Forms
{
    public partial class CategoryForm : UserControl
    {
        // Controale pentru interfață
        private ListView lvCategories;
        private GroupBox categoryDetailsGroup;
        private Label lblCategoryName;
        private TextBox txtCategoryName;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;

        // Variabile pentru logica aplicației
        private readonly CategoryDAL categoryDAL;
        private int selectedCategoryId = 0;

        public CategoryForm()
        {
            // Inițializează DAL
            categoryDAL = new CategoryDAL();

            // Inițializează componentele UI
            InitializeComponent();

            // Înregistrează evenimentele
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            lvCategories.SelectedIndexChanged += lvCategories_SelectedIndexChanged;
        }

        private void InitializeComponent()
        {
            // Configurare control principal
            this.Size = new Size(800, 600);
            this.Dock = DockStyle.Fill;

            // ListView pentru categorii
            lvCategories = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = false,
                GridLines = true,
                HideSelection = false
            };

            // Adaugă coloanele în ListView - abordare compatibilă
            ColumnHeader idColumn = new ColumnHeader
            {
                Text = "ID",
                Width = 50
            };

            ColumnHeader nameColumn = new ColumnHeader
            {
                Text = "Category Name",
                Width = 200
            };

            ColumnHeader descColumn = new ColumnHeader
            {
                Text = "Description",
                Width = 400
            };

            lvCategories.Columns.AddRange(new ColumnHeader[] { idColumn, nameColumn, descColumn });

            // Grup pentru detaliile categoriei
            categoryDetailsGroup = new GroupBox
            {
                Text = "Category Details",
                Dock = DockStyle.Bottom,
                Height = 150,
                Padding = new Padding(10)
            };

            // Layout pentru detaliile categoriei
            TableLayoutPanel detailsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3
            };

            // Configurare coloane
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80));

            // Configurare rânduri
            for (int i = 0; i < 3; i++)
            {
                detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            }

            // Controls pentru detaliile categoriei
            lblCategoryName = new Label { Text = "Category Name:", Anchor = AnchorStyles.Left | AnchorStyles.Right };
            txtCategoryName = new TextBox { Dock = DockStyle.Fill };

            lblDescription = new Label { Text = "Description:", Anchor = AnchorStyles.Left | AnchorStyles.Right };
            txtDescription = new TextBox { Dock = DockStyle.Fill };

            // Adaugă controalele în TableLayoutPanel
            detailsLayout.Controls.Add(lblCategoryName, 0, 0);
            detailsLayout.Controls.Add(txtCategoryName, 1, 0);
            detailsLayout.Controls.Add(lblDescription, 0, 1);
            detailsLayout.Controls.Add(txtDescription, 1, 1);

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
                Text = "Add Category",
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

            detailsLayout.Controls.Add(buttonPanel, 0, 2);
            detailsLayout.SetColumnSpan(buttonPanel, 2);

            categoryDetailsGroup.Controls.Add(detailsLayout);

            // Adaugă controalele în control principal
            this.Controls.Add(categoryDetailsGroup);
            this.Controls.Add(lvCategories);
        }

        public void LoadData()
        {
            // Încarcă toate categoriile în ListView
            List<Category> categories = categoryDAL.GetAllCategories();

            lvCategories.Items.Clear();

            foreach (var category in categories)
            {
                ListViewItem item = new ListViewItem(category.CategoryID.ToString());
                item.SubItems.Add(category.CategoryName);
                item.SubItems.Add(category.Description ?? string.Empty);
                item.Tag = category.CategoryID;

                lvCategories.Items.Add(item);
            }
        }

        private void ClearFields()
        {
            txtCategoryName.Text = "";
            txtDescription.Text = "";
            selectedCategoryId = 0;
            btnAdd.Text = "Add Category";
            btnDelete.Enabled = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validare
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Please enter a category name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Creează obiectul Category
            Category category = new Category
            {
                CategoryName = txtCategoryName.Text,
                Description = txtDescription.Text
            };

            try
            {
                if (selectedCategoryId == 0)
                {
                    // Adaugă categorie nouă
                    categoryDAL.AddCategory(category);
                    MessageBox.Show("Category added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Actualizează categorie existentă
                    category.CategoryID = selectedCategoryId;
                    categoryDAL.UpdateCategory(category);
                    MessageBox.Show("Category updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Reîncarcă datele
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == 0)
            {
                MessageBox.Show("Please select a category to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this category?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int affectedRows = categoryDAL.DeleteCategory(selectedCategoryId);

                    if (affectedRows == -1)
                    {
                        MessageBox.Show("Cannot delete this category because there are products associated with it.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Category deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearFields();
                    }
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

        private void lvCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvCategories.SelectedItems.Count > 0)
            {
                ListViewItem item = lvCategories.SelectedItems[0];

                selectedCategoryId = Convert.ToInt32(item.Tag);
                txtCategoryName.Text = item.SubItems[1].Text;
                txtDescription.Text = item.SubItems[2].Text;

                btnAdd.Text = "Update Category";
                btnDelete.Enabled = true;
            }
        }
    }
}