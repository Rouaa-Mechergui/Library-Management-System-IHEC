using System;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Système de Gestion de Bibliothèque - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.image_5; // Ton image de fond "Ghibli église"
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Logo IHEC (Top Left) ======
            PictureBox logoIhec = new PictureBox();
            logoIhec.Image = Properties.Resources.image_2; // Ton logo IHEC
            logoIhec.SizeMode = PictureBoxSizeMode.StretchImage;
            logoIhec.Size = new Size(100, 100);
            logoIhec.Location = new Point(20, 20);
            this.Controls.Add(logoIhec);

            // ====== Panel central (jaune semi-transparent) ======
            RoundedPanel centerPanel = new RoundedPanel();
            centerPanel.Size = new Size(400, 400);
            centerPanel.Location = new Point((this.ClientSize.Width - centerPanel.Width) / 2, 100);
            centerPanel.CornerRadius = 40; // Plus le nombre est élevé, plus l’arrondi est prononcé
            this.Controls.Add(centerPanel);


            // ====== Titre "Who am I ?" ======
            Label lblWhoAmI = new Label();
            lblWhoAmI.Text = "Who am I ?";
            lblWhoAmI.Font = new Font("Comic Sans MS", 36, FontStyle.Bold);
            lblWhoAmI.ForeColor = Color.FromArgb(30, 30, 30);
            lblWhoAmI.AutoSize = true;
            lblWhoAmI.Location = new Point((centerPanel.Width - TextRenderer.MeasureText(lblWhoAmI.Text, lblWhoAmI.Font).Width) / 2,20);
            centerPanel.Controls.Add(lblWhoAmI);

            // ====== Étudiant Button ======
            RoundedButton btnStudent = new RoundedButton();
            btnStudent.Text = "Etudiant";
            btnStudent.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnStudent.Size = new Size(300, 60);
            btnStudent.Location = new Point((centerPanel.Width - btnStudent.Width) / 2, lblWhoAmI.Bottom + 30);
            btnStudent.BackgroundColor = Color.FromArgb(255, 223, 120); // Un jaune doux et chaleureux
            btnStudent.BackColor = Color.Gold;
            btnStudent.FlatStyle = FlatStyle.Flat;
            btnStudent.FlatAppearance.BorderSize = 0;
            btnStudent.Image = Properties.Resources.image_3; // 🎓 (étudiant)
            btnStudent.ImageAlign = ContentAlignment.MiddleLeft;
            btnStudent.TextAlign = ContentAlignment.MiddleCenter;
            btnStudent.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStudent.Cursor = Cursors.Hand;
            btnStudent.Click += (s, e) =>
            {
                FormConnexionEtudiant formConnexionEtudiant = new FormConnexionEtudiant();
                formConnexionEtudiant.Show();
                this.Hide();
            };
            centerPanel.Controls.Add(btnStudent);

            // ====== Admin Button ======
            RoundedButton btnAdmin = new RoundedButton();
            btnAdmin.Text = "Admin";
            btnAdmin.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnAdmin.Size = new Size(300, 60);
            btnAdmin.Location = new Point((centerPanel.Width - btnAdmin.Width) / 2, btnStudent.Bottom + 20);
            btnAdmin.BackgroundColor = Color.FromArgb(255, 223, 120); // Un jaune doux et chaleureux
            btnAdmin.BackColor = Color.Gold;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.FlatAppearance.BorderSize = 0;
            btnAdmin.Image = Properties.Resources.image_4; // 👤⚙️ (admin)
            btnAdmin.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdmin.TextAlign = ContentAlignment.MiddleCenter;
            btnAdmin.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdmin.Cursor = Cursors.Hand;
            btnAdmin.Click += (s, e) =>
            {
                FormConnexion formConnexion = new FormConnexion();
                formConnexion.Show();
                this.Hide();
            };
            centerPanel.Controls.Add(btnAdmin);
            // ====== Bibliothécaire Button ======
            RoundedButton btnBiblio = new RoundedButton();
            btnBiblio.Text = "Bibliothécaire";
            btnBiblio.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnBiblio.Size = new Size(300, 60);
            btnBiblio.Location = new Point((centerPanel.Width - btnBiblio.Width) / 2, btnAdmin.Bottom + 20);
            btnBiblio.BackgroundColor = Color.FromArgb(255, 223, 120); // Un jaune doux et chaleureux
            btnBiblio.BackColor = Color.Gold;
            btnBiblio.FlatStyle = FlatStyle.Flat;
            btnBiblio.FlatAppearance.BorderSize = 0;
            btnBiblio.Image = Properties.Resources.image_4; // Tu peux utiliser la même icône que l'admin ou une autre
            btnBiblio.ImageAlign = ContentAlignment.MiddleLeft;
            btnBiblio.TextAlign = ContentAlignment.MiddleCenter;
            btnBiblio.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBiblio.Cursor = Cursors.Hand;
            btnBiblio.Click += (s, e) =>
            {
                FormConnexion formConnexion = new FormConnexion(); // Même interface que l'admin
                formConnexion.Show();
                this.Hide();
            };
            centerPanel.Controls.Add(btnBiblio);

            // ====== Ajuster au redimensionnement ======
            this.Resize += (s, e) =>
            {
                centerPanel.Location = new Point((this.ClientSize.Width - centerPanel.Width) / 2, (this.ClientSize.Height - centerPanel.Height) / 2);
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Vide car toute l'initialisation est faite dans le constructeur
        }
    }
}
