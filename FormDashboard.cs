using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;   // <— pour SendMessage
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormDashboard : Form
    {
        // Win32 pour le « cue banner »
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(
            IntPtr hWnd, int msg, IntPtr wParam, [MarshalAs(UnmanagedType.LPTStr)] string lParam
        );
        private const int EM_SETCUEBANNER = 0x1501;

        private DataGridView dgvLivres;
        private TextBox txtSearch;
     
        private Label lblTitre;
            private Button btnWishlist;  // ← nouveau

        public FormDashboard()
        {
            // 1) Base du Form
            Text = "Add Books - IHEC";
            WindowState = FormWindowState.Maximized;
            BackColor = Color.White;

            // 2) Background
            BackgroundImage = Properties.Resources.image_10; // Nouveau fond d'écran
            BackgroundImageLayout = ImageLayout.Stretch;

            // 3) Déclaration des boutons
            var btnDeconnexion = new Button { Text = "Déconnexion", Size = new Size(130, 45) };
            var btnAjouter = new Button { Text = "Ajouter", Size = new Size(130, 45) };
            var btnSupprimer = new Button { Text = "Supprimer", Size = new Size(130, 45) };
            var btnModifier = new Button { Text = "Modifier", Size = new Size(130, 45) };
            var btnEmprunts = new Button { Text = "Voir Emprunts", Size = new Size(150, 45) };
            var btnListeEtudiants = new Button { Text = "Liste Étudiants", Size = new Size(150, 45) };

            Controls.AddRange(new Control[] { btnDeconnexion, btnAjouter, btnSupprimer, btnModifier, btnEmprunts, btnListeEtudiants });

            // 4) Appliquer style moderne aux boutons
            foreach (var btn in Controls.OfType<Button>())
            {
                btn.BackColor = Color.OliveDrab;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            }


          
            // 6) TextBox de recherche
            txtSearch = new TextBox { Width = 300, Font = new Font("Segoe UI", 12) };
            Controls.Add(txtSearch);
            SendMessage(txtSearch.Handle, EM_SETCUEBANNER, (IntPtr)0, "Rechercher un titre...");

            // 7) DataGridView
            dgvLivres = new DataGridView
            {
                Size = new Size(800, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoGenerateColumns = true,
                ColumnHeadersVisible = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.LightGray,
                EnableHeadersVisualStyles = false,
                DefaultCellStyle = { Font = new Font("Segoe UI", 11) },
                ColumnHeadersDefaultCellStyle = {
            BackColor = Color.OliveDrab,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        },
                RowHeadersVisible = false
            };
            Controls.Add(dgvLivres);

            // 8) Événements Load et Resize
            Load += (s, e) => { ChargerLivres(); PositionnerTousLesContrôles(); };
            Resize += (s, e) => PositionnerTousLesContrôles();

            // 9) Filtrage au fil de la frappe
            txtSearch.TextChanged += (s, e) =>
            {
                if (dgvLivres.DataSource is DataTable dt)
                {
                    var txt = txtSearch.Text.Replace("'", "''");
                    dt.DefaultView.RowFilter = $"Titre LIKE '%{txt}%'";
                }
            };

            // 10) Clics des boutons
            btnAjouter.Click += (s, e) =>
            {
                var f = new FormAddBooks();
                if (f.ShowDialog() == DialogResult.OK)
                    ChargerLivres();
            };

            btnSupprimer.Click += (s, e) =>
            {
                if (dgvLivres.CurrentRow == null) return;

                var titre = dgvLivres.CurrentRow.Cells["Titre"].Value.ToString();
                var dr = MessageBox.Show(
                    $"Supprimer le livre « {titre} » ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question
                );
                if (dr != DialogResult.Yes) return;

                var id = (int)dgvLivres.CurrentRow.Cells["Id"].Value;
                using (var cn = DbHelper.GetConnection())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM dbo.livres WHERE Id=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
                ChargerLivres();
            };

            btnModifier.Click += (s, e) =>
            {
                if (dgvLivres.CurrentRow == null) return;
                int id = (int)dgvLivres.CurrentRow.Cells["Id"].Value;
                string t = dgvLivres.CurrentRow.Cells["Titre"].Value.ToString();
                string a = dgvLivres.CurrentRow.Cells["Auteur"].Value.ToString();
                string p = dgvLivres.CurrentRow.Cells["Nb. de pages"].Value.ToString();
                DateTime date = (DateTime)dgvLivres.CurrentRow.Cells["Date d’édition"].Value;

                var f = new FormUpdateStore(id, t, a, p, date);
                if (f.ShowDialog() == DialogResult.OK)
                    ChargerLivres();
            };

            btnEmprunts.Click += (s, e) =>
            {
                using (var f = new FormAdminEmprunts())
                    f.ShowDialog();
            };

            btnDeconnexion.Click += (s, e) =>
            {
                this.Hide();
                using (var f = new FormConnexion())
                {
                    f.ShowDialog();
                }
                this.Close();
            };

            btnListeEtudiants.Click += (s, e) =>
            {
                using (var f = new FormListeUsers())
                    f.ShowDialog();
            };
        }



        private void PositionnerTousLesContrôles()
        {
            // Positionner la barre de recherche en haut au centre
            txtSearch.Location = new Point(
                (ClientSize.Width - txtSearch.Width) / 2,
                30
            );

            // Positionner la grille sous la barre de recherche
            dgvLivres.Location = new Point(
                (ClientSize.Width - dgvLivres.Width) / 2,
                txtSearch.Bottom + 30
            );

            // === 1) Bouton Déconnexion tout seul en haut à droite ===
            var btnDeconnexion = Controls.OfType<Button>().First(b => b.Text == "Déconnexion");
            btnDeconnexion.Location = new Point(
                ClientSize.Width - btnDeconnexion.Width - 30,  // 30px de la bordure droite
                30  // 30px du haut
            );

            // === 2) Les autres boutons alignés sous le DataGridView ===
            var menuButtons = new[] {
        Controls.OfType<Button>().First(b => b.Text == "Ajouter"),
        Controls.OfType<Button>().First(b => b.Text == "Supprimer"),
        Controls.OfType<Button>().First(b => b.Text == "Modifier"),
        Controls.OfType<Button>().First(b => b.Text == "Voir Emprunts"),
        Controls.OfType<Button>().First(b => b.Text == "Liste Étudiants")
    };

            int spacing = 20;
            int totalWidth = menuButtons.Sum(b => b.Width) + spacing * (menuButtons.Length - 1);
            int startX = (ClientSize.Width - totalWidth) / 2;
            int posY = dgvLivres.Bottom + 30;

            for (int i = 0; i < menuButtons.Length; i++)
            {
                menuButtons[i].Location = new Point(startX, posY);
                startX += menuButtons[i].Width + spacing;
            }
        }


        private void ChargerLivres()
        {
            var dt = new DataTable();
            using (var cn = DbHelper.GetConnection())
            using (var da = new SqlDataAdapter(@"
        SELECT 
          Id,
         
          Titre         AS [Titre],
          Auteur        AS [Auteur],
          Nb_Page       AS [Nb. de pages],
          D_CREATION    AS [Date d’édition],
          CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'Non disponible' END AS [Statut]
        FROM dbo.livres", cn))
            {
                da.Fill(dt);
            }

            // On affecte la source au DataGridView
            dgvLivres.DataSource = dt;

            // On cache l'ID, on ajuste les en-têtes
            dgvLivres.Columns["Id"].Visible = false;
        
            dgvLivres.Columns["Titre"].HeaderText = "Titre";
            dgvLivres.Columns["Auteur"].HeaderText = "Auteur";
            dgvLivres.Columns["Nb. de pages"].HeaderText = "Nb. de pages";
            dgvLivres.Columns["Date d’édition"].HeaderText = "Date d’édition";
            dgvLivres.Columns["Statut"].HeaderText = "Dispo ?";

            // Re-branchez le colouring si besoin
            dgvLivres.DataBindingComplete -= DgvLivres_DataBindingComplete;
            dgvLivres.DataBindingComplete += DgvLivres_DataBindingComplete;
        }

        private void DgvLivres_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvLivres.Rows)
            {
                var cell = row.Cells["Statut"];
                if (cell.Value is string statut)
                {
                    if (statut == "Disponible")
                        cell.Style.ForeColor = Color.Green;
                    else
                        cell.Style.ForeColor = Color.Red;
                }
            }
        }



        /// <summary>
        /// Affiche "Disponible"/"Non disponible" et colore en vert/rouge selon la valeur booléenne.
        /// </summary>
        /// 
        private void DgvLivres_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = (DataGridView)sender;
            // on cible la colonne "Disponible"
            if (grid.Columns[e.ColumnIndex].Name == "Disponible" && e.Value != null)
            {
                bool dispo = false;
                // si le type est déjà bool :
                if (e.Value is bool b) dispo = b;
                // ou s'il a été chargé sous forme de string "True"/"False"
                else if (bool.TryParse(e.Value.ToString(), out var parsed)) dispo = parsed;

                e.Value = dispo ? "Disponible" : "Non disponible";
                e.CellStyle.ForeColor = dispo
                    ? Color.Green
                    : Color.Red;
                e.FormattingApplied = true;
            }
        }



        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormDashboard
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "FormDashboard";
            this.Load += new System.EventHandler(this.FormDashboard_Load);
            this.ResumeLayout(false);

        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
