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
    public partial class FormBookView : Form
    {
        public FormBookView()
        {
            InitializeComponent();
            this.Text = "View Order - IHEC";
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
                MessageBox.Show("Fonctionnalité 'Book Update' en cours de développement.");
            };
            navPanel.Controls.Add(btnBookUpdate);

            Button btnViewOrder = new Button();
            btnViewOrder.Text = "View Order";
            btnViewOrder.Font = new Font("Segoe UI", 12);
            btnViewOrder.Size = new Size(150, 40);
            btnViewOrder.Location = new Point(480, 5);
            btnViewOrder.Click += (s, e) =>
            {
                MessageBox.Show("Vous êtes déjà sur la page 'View Order'.");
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

            // ====== View Order Panel (Centered Below Navigation) ======
            Panel viewOrderPanel = new Panel();
            viewOrderPanel.Size = new Size(500, 300);
            viewOrderPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150); // Descendu comme dans les interfaces précédentes
            viewOrderPanel.BackColor = Color.FromArgb(150, 0, 153, 153); // Cyan semi-transparent
            viewOrderPanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(viewOrderPanel);

            // Logo IHEC inside View Order Panel (Left)
            PictureBox logoIhec = new PictureBox();
            logoIhec.Image = Properties.Resources.image_2;
            logoIhec.SizeMode = PictureBoxSizeMode.StretchImage;
            logoIhec.Size = new Size(80, 80);
            logoIhec.Location = new Point(20, 20);
            viewOrderPanel.Controls.Add(logoIhec);

            // View Order Sub-Title (Centered)
            Label lblViewOrderTitle = new Label();
            lblViewOrderTitle.Text = "View Order";
            lblViewOrderTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold | FontStyle.Underline); // Gros, gras et souligné
            lblViewOrderTitle.ForeColor = Color.White;
            lblViewOrderTitle.AutoSize = true;
            lblViewOrderTitle.Location = new Point((viewOrderPanel.Width - lblViewOrderTitle.Width) / 2, 20); // Centré
            viewOrderPanel.Controls.Add(lblViewOrderTitle);

            // Display Fields (Right)
            Label lblBibId = new Label();
            lblBibId.Text = "BIBID";
            lblBibId.Font = new Font("Segoe UI", 12);
            lblBibId.AutoSize = true;
            lblBibId.Location = new Point(120, 60);
            viewOrderPanel.Controls.Add(lblBibId);

            Label lblBibIdValue = new Label();
            lblBibIdValue.Text = "441520";
            lblBibIdValue.Font = new Font("Segoe UI", 12);
            lblBibIdValue.Size = new Size(300, 30);
            lblBibIdValue.Location = new Point(120, 90);
            viewOrderPanel.Controls.Add(lblBibIdValue);

            Label lblItemId = new Label();
            lblItemId.Text = "ITEMID";
            lblItemId.Font = new Font("Segoe UI", 12);
            lblItemId.AutoSize = true;
            lblItemId.Location = new Point(120, 120);
            viewOrderPanel.Controls.Add(lblItemId);

            Label lblItemIdValue = new Label();
            lblItemIdValue.Text = "20399446";
            lblItemIdValue.Font = new Font("Segoe UI", 12);
            lblItemIdValue.Size = new Size(300, 30);
            lblItemIdValue.Location = new Point(120, 150);
            viewOrderPanel.Controls.Add(lblItemIdValue);

            Label lblCodeBarre = new Label();
            lblCodeBarre.Text = "Code barre";
            lblCodeBarre.Font = new Font("Segoe UI", 12);
            lblCodeBarre.AutoSize = true;
            lblCodeBarre.Location = new Point(120, 180);
            viewOrderPanel.Controls.Add(lblCodeBarre);

            Label lblCodeBarreValue = new Label();
            lblCodeBarreValue.Text = "'046200019198'";
            lblCodeBarreValue.Font = new Font("Segoe UI", 12);
            lblCodeBarreValue.Size = new Size(300, 30);
            lblCodeBarreValue.Location = new Point(120, 210);
            viewOrderPanel.Controls.Add(lblCodeBarreValue);

            Label lblDCreation = new Label();
            lblDCreation.Text = "D.CREATION";
            lblDCreation.Font = new Font("Segoe UI", 12);
            lblDCreation.AutoSize = true;
            lblDCreation.Location = new Point(120, 240);
            viewOrderPanel.Controls.Add(lblDCreation);

            Label lblDCreationValue = new Label();
            lblDCreationValue.Text = "01/08/2011";
            lblDCreationValue.Font = new Font("Segoe UI", 12);
            lblDCreationValue.Size = new Size(300, 30);
            lblDCreationValue.Location = new Point(120, 270);
            viewOrderPanel.Controls.Add(lblDCreationValue);

            Label lblInventaire = new Label();
            lblInventaire.Text = "Inventaire";
            lblInventaire.Font = new Font("Segoe UI", 12);
            lblInventaire.AutoSize = true;
            lblInventaire.Location = new Point(120, 300);
            viewOrderPanel.Controls.Add(lblInventaire);

            Label lblInventaireValue = new Label();
            lblInventaireValue.Text = "inv. 13239 (4)";
            lblInventaireValue.Font = new Font("Segoe UI", 12);
            lblInventaireValue.Size = new Size(300, 30);
            lblInventaireValue.Location = new Point(120, 330);
            viewOrderPanel.Controls.Add(lblInventaireValue);

            // Search Button (Bottom Left)
            Button btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Font = new Font("Segoe UI", 12);
            btnSearch.Size = new Size(100, 40);
            btnSearch.Location = new Point(120, 370);
            btnSearch.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Search' en cours de développement.");
            };
            viewOrderPanel.Controls.Add(btnSearch);

            // Total Number of Order Label (Bottom Right)
            Label lblTotalOrder = new Label();
            lblTotalOrder.Text = "TOTAL NUMBER OF ORDER = 0";
            lblTotalOrder.Font = new Font("Segoe UI", 12);
            lblTotalOrder.AutoSize = true;
            lblTotalOrder.Location = new Point(320, 370);
            viewOrderPanel.Controls.Add(lblTotalOrder);

            // Adjust positions when the form is resized
            this.Resize += (s, e) =>
            {
                titlePanel.Location = new Point((this.ClientSize.Width - 1400) / 2, (this.ClientSize.Height - 200) / 2 - 250);
                lblTitre.Location = new Point((titlePanel.Width - lblTitre.Width) / 2, (titlePanel.Height - lblTitre.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 800) / 2, (this.ClientSize.Height - 50) / 2 - 50);
                viewOrderPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150);
            };
        }

        private void FormBookView_Load(object sender, EventArgs e)
        {
            // Laisser vide car l'initialisation est déjà dans le constructeur
        }
    }
}