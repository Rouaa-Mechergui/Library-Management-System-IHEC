using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormWishlist : Form
    {
        private readonly int _userId;

        private Panel panelContent;
        private DataGridView dgvWishlist;
        private TextBox txtTitre, txtAuteur;
        private Button btnAjouter, btnSupprimer, btnExit;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(
            IntPtr hWnd, int msg, IntPtr wParam,
            [MarshalAs(UnmanagedType.LPTStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        public FormWishlist(int userId)
        {
            InitializeComponent();
            _userId = userId;
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // ==== Fenêtre principale ====
            this.Text = "Wishlist - Student";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackgroundImage = Properties.Resources.image_10;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.BackColor = Color.White;

            // ==== Panel semi-transparent ====
            panelContent = new Panel
            {
                Size = new Size(1000, 600),
                BackColor = Color.FromArgb(220, 255, 255, 255),
                Location = new Point(
                    (this.ClientSize.Width - 1000) / 2,
                    (this.ClientSize.Height - 600) / 2
                )
            };
            this.Controls.Add(panelContent);

            // ==== Bouton Déconnexion ====
            btnDeconnexion = new Button
            {
                Text = "Déconnexion",
                Size = new Size(120, 35),
                Location = new Point(this.ClientSize.Width - 140, 20),
                BackColor = Color.FromArgb(255, 204, 153),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnDeconnexion.Click += BtnDeconnexion_Click;
            this.Controls.Add(btnDeconnexion);

            // ==== DataGridView Wishlist ====
            dgvWishlist = new DataGridView
            {
                Size = new Size(900, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                Location = new Point((panelContent.Width - 900) / 2, 30)
            };
            panelContent.Controls.Add(dgvWishlist);

            // ==== TextBox Titre ====
            txtTitre = new TextBox
            {
                Width = 200,
                Font = new Font("Segoe UI", 10),
                Location = new Point(100, dgvWishlist.Bottom + 20)
            };
            SendMessage(txtTitre.Handle, EM_SETCUEBANNER, (IntPtr)1, "Titre");

            // ==== TextBox Auteur ====
            txtAuteur = new TextBox
            {
                Width = 200,
                Font = new Font("Segoe UI", 10),
                Location = new Point(txtTitre.Right + 20, dgvWishlist.Bottom + 20)
            };
            SendMessage(txtAuteur.Handle, EM_SETCUEBANNER, (IntPtr)1, "Auteur");

            // ==== Bouton Ajouter ====
            btnAjouter = new Button
            {
                Text = "Ajouter",
                Size = new Size(150, 40),
                Location = new Point(txtAuteur.Right + 20, dgvWishlist.Bottom + 20),
                BackColor = Color.Olive,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnAjouter.Click += (s, e) => AjouterWishlist();

            // ==== Bouton Supprimer ====
            btnSupprimer = new Button
            {
                Text = "Supprimer",
                Size = new Size(150, 40),
                Location = new Point(btnAjouter.Left, btnAjouter.Bottom + 15),
                BackColor = Color.Olive,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSupprimer.Click += (s, e) => SupprimerWishlist();

            // ==== Bouton Quitter ====
            btnExit = new Button
            {
                Text = "Retour",
                Size = new Size(150, 40),
                Location = new Point(btnSupprimer.Left, btnSupprimer.Bottom + 15),
                BackColor = Color.FromArgb(255, 204, 153),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnExit.Click += (s, e) =>
            {
                this.Hide();
                using (var dash = new FormStudentDashboard(_userId))
                    dash.ShowDialog();
                this.Close();
            };

            // Ajout des contrôles au panel
            panelContent.Controls.Add(txtTitre);
            panelContent.Controls.Add(txtAuteur);
            panelContent.Controls.Add(btnAjouter);
            panelContent.Controls.Add(btnSupprimer);
            panelContent.Controls.Add(btnExit);

            // ==== Charger la wishlist ====
            this.Load += (s, e) => ChargerWishlist();
            this.Resize += (s, e) => CenterContent();
        }

        private void CenterContent()
        {
            panelContent.Location = new Point(
                (this.ClientSize.Width - panelContent.Width) / 2,
                (this.ClientSize.Height - panelContent.Height) / 2
            );
            btnDeconnexion.Location = new Point(this.ClientSize.Width - 140, 20);
        }

        private void BtnDeconnexion_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var f = new FormConnexionEtudiant())
                f.ShowDialog();
            this.Close();
        }

        private void ChargerWishlist()
        {
            var dt = new DataTable();
            using (var cn = DbHelper.GetConnection())
            using (var da = new SqlDataAdapter(@"
                SELECT WishlistId, Titre, Auteur, DateAjout
                FROM dbo.Wishlist
                WHERE UserId = @user
                ORDER BY DateAjout DESC", cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@user", _userId);
                da.Fill(dt);
            }
            dgvWishlist.DataSource = dt;
            dgvWishlist.Columns["WishlistId"].Visible = false;
            dgvWishlist.Columns["Titre"].HeaderText = "Titre souhaité";
            dgvWishlist.Columns["Auteur"].HeaderText = "Auteur souhaité";
            dgvWishlist.Columns["DateAjout"].HeaderText = "Date d’ajout";
        }

        private void AjouterWishlist()
        {
            var titre = txtTitre.Text.Trim();
            var auteur = txtAuteur.Text.Trim();
            if (string.IsNullOrEmpty(titre) || string.IsNullOrEmpty(auteur))
            {
                MessageBox.Show("Titre et Auteur sont requis.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var cn = DbHelper.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.Wishlist(UserId, Titre, Auteur)
                    VALUES(@user, @titre, @auteur)";
                cmd.Parameters.AddWithValue("@user", _userId);
                cmd.Parameters.AddWithValue("@titre", titre);
                cmd.Parameters.AddWithValue("@auteur", auteur);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            txtTitre.Clear();
            txtAuteur.Clear();
            ChargerWishlist();
        }

        private void SupprimerWishlist()
        {
            if (dgvWishlist.CurrentRow == null) return;
            var id = (int)dgvWishlist.CurrentRow.Cells["WishlistId"].Value;
            using (var cn = DbHelper.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM dbo.Wishlist WHERE WishlistId = @id";
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            ChargerWishlist();
        }
        private void FormWishlist_Load(object sender, EventArgs e)
        {
            // ce handler peut rester vide
            // ou disparaître si vous n’en avez plus besoin
        }
    }
}
