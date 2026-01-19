using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormStudentDashboard : Form
    {
        private readonly int _userId;
        private Panel panelContent;
        private DataGridView dgvLivres;
        private BindingSource bsLivres;
        private TextBox txtSearch;
        private Button btnEmprunter;
        private Button btnRetourner;
        private Button btnDeconnexion;
        private Button btnWishlist;

        public FormStudentDashboard(int userId)
        {
            InitializeComponent();
            _userId = userId;
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // ==== Fenêtre principale ====
            this.Text = "Student Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackgroundImage = Properties.Resources.image_10;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.BackColor = Color.White;

            // ==== Panel semi-transparent au centre ====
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

            // ==== TextBox Recherche ====
            txtSearch = new TextBox
            {
                Width = 300,
                Font = new Font("Segoe UI", 12),
                Location = new Point((panelContent.Width - 300) / 2, 30)
            };
            txtSearch.TextChanged += (s, e) =>
            {
                var filter = txtSearch.Text.Replace("'", "''");
                bsLivres.Filter = $"[Titre] LIKE '%{filter}%'";
            };
            panelContent.Controls.Add(txtSearch);

            // ==== DataGridView Livres ====
            dgvLivres = new DataGridView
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
                Location = new Point((panelContent.Width - 900) / 2, 80)
            };
            panelContent.Controls.Add(dgvLivres);

            // ==== Buttons Emprunter / Retourner / Wishlist ====
            btnEmprunter = new Button
            {
                Text = "Emprunter",
                Size = new Size(150, 45),
                BackColor = Color.Olive,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnRetourner = new Button
            {
                Text = "Retourner",
                Size = new Size(150, 45),
                BackColor = Color.Olive,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnWishlist = new Button
            {
                Text = "Wishlist",
                Size = new Size(150, 45),
                BackColor = Color.Olive,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };

            // Ajout boutons
            panelContent.Controls.Add(btnEmprunter);
            panelContent.Controls.Add(btnRetourner);
            panelContent.Controls.Add(btnWishlist);

            // Position boutons
            int startX = (panelContent.Width - (3 * 150 + 2 * 20)) / 2;
            btnEmprunter.Location = new Point(startX, dgvLivres.Bottom + 30);
            btnRetourner.Location = new Point(btnEmprunter.Right + 20, dgvLivres.Bottom + 30);
            btnWishlist.Location = new Point(btnRetourner.Right + 20, dgvLivres.Bottom + 30);

            // ==== Actions boutons ====
            btnEmprunter.Click += (s, e) => EmprunterLivre();
            btnRetourner.Click += (s, e) => RendreLivre();
            btnWishlist.Click += (s, e) =>
            {
                using (var f = new FormWishlist(_userId))
                    f.ShowDialog();
            };

            // ==== BindingSource ====
            bsLivres = new BindingSource();

            // ==== Charger livres ====
            this.Load += (s, e) => ChargerLivres();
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

        private void ChargerLivres()
        {
            var dt = new DataTable();
            using (var cn = DbHelper.GetConnection())
            using (var da = new SqlDataAdapter(@"
                SELECT
                  Id,
                  Titre      AS [Titre],
                  Auteur     AS [Auteur],
                  Nb_Page    AS [Nb. de pages],
                  D_CREATION AS [Date d’édition],
                  CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'Non disponible' END AS [Statut]
                FROM dbo.livres", cn))
            {
                da.Fill(dt);
            }

            bsLivres.DataSource = dt;
            dgvLivres.DataSource = bsLivres;

            dgvLivres.Columns["Id"].Visible = false;

            dgvLivres.DataBindingComplete -= DgvLivres_DataBindingComplete;
            dgvLivres.DataBindingComplete += DgvLivres_DataBindingComplete;
        }

        private void DgvLivres_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvLivres.Rows)
            {
                var cell = row.Cells["Statut"];
                if (cell.Value is string s)
                {
                    cell.Style.ForeColor = s == "Disponible"
                        ? Color.Green
                        : Color.Red;
                }
            }
        }

        private void EmprunterLivre()
        {
            if (dgvLivres.CurrentRow == null) return;
            var row = dgvLivres.CurrentRow;
            bool dispo = row.Cells["Statut"].Value.ToString() == "Disponible";
            if (!dispo)
            {
                MessageBox.Show("Ce livre n'est pas disponible.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int livreId = (int)row.Cells["Id"].Value;
            using (var cn = DbHelper.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cn.Open();

                cmd.CommandText = @"
INSERT INTO dbo.Emprunts(UserId, LivreId, DateEmprunt)
VALUES(@user, @livre, GETDATE())";
                cmd.Parameters.AddWithValue("@user", _userId);
                cmd.Parameters.AddWithValue("@livre", livreId);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "UPDATE dbo.livres SET Disponible = 0 WHERE Id = @livre";
                cmd.ExecuteNonQuery();
            }

            var dateEmprunt = DateTime.Now;
            var dateLimite = dateEmprunt.AddDays(30);
            MessageBox.Show(
                $"Emprunt enregistré le {dateEmprunt:dd/MM/yyyy}.\n" +
                $"Date limite de retour : {dateLimite:dd/MM/yyyy}.\n\n" +
                "En cas de dépassement, une pénalité de supprimer votre compte.",
                "Information emprunt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ChargerLivres();
        }

        private void RendreLivre()
        {
            if (dgvLivres.CurrentRow == null) return;
            var row = dgvLivres.CurrentRow;
            bool dispo = row.Cells["Statut"].Value.ToString() == "Disponible";
            if (dispo)
            {
                MessageBox.Show("Ce livre est déjà disponible.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int livreId = (int)row.Cells["Id"].Value;
            using (var cn = DbHelper.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cn.Open();

                cmd.CommandText = @"
SELECT COUNT(*) 
FROM dbo.Emprunts
WHERE UserId = @user AND LivreId = @livre AND DateRetour IS NULL";
                cmd.Parameters.AddWithValue("@user", _userId);
                cmd.Parameters.AddWithValue("@livre", livreId);

                int nb = (int)cmd.ExecuteScalar();
                if (nb == 0)
                {
                    MessageBox.Show(
                        "Vous n'avez pas emprunté ce livre.",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cmd.CommandText = @"
UPDATE dbo.Emprunts
SET DateRetour = GETDATE()
WHERE UserId = @user AND LivreId = @livre AND DateRetour IS NULL";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "UPDATE dbo.livres SET Disponible = 1 WHERE Id = @livre";
                cmd.ExecuteNonQuery();
            }

            ChargerLivres();
        }
        private void FormStudentDashboard_Load(object sender, EventArgs e)
        {
            // ce handler peut rester vide
            // ou disparaître si vous n’en avez plus besoin
        }
    }
}
