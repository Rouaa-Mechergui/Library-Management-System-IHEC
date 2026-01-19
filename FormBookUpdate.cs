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
    public partial class FormBookUpdate : Form
    {
        public FormBookUpdate()
        {
            InitializeComponent();
            this.Text = "Book Update - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.biblio;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Title Panel (Center with Overlay) ======
            Panel titlePanel = new Panel();
            titlePanel.Size = new Size(1400, 200);
            titlePanel.Location = new Point((this.ClientSize.Width - 1400) / 2, (this.ClientSize.Height - 200) / 2 - 250); // Décalé plus haut pour laisser place aux boutons de navigation
            titlePanel.BackColor = Color.FromArgb(150, 0, 102, 204); // Bleu semi-transparent
            titlePanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(titlePanel);

            Label lblTitre = new Label();
            lblTitre.Text = "Système de Gestion de Bibliothèque\nIHEC";
            lblTitre.Font = new Font("Segoe UI", 32, FontStyle.Bold);
            lblTitre.ForeColor = Color.White;
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            lblTitre.AutoSize = true;
            titlePanel.Controls.Add(lblTitre);
            lblTitre.Location = new Point((titlePanel.Width - lblTitre.Width) / 2, (titlePanel.Height - lblTitre.Height) / 2);

            // ====== Navigation Panel (Below Title) ======
            Panel navPanel = new Panel();
            navPanel.Size = new Size(800, 50);
            navPanel.Location = new Point((this.ClientSize.Width - 800) / 2, (this.ClientSize.Height - 50) / 2 - 50);
            navPanel.BackColor = Color.Transparent;
            this.Controls.Add(navPanel);

            Button btnAddBooks = new Button();
            btnAddBooks.Text = "Add books";
            btnAddBooks.Font = new Font("Segoe UI", 12);
            btnAddBooks.Size = new Size(150, 40);
            btnAddBooks.Location = new Point(0, 5);
            btnAddBooks.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Add Books' en cours de développement.");
            };
            navPanel.Controls.Add(btnAddBooks);

            Button btnBookSearch = new Button();
            btnBookSearch.Text = "Book Search";
            btnBookSearch.Font = new Font("Segoe UI", 12);
            btnBookSearch.Size = new Size(150, 40);
            btnBookSearch.Location = new Point(160, 5);
            btnBookSearch.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Book Search' en cours de développement.");
            };
            navPanel.Controls.Add(btnBookSearch);

            Button btnBookUpdate = new Button();
            btnBookUpdate.Text = "Book Update";
            btnBookUpdate.Font = new Font("Segoe UI", 12);
            btnBookUpdate.Size = new Size(150, 40);
            btnBookUpdate.Location = new Point(320, 5);
            btnBookUpdate.Click += (s, e) =>
            {
                MessageBox.Show("Vous êtes déjà sur la page 'Book Update'.");
            };
            navPanel.Controls.Add(btnBookUpdate);

            Button btnViewOrder = new Button();
            btnViewOrder.Text = "View Order";
            btnViewOrder.Font = new Font("Segoe UI", 12);
            btnViewOrder.Size = new Size(150, 40);
            btnViewOrder.Location = new Point(480, 5);
            btnViewOrder.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'View Order' en cours de développement.");
            };
            navPanel.Controls.Add(btnViewOrder);

            Button btnSignout = new Button();
            btnSignout.Text = "Signout";
            btnSignout.Font = new Font("Segoe UI", 12);
            btnSignout.Size = new Size(150, 40);
            btnSignout.Location = new Point(640, 5);
            btnSignout.Click += (s, e) =>
            {
                MessageBox.Show("Déconnexion en cours de développement.");
            };
            navPanel.Controls.Add(btnSignout);

            // ====== Book Update Panel (Centered Below Navigation) ======
            Panel bookUpdatePanel = new Panel();
            bookUpdatePanel.Size = new Size(500, 300);
            bookUpdatePanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150); // Descendu comme dans FormAddBooks
            bookUpdatePanel.BackColor = Color.FromArgb(150, 0, 153, 153); // Cyan semi-transparent
            bookUpdatePanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(bookUpdatePanel);

            // Logo IHEC inside Book Update Panel (Left)
            PictureBox logoIhec = new PictureBox();
            logoIhec.Image = Properties.Resources.image_2;
            logoIhec.SizeMode = PictureBoxSizeMode.StretchImage;
            logoIhec.Size = new Size(80, 80);
            logoIhec.Location = new Point(20, 20);
            bookUpdatePanel.Controls.Add(logoIhec);

            // Book Update Sub-Title (Centered)
            Label lblBookUpdateTitle = new Label();
            lblBookUpdateTitle.Text = "Book Update";
            lblBookUpdateTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold | FontStyle.Underline); // Gros, gras et souligné comme dans la capture
            lblBookUpdateTitle.ForeColor = Color.White;
            lblBookUpdateTitle.AutoSize = true;
            lblBookUpdateTitle.Location = new Point((bookUpdatePanel.Width - lblBookUpdateTitle.Width) / 2, 20); // Centré
            bookUpdatePanel.Controls.Add(lblBookUpdateTitle);

            // Input Field (Right)
            Label lblBibId = new Label();
            lblBibId.Text = "BIBID";
            lblBibId.Font = new Font("Segoe UI", 12);
            lblBibId.AutoSize = true;
            lblBibId.Location = new Point(120, 60);
            bookUpdatePanel.Controls.Add(lblBibId);

            TextBox txtBibId = new TextBox();
            txtBibId.Text = "";
            txtBibId.Font = new Font("Segoe UI", 12);
            txtBibId.Size = new Size(300, 30);
            txtBibId.Location = new Point(120, 90);
            bookUpdatePanel.Controls.Add(txtBibId);

            // Add Button (Bottom)
            Button btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Font = new Font("Segoe UI", 12);
            btnAdd.Size = new Size(100, 40);
            btnAdd.Location = new Point(120, 130);
            btnAdd.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Add' en cours de développement.");
            };
            bookUpdatePanel.Controls.Add(btnAdd);

            // Adjust positions when the form is resized
            this.Resize += (s, e) =>
            {
                titlePanel.Location = new Point((this.ClientSize.Width - 1400) / 2, (this.ClientSize.Height - 200) / 2 - 250);
                lblTitre.Location = new Point((titlePanel.Width - lblTitre.Width) / 2, (titlePanel.Height - lblTitre.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 800) / 2, (this.ClientSize.Height - 50) / 2 - 50);
                bookUpdatePanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150);
            };
        }

        private void FormBookUpdate_Load(object sender, EventArgs e)
        {
            // Laisser vide car l'initialisation est déjà dans le constructeur
        }
    }
}