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
    public partial class FormBookSearch: Form
    {
        public FormBookSearch()
        {
            InitializeComponent();
            this.Text = "Book Search - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.image6;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Title Panel (Center with Overlay) ======
            Panel titlePanel = new Panel();
            titlePanel.Size = new Size(1400, 200);
            titlePanel.Location = new Point((this.ClientSize.Width - 1400) / 2, (this.ClientSize.Height - 200) / 2 - 250);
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

            Button btnAddBook = new Button();
            btnAddBook.Text = "add book";
            btnAddBook.Font = new Font("Segoe UI", 12);
            btnAddBook.Size = new Size(150, 40);
            btnAddBook.Location = new Point(0, 5);
            btnAddBook.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Add Book' en cours de développement.");
            };
            navPanel.Controls.Add(btnAddBook);

            Button btnBookSearch = new Button();
            btnBookSearch.Text = "book search";
            btnBookSearch.Font = new Font("Segoe UI", 12);
            btnBookSearch.Size = new Size(150, 40);
            btnBookSearch.Location = new Point(160, 5);
            btnBookSearch.Click += (s, e) =>
            {
                MessageBox.Show("Vous êtes déjà sur la page 'Book Search'.");
            };
            navPanel.Controls.Add(btnBookSearch);

            Button btnBookUpdate = new Button();
            btnBookUpdate.Text = "book update";
            btnBookUpdate.Font = new Font("Segoe UI", 12);
            btnBookUpdate.Size = new Size(150, 40);
            btnBookUpdate.Location = new Point(320, 5);
            btnBookUpdate.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Book Update' en cours de développement.");
            };
            navPanel.Controls.Add(btnBookUpdate);

            Button btnViewOrder = new Button();
            btnViewOrder.Text = "view order";
            btnViewOrder.Font = new Font("Segoe UI", 12);
            btnViewOrder.Size = new Size(150, 40);
            btnViewOrder.Location = new Point(480, 5);
            btnViewOrder.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'View Order' en cours de développement.");
            };
            navPanel.Controls.Add(btnViewOrder);

            Button btnSignout = new Button();
            btnSignout.Text = "signout";
            btnSignout.Font = new Font("Segoe UI", 12);
            btnSignout.Size = new Size(150, 40);
            btnSignout.Location = new Point(640, 5);
            btnSignout.Click += (s, e) =>
            {
                MessageBox.Show("Déconnexion en cours de développement.");
            };
            navPanel.Controls.Add(btnSignout);

            // ====== Book Search Panel (Centered Below Navigation) ======
            Panel bookSearchPanel = new Panel();
            bookSearchPanel.Size = new Size(400, 150);
            bookSearchPanel.Location = new Point((this.ClientSize.Width - 400) / 2, (this.ClientSize.Height - 150) / 2 + 150);
            bookSearchPanel.BackColor = Color.FromArgb(150, 0, 153, 153); // Cyan semi-transparent
            bookSearchPanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(bookSearchPanel);

            // Logo IHEC inside Book Search Panel (Left)
            PictureBox logoIhec = new PictureBox();
            logoIhec.Image = Properties.Resources.image_2;
            logoIhec.SizeMode = PictureBoxSizeMode.StretchImage;
            logoIhec.Size = new Size(80, 80);
            logoIhec.Location = new Point(20, 20);
            bookSearchPanel.Controls.Add(logoIhec);

            // Book Search Sub-Title (Centered, Larger, and Underlined)
            Label lblBookSearchTitle = new Label();
            lblBookSearchTitle.Text = "Book Search";
            lblBookSearchTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold | FontStyle.Underline);
            lblBookSearchTitle.ForeColor = Color.White;
            lblBookSearchTitle.AutoSize = true;
            lblBookSearchTitle.Location = new Point((bookSearchPanel.Width - lblBookSearchTitle.Width) / 2, 20);
            bookSearchPanel.Controls.Add(lblBookSearchTitle);

            // Input Field (Right)
            Label lblBibId = new Label();
            lblBibId.Text = "BIBID";
            lblBibId.Font = new Font("Segoe UI", 12);
            lblBibId.AutoSize = true;
            lblBibId.Location = new Point(120, 60);
            bookSearchPanel.Controls.Add(lblBibId);

            TextBox txtBibId = new TextBox();
            txtBibId.Text = "";
            txtBibId.Font = new Font("Segoe UI", 12);
            txtBibId.Size = new Size(200, 30);
            txtBibId.Location = new Point(120, 90);
            bookSearchPanel.Controls.Add(txtBibId);

            // Search Button (Bottom Right, Resized)
            Button btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Font = new Font("Segoe UI", 12);
            btnSearch.Size = new Size(120, 40); // Agrandi pour correspondre à la capture
            btnSearch.Location = new Point(220, 130); // Ajusté pour être mieux aligné
            btnSearch.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Search' en cours de développement.");
            };
            bookSearchPanel.Controls.Add(btnSearch);

            // Adjust positions when the form is resized
            this.Resize += (s, e) =>
            {
                titlePanel.Location = new Point((this.ClientSize.Width - 1400) / 2, (this.ClientSize.Height - 200) / 2 - 250);
                lblTitre.Location = new Point((titlePanel.Width - lblTitre.Width) / 2, (titlePanel.Height - lblTitre.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 800) / 2, (this.ClientSize.Height - 50) / 2 - 50);
                bookSearchPanel.Location = new Point((this.ClientSize.Width - 400) / 2, (this.ClientSize.Height - 150) / 2 + 150);
                lblBookSearchTitle.Location = new Point((bookSearchPanel.Width - lblBookSearchTitle.Width) / 2, 20);
            };

            // Lier l'événement Load
            this.Load += new EventHandler(FormBookSearch_Load);
        }

        private void FormBookSearch_Load(object sender, EventArgs e)
        {
            // Initialisation déjà dans le constructeur, donc laisser vide
        }
    }
}