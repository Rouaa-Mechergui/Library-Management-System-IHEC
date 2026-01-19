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
    public partial class FormReturnBook : Form
    {
        public FormReturnBook()
        {
            InitializeComponent();
            this.Text = "Return Book - IHEC";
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

            Button btnBookSearch = new Button();
            btnBookSearch.Text = "Book Search";
            btnBookSearch.Font = new Font("Segoe UI", 12);
            btnBookSearch.Size = new Size(150, 40);
            btnBookSearch.Location = new Point(0, 5);
            btnBookSearch.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Book Search' en cours de développement.");
            };
            navPanel.Controls.Add(btnBookSearch);

            Button btnViewDataInfo = new Button();
            btnViewDataInfo.Text = "View Data Info";
            btnViewDataInfo.Font = new Font("Segoe UI", 12);
            btnViewDataInfo.Size = new Size(150, 40);
            btnViewDataInfo.Location = new Point(160, 5);
            btnViewDataInfo.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'View Data Info' en cours de développement.");
            };
            navPanel.Controls.Add(btnViewDataInfo);

            Button btnReturnBook = new Button();
            btnReturnBook.Text = "Return Book";
            btnReturnBook.Font = new Font("Segoe UI", 12);
            btnReturnBook.Size = new Size(150, 40);
            btnReturnBook.Location = new Point(320, 5);
            btnReturnBook.Click += (s, e) =>
            {
                MessageBox.Show("Vous êtes déjà sur la page 'Return Book'.");
            };
            navPanel.Controls.Add(btnReturnBook);

            Button btnPlaceOrder = new Button();
            btnPlaceOrder.Text = "Place Order";
            btnPlaceOrder.Font = new Font("Segoe UI", 12);
            btnPlaceOrder.Size = new Size(150, 40);
            btnPlaceOrder.Location = new Point(480, 5);
            btnPlaceOrder.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Place Order' en cours de développement.");
            };
            navPanel.Controls.Add(btnPlaceOrder);

            Button btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Font = new Font("Segoe UI", 12);
            btnLogout.Size = new Size(150, 40);
            btnLogout.Location = new Point(640, 5);
            btnLogout.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Logout' en cours de développement.");
            };
            navPanel.Controls.Add(btnLogout);

            // ====== Return Book Panel (Centered Below Navigation) ======
            Panel returnBookPanel = new Panel();
            returnBookPanel.Size = new Size(500, 300);
            returnBookPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150); // Descendu comme dans les interfaces précédentes
            returnBookPanel.BackColor = Color.FromArgb(150, 0, 153, 153); // Cyan semi-transparent
            returnBookPanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(returnBookPanel);

            // Logo IHEC inside Return Book Panel (Left)
            PictureBox logoIhec = new PictureBox();
            logoIhec.Image = Properties.Resources.image_2;
            logoIhec.SizeMode = PictureBoxSizeMode.StretchImage;
            logoIhec.Size = new Size(80, 80);
            logoIhec.Location = new Point(20, 20);
            returnBookPanel.Controls.Add(logoIhec);

            // Return Book Sub-Title (Centered)
            Label lblReturnBookTitle = new Label();
            lblReturnBookTitle.Text = "Return Book";
            lblReturnBookTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold | FontStyle.Underline); // Gros, gras et souligné
            lblReturnBookTitle.ForeColor = Color.White;
            lblReturnBookTitle.AutoSize = true;
            lblReturnBookTitle.Location = new Point((returnBookPanel.Width - lblReturnBookTitle.Width) / 2, 20); // Centré
            returnBookPanel.Controls.Add(lblReturnBookTitle);

            // Display Fields (Right)
            Label lblEtudiantId = new Label();
            lblEtudiantId.Text = "Etudiant ID";
            lblEtudiantId.Font = new Font("Segoe UI", 12);
            lblEtudiantId.AutoSize = true;
            lblEtudiantId.Location = new Point(120, 60);
            returnBookPanel.Controls.Add(lblEtudiantId);

            Label lblEtudiantIdValue = new Label();
            lblEtudiantIdValue.Text = "101";
            lblEtudiantIdValue.Font = new Font("Segoe UI", 12);
            lblEtudiantIdValue.Size = new Size(300, 30);
            lblEtudiantIdValue.Location = new Point(120, 90);
            returnBookPanel.Controls.Add(lblEtudiantIdValue);

            Label lblNameValue = new Label();
            lblNameValue.Text = "Joseph";
            lblNameValue.Font = new Font("Segoe UI", 12);
            lblNameValue.Size = new Size(300, 30);
            lblNameValue.Location = new Point(120, 150);
            returnBookPanel.Controls.Add(lblNameValue);

            // Return Button (Bottom Right)
            Button btnReturn = new Button();
            btnReturn.Text = "Return";
            btnReturn.Font = new Font("Segoe UI", 12);
            btnReturn.Size = new Size(100, 40);
            btnReturn.Location = new Point(320, 250);
            btnReturn.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Return' en cours de développement.");
            };
            returnBookPanel.Controls.Add(btnReturn);

            // Adjust positions when the form is resized
            this.Resize += (s, e) =>
            {
                titlePanel.Location = new Point((this.ClientSize.Width - 1400) / 2, (this.ClientSize.Height - 200) / 2 - 250);
                lblTitre.Location = new Point((titlePanel.Width - lblTitre.Width) / 2, (titlePanel.Height - lblTitre.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 800) / 2, (this.ClientSize.Height - 50) / 2 - 50);
                returnBookPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150);
            };
        }

        private void FormReturnBook_Load(object sender, EventArgs e)
        {
            // Laisser vide car l'initialisation est déjà dans le constructeur
        }
    }
}
