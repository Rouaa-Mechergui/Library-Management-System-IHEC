using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormBookSearch2: Form
    {
        public FormBookSearch2()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Recherche de livre réussie - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.biblio;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Title Panel (Center) ======
            Panel titlePanel = new Panel();
            titlePanel.Size = new Size(700, 100);
            titlePanel.Location = new Point((this.ClientSize.Width - 700) / 2, 50);
            titlePanel.BackColor = Color.FromArgb(150, 0, 64, 128); // Bleu semi-transparent
            titlePanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(titlePanel);

            Label lblTitle = new Label();
            lblTitle.Text = "Système de Gestion de Bibliothèque\nIHEC";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.AutoSize = true;
            titlePanel.Controls.Add(lblTitle);
            lblTitle.Location = new Point((titlePanel.Width - lblTitle.Width) / 2, (titlePanel.Height - lblTitle.Height) / 2);

            // ====== Navigation Panel (Below Title) ======
            Panel navPanel = new Panel();
            navPanel.Size = new Size(700, 60);
            navPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 160);
            navPanel.BackColor = Color.Transparent;
            this.Controls.Add(navPanel);

            // Navigation Buttons
            Button btnAddBooks = new Button();
            btnAddBooks.Text = "Add Books";
            btnAddBooks.Font = new Font("Segoe UI", 12);
            btnAddBooks.Size = new Size(120, 40);
            btnAddBooks.Location = new Point(10, 10);
            btnAddBooks.BackColor = Color.FromArgb(0, 64, 128);
            btnAddBooks.ForeColor = Color.White;
            btnAddBooks.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnAddBooks);

            Button btnBookSearch = new Button();
            btnBookSearch.Text = "Book Search";
            btnBookSearch.Font = new Font("Segoe UI", 12);
            btnBookSearch.Size = new Size(120, 40);
            btnBookSearch.Location = new Point(140, 10);
            btnBookSearch.BackColor = Color.FromArgb(0, 64, 128);
            btnBookSearch.ForeColor = Color.White;
            btnBookSearch.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnBookSearch);

            Button btnBookUpdate = new Button();
            btnBookUpdate.Text = "Book Update";
            btnBookUpdate.Font = new Font("Segoe UI", 12);
            btnBookUpdate.Size = new Size(120, 40);
            btnBookUpdate.Location = new Point(270, 10);
            btnBookUpdate.BackColor = Color.FromArgb(0, 64, 128);
            btnBookUpdate.ForeColor = Color.White;
            btnBookUpdate.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnBookUpdate);

            Button btnViewOrder = new Button();
            btnViewOrder.Text = "View Order";
            btnViewOrder.Font = new Font("Segoe UI", 12);
            btnViewOrder.Size = new Size(120, 40);
            btnViewOrder.Location = new Point(400, 10);
            btnViewOrder.BackColor = Color.FromArgb(0, 64, 128);
            btnViewOrder.ForeColor = Color.White;
            btnViewOrder.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnViewOrder);

            Button btnSignout = new Button();
            btnSignout.Text = "Signout";
            btnSignout.Font = new Font("Segoe UI", 12);
            btnSignout.Size = new Size(120, 40);
            btnSignout.Location = new Point(530, 10);
            btnSignout.BackColor = Color.FromArgb(0, 64, 128);
            btnSignout.ForeColor = Color.White;
            btnSignout.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnSignout);

            // ====== Search Panel (Below Navigation) ======
            Panel searchPanel = new Panel();
            searchPanel.Size = new Size(700, 100);
            searchPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 230);
            searchPanel.BackColor = Color.Transparent;
            this.Controls.Add(searchPanel);

            Label lblBookSearch = new Label();
            lblBookSearch.Text = "Book Search";
            lblBookSearch.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBookSearch.ForeColor = Color.White;
            lblBookSearch.AutoSize = true;
            lblBookSearch.Location = new Point(10, 10);
            searchPanel.Controls.Add(lblBookSearch);

            Label lblBibID = new Label();
            lblBibID.Text = "BIBID";
            lblBibID.Font = new Font("Segoe UI", 12);
            lblBibID.AutoSize = true;
            lblBibID.Location = new Point(10, 40);
            searchPanel.Controls.Add(lblBibID);

            TextBox txtBibID = new TextBox();
            txtBibID.Text = "441520";
            txtBibID.Font = new Font("Segoe UI", 12);
            txtBibID.Size = new Size(150, 30);
            txtBibID.Location = new Point(80, 35);
            searchPanel.Controls.Add(txtBibID);

            // ====== DataGridView Panel (Below Search) ======
            Panel gridPanel = new Panel();
            gridPanel.Size = new Size(700, 200);
            gridPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 330);
            gridPanel.BackColor = Color.White;
            this.Controls.Add(gridPanel);

            DataGridView dataGridViewResults = new DataGridView();
            dataGridViewResults.Size = new Size(680, 180);
            dataGridViewResults.Location = new Point(10, 10);
            dataGridViewResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResults.Columns.Add("N", "N");
            dataGridViewResults.Columns.Add("BIBID", "BIBID");
            dataGridViewResults.Columns.Add("ITEMID", "ITEMID");
            dataGridViewResults.Columns.Add("Code_barre", "Code barre");
            dataGridViewResults.Columns.Add("D_CREATION", "D. CREATION");
            dataGridViewResults.Columns.Add("D_MODIF", "D. MODIF");
            dataGridViewResults.Columns.Add("Cote", "Cote");
            dataGridViewResults.Columns.Add("Inventaire", "Inventaire");
            // Exemple de données
            dataGridViewResults.Rows.Add("0", "441520", "20399446", "0000004620", "8/1/2011", "8/1/2011", "REI 189(5)", "inv. 13239 (4)");
            gridPanel.Controls.Add(dataGridViewResults);

            // ====== Search Button (Below Grid) ======
            Button btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Font = new Font("Segoe UI", 12);
            btnSearch.Size = new Size(120, 40);
            btnSearch.Location = new Point((this.ClientSize.Width - 120) / 2 + 300, 540);
            btnSearch.BackColor = Color.White;
            btnSearch.ForeColor = Color.Black;
            btnSearch.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnSearch);

            // Ajuster les positions lors du redimensionnement
            this.Resize += (s, e) =>
            {
                titlePanel.Location = new Point((this.ClientSize.Width - 700) / 2, 50);
                lblTitle.Location = new Point((titlePanel.Width - lblTitle.Width) / 2, (titlePanel.Height - lblTitle.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 160);
                searchPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 230);
                gridPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 330);
                btnSearch.Location = new Point((this.ClientSize.Width - 120) / 2 + 300, 540);
            };
        }

        private void FormBookSearch2_Load(object sender, EventArgs e)
        {
            // Laisser vide car l'initialisation est dans le constructeur
        }
    }
}