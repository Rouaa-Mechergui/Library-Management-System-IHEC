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
    public partial class FormBookSearchStudent : Form
    {
        public FormBookSearchStudent()
        {
            InitializeComponent();
            this.Text = "Book Search Student - IHEC";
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

            Button btnBooksSearch = new Button();
            btnBooksSearch.Text = "Books Search";
            btnBooksSearch.Font = new Font("Segoe UI", 12);
            btnBooksSearch.Size = new Size(150, 40);
            btnBooksSearch.Location = new Point(0, 5);
            btnBooksSearch.Click += (s, e) =>
            {
                MessageBox.Show("Vous êtes déjà sur la page 'Books Search'.");
            };
            navPanel.Controls.Add(btnBooksSearch);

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
                MessageBox.Show("Fonctionnalité 'Return Book' en cours de développement.");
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

            // ====== Book Search Panel (Centered Below Navigation) ======
            Panel bookSearchPanel = new Panel();
            bookSearchPanel.Size = new Size(500, 300);
            bookSearchPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150); // Descendu comme dans les interfaces précédentes
            bookSearchPanel.BackColor = Color.FromArgb(150, 0, 153, 153); // Cyan semi-transparent
            bookSearchPanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(bookSearchPanel);

            // Book Search Sub-Title (Centered)
            Label lblBookSearchTitle = new Label();
            lblBookSearchTitle.Text = "Books Search";
            lblBookSearchTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold | FontStyle.Underline); // Gros, gras et souligné
            lblBookSearchTitle.ForeColor = Color.White;
            lblBookSearchTitle.AutoSize = true;
            lblBookSearchTitle.Location = new Point((bookSearchPanel.Width - lblBookSearchTitle.Width) / 2, 20); // Centré
            bookSearchPanel.Controls.Add(lblBookSearchTitle);

            // Display Fields (Left)
            Label lblBibId = new Label();
            lblBibId.Text = "BIBID";
            lblBibId.Font = new Font("Segoe UI", 12);
            lblBibId.AutoSize = true;
            lblBibId.Location = new Point(120, 60);
            bookSearchPanel.Controls.Add(lblBibId);

            Label lblBibIdValue = new Label();
            lblBibIdValue.Text = "441520";
            lblBibIdValue.Font = new Font("Segoe UI", 12);
            lblBibIdValue.Size = new Size(300, 30);
            lblBibIdValue.Location = new Point(120, 90);
            bookSearchPanel.Controls.Add(lblBibIdValue);

            Label lblItemId = new Label();
            lblItemId.Text = "ITEMID";
            lblItemId.Font = new Font("Segoe UI", 12);
            lblItemId.AutoSize = true;
            lblItemId.Location = new Point(120, 120);
            bookSearchPanel.Controls.Add(lblItemId);

            Label lblItemIdValue = new Label();
            lblItemIdValue.Text = "20399446";
            lblItemIdValue.Font = new Font("Segoe UI", 12);
            lblItemIdValue.Size = new Size(300, 30);
            lblItemIdValue.Location = new Point(120, 150);
            bookSearchPanel.Controls.Add(lblItemIdValue);

            Label lblCodeBarre = new Label();
            lblCodeBarre.Text = "Code barre";
            lblCodeBarre.Font = new Font("Segoe UI", 12);
            lblCodeBarre.AutoSize = true;
            lblCodeBarre.Location = new Point(120, 180);
            bookSearchPanel.Controls.Add(lblCodeBarre);

            Label lblCodeBarreValue = new Label();
            lblCodeBarreValue.Text = "'046200019198'";
            lblCodeBarreValue.Font = new Font("Segoe UI", 12);
            lblCodeBarreValue.Size = new Size(300, 30);
            lblCodeBarreValue.Location = new Point(120, 210);
            bookSearchPanel.Controls.Add(lblCodeBarreValue);

            Label lblDCreation = new Label();
            lblDCreation.Text = "D.CREATION";
            lblDCreation.Font = new Font("Segoe UI", 12);
            lblDCreation.AutoSize = true;
            lblDCreation.Location = new Point(120, 240);
            bookSearchPanel.Controls.Add(lblDCreation);

            Label lblDCreationValue = new Label();
            lblDCreationValue.Text = "01/08/2011";
            lblDCreationValue.Font = new Font("Segoe UI", 12);
            lblDCreationValue.Size = new Size(300, 30);
            lblDCreationValue.Location = new Point(120, 270);
            bookSearchPanel.Controls.Add(lblDCreationValue);

            Label lblInventaire = new Label();
            lblInventaire.Text = "Inventaire";
            lblInventaire.Font = new Font("Segoe UI", 12);
            lblInventaire.AutoSize = true;
            lblInventaire.Location = new Point(120, 300);
            bookSearchPanel.Controls.Add(lblInventaire);

            Label lblInventaireValue = new Label();
            lblInventaireValue.Text = "inv. 13239 (4)";
            lblInventaireValue.Font = new Font("Segoe UI", 12);
            lblInventaireValue.Size = new Size(300, 30);
            lblInventaireValue.Location = new Point(120, 330);
            bookSearchPanel.Controls.Add(lblInventaireValue);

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
            bookSearchPanel.Controls.Add(btnSearch);

            // ====== DataGridView (Below Book Search Panel) ======
            DataGridView dataGridView = new DataGridView();
            dataGridView.Size = new Size(900, 100);
            dataGridView.Location = new Point((this.ClientSize.Width - 900) / 2, (this.ClientSize.Height - 50) / 2 + 250); // Placé en dessous du panel principal
            dataGridView.BackgroundColor = Color.White;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(dataGridView);

            // Define columns
            dataGridView.Columns.Add("BIBID", "BIBID");
            dataGridView.Columns.Add("ITEMID", "ITEMID");
            dataGridView.Columns.Add("CodeBarre", "Code barre");
            dataGridView.Columns.Add("DCreation", "D.CREATION");
            dataGridView.Columns.Add("DModif", "D.MODIF");
            dataGridView.Columns.Add("Cote", "Cote");
            dataGridView.Columns.Add("Inventaire", "Inventaire");

            // Add sample data
            dataGridView.Rows.Add("441520", "20399446", "019198'", "01/08/2011", "01/08/2011", "REI 189(5)", "inv. 13239 (4)");

            // Adjust column widths
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                column.Width = 120;
            }

            // Adjust positions when the form is resized
            this.Resize += (s, e) =>
            {
                titlePanel.Location = new Point((this.ClientSize.Width - 1400) / 2, (this.ClientSize.Height - 200) / 2 - 250);
                lblTitre.Location = new Point((titlePanel.Width - lblTitre.Width) / 2, (titlePanel.Height - lblTitre.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 800) / 2, (this.ClientSize.Height - 50) / 2 - 50);
                bookSearchPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150);
                dataGridView.Location = new Point((this.ClientSize.Width - 900) / 2, (this.ClientSize.Height - 50) / 2 + 250);
            };
        }

        private void FormBookSearchStudent_Load(object sender, EventArgs e)
        {
            // Laisser vide car l'initialisation est déjà dans le constructeur
        }
    }
}
