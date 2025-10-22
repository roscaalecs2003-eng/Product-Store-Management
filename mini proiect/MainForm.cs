using System;
using System.Drawing;
using System.Windows.Forms;
using InventoryManagementSystem.Forms;

namespace InventoryManagementSystem
{
    public partial class MainForm : Form
    {
        // Controale pentru interfață
        private MenuStrip menuStrip;
        private TabControl tabControl;
        private TabPage tabProducts;
        private TabPage tabCategories;

        // Formularele pentru gestionarea produselor și categoriilor
        private ProductForm productForm;
        private CategoryForm categoryForm;

        public MainForm()
        {
            InitializeComponent();

            // Înregistrează evenimentele
            this.Load += MainForm_Load;
            this.FormClosing += MainForm_FormClosing;
        }

        private void InitializeComponent()
        {
            // Configurare formular principal
            this.Text = "Inventory Management System";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);

            // Creează MenuStrip
            menuStrip = new MenuStrip();
            menuStrip.Dock = DockStyle.Top;

            // Inițializează elementele de meniu
            InitializeMenuStrip();

            // Creează TabControl
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            // Creează tab-urile
            tabProducts = new TabPage("Products");
            tabCategories = new TabPage("Categories");

            // Adaugă tab-urile la TabControl
            tabControl.TabPages.Add(tabProducts);
            tabControl.TabPages.Add(tabCategories);

            // Inițializează formularele
            productForm = new ProductForm();
            categoryForm = new CategoryForm();

            // Adaugă formularele în tab-uri
            tabProducts.Controls.Add(productForm);
            productForm.Dock = DockStyle.Fill;

            tabCategories.Controls.Add(categoryForm);
            categoryForm.Dock = DockStyle.Fill;

            // Adaugă controalele în formular
            this.Controls.Add(tabControl);
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void InitializeMenuStrip()
        {
            // File Menu
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("File");

            ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("Exit");
            exitMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            exitMenuItem.Click += ExitMenuItem_Click;
            fileMenu.DropDownItems.Add(exitMenuItem);

            // Help Menu
            ToolStripMenuItem helpMenu = new ToolStripMenuItem("Help");

            ToolStripMenuItem aboutMenuItem = new ToolStripMenuItem("About");
            aboutMenuItem.Click += AboutMenuItem_Click;
            helpMenu.DropDownItems.Add(aboutMenuItem);

            // Add menus to MenuStrip
            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(helpMenu);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Încarcă datele la pornirea aplicației
            try
            {
                productForm.LoadData();
                categoryForm.LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}\n\nPlease check your database connection.",
                              "Database Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit the application?",
                                              "Confirm Exit",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AboutMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Inventory Management System\nVersion 1.0\n\nDeveloped for Industrial Informatics Project",
                           "About",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }
    }
}