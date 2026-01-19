using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormAdminwhish : Form
    {
        private DataGridView dgvAdminWishlist;
        private Panel titlePanel;
        private Label lblTitre;
        private Panel navPanel;
        private Button btnDeconnexion;
      
        private Button btnAddToCatalog;
        // Votre grille et panel d’ajout
        private Panel pnlAjout;
        public FormAdminwhish()
        {
            InitializeComponent();

            // ==== TEMPLATE COMMUN ====
            Text = "Votre Wishlist - IHEC";
            WindowState = FormWindowState.Maximized;
            BackColor = Color.White;
            BackgroundImage = Properties.Resources.biblio;
            BackgroundImageLayout = ImageLayout.Stretch;

            // 1) Header
            titlePanel = new Panel
            {
                Size = new Size(1400, 200),
                BackColor = Color.FromArgb(150, 0, 102, 204),
                BorderStyle = BorderStyle.None
            };
            Controls.Add(titlePanel);

            lblTitre = new Label
            {
                Text = "Système de Gestion de Bibliothèque\nIHEC",
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true
            };
            titlePanel.Controls.Add(lblTitre);

            // 2) Nav + Retour
            navPanel = new Panel { Size = new Size(800, 50), BackColor = Color.Transparent };
            Controls.Add(navPanel);
            btnDeconnexion = new Button { Text = "Retour", Size = new Size(100, 30) };
            btnDeconnexion.Click += (s, e) => {
                Hide();
                using (var dash = new FormDashboard()) dash.ShowDialog();
                Close();
            };
            navPanel.Controls.Add(btnDeconnexion);

            // 3) Grille + panel d’ajout
            InitWishlistGrid();

            // 4) Positionnement dynamique
            Load += (s, e) => { ChargerAdminWishlist(); PositionnerTousLesControles(); };
            Resize += (s, e) => PositionnerTousLesControles();
        }



        private void FormAdminwhish_Load(object sender, EventArgs e)
        {
            ChargerAdminWishlist();

        }
        private void InitWishlistGrid()
        {
            // Votre DataGridView
            dgvAdminWishlist = new DataGridView
            {
                Size = new Size(800, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            Controls.Add(dgvAdminWishlist);

            // Votre panel d’ajout
            pnlAjout = new Panel
            {
                Size = new Size(800, 100),
                BackColor = Color.Transparent
            };
            Controls.Add(pnlAjout);

            // Bouton “Ajouter au catalogue”
            btnAddToCatalog = new Button
            {
                Text = "Ajouter livre",
                Size = new Size(120, 30),
                Location = new Point(650, 35)  // relative à pnlAjout
            };
            btnAddToCatalog.Click += BtnAddToCatalog_Click;

            // On ajoute simplement ce bouton au panel d’ajout
            pnlAjout.Controls.Add(btnAddToCatalog);
        }
        private void BtnAddToCatalog_Click(object sender, EventArgs e)
        {
            // 1) Vérifier sélection
            if (dgvAdminWishlist.CurrentRow == null) return;

            var row = dgvAdminWishlist.CurrentRow;
            int wishId = (int)row.Cells["WishlistId"].Value;
            string titre = row.Cells["Titre"].Value.ToString();
            string auteur = row.Cells["Auteur"].Value.ToString();

            // 2) Ouvrir le form d’ajout en pré-remplissant
            using (var f = new FormAddBooks(titre, auteur))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    // 3) Si OK, on supprime l’entrée de la wishlist
                    using (var cn = DbHelper.GetConnection())
                    using (var cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM dbo.Wishlist WHERE WishlistId = @id";
                        cmd.Parameters.AddWithValue("@id", wishId);
                        cn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    // et on rafraîchit la grille
                    ChargerAdminWishlist();
                }
            }
        }
        private void PositionnerTousLesControles()
        {
            // 1) Header
            titlePanel.Location = new Point((ClientSize.Width - titlePanel.Width) / 2, 20);
            lblTitre.Location = new Point(
                (titlePanel.Width - lblTitre.Width) / 2,
                (titlePanel.Height - lblTitre.Height) / 2
            );

            // 2) Nav juste sous
            navPanel.Location = new Point(
                (ClientSize.Width - navPanel.Width) / 2,
                 titlePanel.Bottom + 10
            );

            // 3) Grille sous nav
            dgvAdminWishlist.Location = new Point(
                (ClientSize.Width - dgvAdminWishlist.Width) / 2,
                 navPanel.Bottom + 10
            );

            // 4) Panel d’ajout sous la grille
            pnlAjout.Location = new Point(
                (ClientSize.Width - pnlAjout.Width) / 2,
                 dgvAdminWishlist.Bottom + 10
            );
        }
        private void ChargerAdminWishlist()
        {
            var dt = new DataTable();
            using (var cn = DbHelper.GetConnection())
            using (var da = new SqlDataAdapter(@"
            SELECT
              w.WishlistId,
              u.Email      AS [Utilisateur],
              w.Titre      AS [Titre],
              w.Auteur     AS [Auteur],
              w.DateAjout  AS [Date d’ajout]
            FROM dbo.Wishlist w
            JOIN dbo.[MembershipUser] u ON w.UserId = u.UserId
            ORDER BY w.DateAjout DESC", cn))
            {
                da.Fill(dt);
            }

            dgvAdminWishlist.DataSource = dt;
            dgvAdminWishlist.Columns["WishlistId"].Visible = false;
        }

    }
}
