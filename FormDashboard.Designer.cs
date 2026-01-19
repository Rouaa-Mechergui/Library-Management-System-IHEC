using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public class FormLivres : Form
    {
        private DataGridView dgvLivres;

        public FormLivres()
        {
            // Titre et taille de la fenêtre
            Text = "Liste des livres";
            WindowState = FormWindowState.Maximized;

            // Création et configuration du DataGridView
            dgvLivres = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            Controls.Add(dgvLivres);

            // Au chargement, on remplit la grille
            Load += FormLivres_Load;
        }

        private void FormLivres_Load(object sender, EventArgs e)
        {
            ChargerLivres();
        }

        private void ChargerLivres()
        {
            const string sql = @"
                SELECT 
                    Titre           AS [Titre],
                    Auteur          AS [Auteur],
                    Nb_Page         AS [Nombre de pages],
                    D_CREATION      AS [Date édition]
                FROM dbo.livres;";

            try
            {
             var cn = DbHelper.GetConnection();    // Votre helper de connexion
                 var da = new SqlDataAdapter(sql, cn);
                var dt = new DataTable();
                da.Fill(dt);
                dgvLivres.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des livres :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
