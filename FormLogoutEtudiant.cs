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
    public partial class FormLogoutEtudiant: Form
    {
        public FormLogoutEtudiant()
        {
            InitializeComponent();
            this.Text = "Déconnexion - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.biblio;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Logo IHEC (Top Center) ======
            PictureBox logoIhec = new PictureBox();
            logoIhec.Image = Properties.Resources.image_2;
            logoIhec.SizeMode = PictureBoxSizeMode.StretchImage;
            logoIhec.Size = new Size(100, 100);
            logoIhec.Location = new Point((this.ClientSize.Width - 100) / 2, 20);
            this.Controls.Add(logoIhec);

            // ====== Title Panel (Center) ======
            Panel titlePanel = new Panel();
            titlePanel.Size = new Size(700, 100);
            titlePanel.Location = new Point((this.ClientSize.Width - 700) / 2, 130);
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
            navPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 240);
            navPanel.BackColor = Color.Transparent;
            this.Controls.Add(navPanel);

            // Navigation Buttons
            Button btnAddBooks = new Button();
            btnAddBooks.Text = "Ajouter des livres";
            btnAddBooks.Font = new Font("Segoe UI", 12);
            btnAddBooks.Size = new Size(120, 40);
            btnAddBooks.Location = new Point(10, 10);
            btnAddBooks.BackColor = Color.FromArgb(0, 64, 128);
            btnAddBooks.ForeColor = Color.White;
            btnAddBooks.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnAddBooks);

            Button btnBookSearch = new Button();
            btnBookSearch.Text = "Recherche de livre";
            btnBookSearch.Font = new Font("Segoe UI", 12);
            btnBookSearch.Size = new Size(120, 40);
            btnBookSearch.Location = new Point(140, 10);
            btnBookSearch.BackColor = Color.FromArgb(0, 64, 128);
            btnBookSearch.ForeColor = Color.White;
            btnBookSearch.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnBookSearch);

            Button btnBookUpdate = new Button();
            btnBookUpdate.Text = "Mise à jour de livre";
            btnBookUpdate.Font = new Font("Segoe UI", 12);
            btnBookUpdate.Size = new Size(120, 40);
            btnBookUpdate.Location = new Point(270, 10);
            btnBookUpdate.BackColor = Color.FromArgb(0, 64, 128);
            btnBookUpdate.ForeColor = Color.White;
            btnBookUpdate.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnBookUpdate);

            Button btnViewOrder = new Button();
            btnViewOrder.Text = "Voir les commandes";
            btnViewOrder.Font = new Font("Segoe UI", 12);
            btnViewOrder.Size = new Size(120, 40);
            btnViewOrder.Location = new Point(400, 10);
            btnViewOrder.BackColor = Color.FromArgb(0, 64, 128);
            btnViewOrder.ForeColor = Color.White;
            btnViewOrder.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnViewOrder);

            // ====== Sign Out Button (Centered Below Navigation) ======
            Panel signOutPanel = new Panel();
            signOutPanel.Size = new Size(200, 60);
            signOutPanel.Location = new Point((this.ClientSize.Width - 200) / 2, (this.ClientSize.Height - 60) / 2);
            signOutPanel.BackColor = Color.Transparent;
            this.Controls.Add(signOutPanel);

            Button btnSignOut = new Button();
            btnSignOut.Text = "← Sign Out"; // Utilisation d'une flèche textuelle pour représenter l'icône
            btnSignOut.Font = new Font("Segoe UI", 12);
            btnSignOut.Size = new Size(180, 40);
            btnSignOut.Location = new Point(10, 10);
            btnSignOut.BackColor = Color.FromArgb(0, 64, 128);
            btnSignOut.ForeColor = Color.White;
            btnSignOut.FlatStyle = FlatStyle.Flat;
            signOutPanel.Controls.Add(btnSignOut);

            // Adjust positions when the form is resized
            this.Resize += (s, e) =>
            {
                logoIhec.Location = new Point((this.ClientSize.Width - 100) / 2, 20);
                titlePanel.Location = new Point((this.ClientSize.Width - 700) / 2, 130);
                lblTitle.Location = new Point((titlePanel.Width - lblTitle.Width) / 2, (titlePanel.Height - lblTitle.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 240);
                signOutPanel.Location = new Point((this.ClientSize.Width - 200) / 2, (this.ClientSize.Height - 60) / 2);
            };
        }

        private void FormLogoutEtudiant_Load(object sender, EventArgs e)
        {
            // Laisser vide car l'initialisation est dans le constructeur
        }
    }
}