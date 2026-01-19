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
    public partial class FormDataInfo : Form
    {
        public FormDataInfo()
        {
            InitializeComponent();
            this.Text = "Data Info - IHEC";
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

            Button btnSearchBooks = new Button();
            btnSearchBooks.Text = "Search books";
            btnSearchBooks.Font = new Font("Segoe UI", 12);
            btnSearchBooks.Size = new Size(150, 40);
            btnSearchBooks.Location = new Point(0, 5);
            btnSearchBooks.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Search books' en cours de développement.");
            };
            navPanel.Controls.Add(btnSearchBooks);

            Button btnViewDataInfo = new Button();
            btnViewDataInfo.Text = "View Data Info";
            btnViewDataInfo.Font = new Font("Segoe UI", 12);
            btnViewDataInfo.Size = new Size(150, 40);
            btnViewDataInfo.Location = new Point(160, 5);
            btnViewDataInfo.Click += (s, e) =>
            {
                MessageBox.Show("Vous êtes déjà sur la page 'View Data Info'.");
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

            // ====== Fine Details Pop-up Panel (Top Right) ======
            Panel fineDetailPopup = new Panel();
            fineDetailPopup.Size = new Size(200, 100);
            fineDetailPopup.Location = new Point(this.ClientSize.Width - 250, 50); // Top right
            fineDetailPopup.BackColor = Color.White;
            fineDetailPopup.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(fineDetailPopup);

            Label lblFineDetailTitle = new Label();
            lblFineDetailTitle.Text = "Fine Detail";
            lblFineDetailTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblFineDetailTitle.AutoSize = true;
            lblFineDetailTitle.Location = new Point(10, 10);
            fineDetailPopup.Controls.Add(lblFineDetailTitle);

            Label lblLateBy = new Label();
            lblLateBy.Text = "Late by 0 day";
            lblLateBy.Font = new Font("Segoe UI", 10);
            lblLateBy.AutoSize = true;
            lblLateBy.Location = new Point(10, 40);
            fineDetailPopup.Controls.Add(lblLateBy);

            Label lblTotalFine = new Label();
            lblTotalFine.Text = "Total fine = 0";
            lblTotalFine.Font = new Font("Segoe UI", 10);
            lblTotalFine.AutoSize = true;
            lblTotalFine.Location = new Point(10, 60);
            fineDetailPopup.Controls.Add(lblTotalFine);

            Button btnOk = new Button();
            btnOk.Text = "ok";
            btnOk.Font = new Font("Segoe UI", 8);
            btnOk.Size = new Size(40, 20);
            btnOk.Location = new Point(fineDetailPopup.Width - 50, fineDetailPopup.Height - 30);
            btnOk.Click += (s, e) =>
            {
                fineDetailPopup.Visible = false; // Masquer le pop-up
            };
            fineDetailPopup.Controls.Add(btnOk);

            // ====== Fine Details Panel (Centered Below Navigation) ======
            Panel fineDetailsPanel = new Panel();
            fineDetailsPanel.Size = new Size(500, 300);
            fineDetailsPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150); // Descendu comme dans les interfaces précédentes
            fineDetailsPanel.BackColor = Color.FromArgb(150, 0, 153, 153); // Cyan semi-transparent
            fineDetailsPanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(fineDetailsPanel);

            // Logo IHEC inside Fine Details Panel (Left)
            PictureBox logoIhec = new PictureBox();
            logoIhec.Image = Properties.Resources.image_2;
            logoIhec.SizeMode = PictureBoxSizeMode.StretchImage;
            logoIhec.Size = new Size(80, 80);
            logoIhec.Location = new Point(20, 20);
            fineDetailsPanel.Controls.Add(logoIhec);

            // Fine Details Sub-Title (Centered)
            Label lblFineDetailsTitle = new Label();
            lblFineDetailsTitle.Text = "Fine Details";
            lblFineDetailsTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold | FontStyle.Underline); // Gros, gras et souligné
            lblFineDetailsTitle.ForeColor = Color.White;
            lblFineDetailsTitle.AutoSize = true;
            lblFineDetailsTitle.Location = new Point((fineDetailsPanel.Width - lblFineDetailsTitle.Width) / 2, 20); // Centré
            fineDetailsPanel.Controls.Add(lblFineDetailsTitle);

            // Display Fields (Right)
            Label lblCustomerId = new Label();
            lblCustomerId.Text = "Customer Id";
            lblCustomerId.Font = new Font("Segoe UI", 12);
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(120, 60);
            fineDetailsPanel.Controls.Add(lblCustomerId);

            Label lblCustomerIdValue = new Label();
            lblCustomerIdValue.Text = "101";
            lblCustomerIdValue.Font = new Font("Segoe UI", 12);
            lblCustomerIdValue.Size = new Size(300, 30);
            lblCustomerIdValue.Location = new Point(120, 90);
            fineDetailsPanel.Controls.Add(lblCustomerIdValue);

            Label lblIssueDate = new Label();
            lblIssueDate.Text = "Issue Date :";
            lblIssueDate.Font = new Font("Segoe UI", 12);
            lblIssueDate.AutoSize = true;
            lblIssueDate.Location = new Point(120, 120);
            fineDetailsPanel.Controls.Add(lblIssueDate);

            Label lblIssueDateValue = new Label();
            lblIssueDateValue.Text = "12/12/2021";
            lblIssueDateValue.Font = new Font("Segoe UI", 12);
            lblIssueDateValue.Size = new Size(300, 30);
            lblIssueDateValue.Location = new Point(120, 150);
            fineDetailsPanel.Controls.Add(lblIssueDateValue);

            Label lblExpiryDate = new Label();
            lblExpiryDate.Text = "Expiry Date :";
            lblExpiryDate.Font = new Font("Segoe UI", 12);
            lblExpiryDate.AutoSize = true;
            lblExpiryDate.Location = new Point(120, 180);
            fineDetailsPanel.Controls.Add(lblExpiryDate);

            Label lblExpiryDateValue = new Label();
            lblExpiryDateValue.Text = "12/01/2022";
            lblExpiryDateValue.Font = new Font("Segoe UI", 12);
            lblExpiryDateValue.Size = new Size(300, 30);
            lblExpiryDateValue.Location = new Point(120, 210);
            fineDetailsPanel.Controls.Add(lblExpiryDateValue);

            // Search and Calculate Fine Buttons (Bottom)
            Button btnSearch = new Button();
            btnSearch.Text = "Search";
            btnSearch.Font = new Font("Segoe UI", 12);
            btnSearch.Size = new Size(100, 40);
            btnSearch.Location = new Point(120, 250);
            btnSearch.Click += (s, e) =>
            {
                MessageBox.Show("Fonctionnalité 'Search' en cours de développement.");
            };
            fineDetailsPanel.Controls.Add(btnSearch);

            Button btnCalculateFine = new Button();
            btnCalculateFine.Text = "Calculate fine";
            btnCalculateFine.Font = new Font("Segoe UI", 12);
            btnCalculateFine.Size = new Size(150, 40);
            btnCalculateFine.Location = new Point(320, 250);
            btnCalculateFine.Click += (s, e) =>
            {
                fineDetailPopup.Visible = true; // Afficher le pop-up
            };
            fineDetailsPanel.Controls.Add(btnCalculateFine);

            // Adjust positions when the form is resized
            this.Resize += (s, e) =>
            {
                titlePanel.Location = new Point((this.ClientSize.Width - 1400) / 2, (this.ClientSize.Height - 200) / 2 - 250);
                lblTitre.Location = new Point((titlePanel.Width - lblTitre.Width) / 2, (titlePanel.Height - lblTitre.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 800) / 2, (this.ClientSize.Height - 50) / 2 - 50);
                fineDetailsPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 300) / 2 + 150);
                fineDetailPopup.Location = new Point(this.ClientSize.Width - 250, 50);
            };
        }

        private void FormDataInfo_Load(object sender, EventArgs e)
        {
            // Laisser vide car l'initialisation est déjà dans le constructeur
        }
    }
}
