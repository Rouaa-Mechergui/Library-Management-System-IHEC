using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public class FormAdminEmprunts : Form
    {
        private Panel panelContent;
        private DataGridView dgvAdminEmprunts;
        private Button btnRetour;

        public FormAdminEmprunts()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // ==== Fenêtre principale ====
            this.Text = "History and Management of Returns";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackgroundImage = Properties.Resources.image_14;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.BackColor = Color.White;

            // ==== Panel semi-transparent ====
            panelContent = new Panel
            {
                Size = new Size(1000, 500),
                BackColor = Color.FromArgb(220, 255, 255, 255),
                Location = new Point(
                    (this.ClientSize.Width - 1000) / 2,
                    (this.ClientSize.Height - 500) / 2
                )
            };
            this.Controls.Add(panelContent);

            // ==== DataGridView ====
            dgvAdminEmprunts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    BackColor = Color.LightGray,
                    ForeColor = Color.Black,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.Black,
                    SelectionBackColor = Color.FromArgb(255, 204, 153)
                }
            };
            panelContent.Controls.Add(dgvAdminEmprunts);

            // ==== Bouton Retour ====
            btnRetour = new Button
            {
                Text = "← Back",
                Size = new Size(100, 35),
                Location = new Point(20, 20),
                BackColor = Color.FromArgb(255, 204, 153),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnRetour.Click += BtnRetour_Click;
            this.Controls.Add(btnRetour);

            // ==== Charger les emprunts ====
            this.Load += (s, e) => ChargerTousLesEmprunts();

            // ==== Recentrage dynamique ====
            this.Resize += (s, e) =>
            {
                panelContent.Location = new Point(
                    (this.ClientSize.Width - panelContent.Width) / 2,
                    (this.ClientSize.Height - panelContent.Height) / 2
                );
            };
        }

        private void ChargerTousLesEmprunts()
        {
            var dt = new DataTable();
            using (var cn = DbHelper.GetConnection())
            using (var da = new SqlDataAdapter(@"
SELECT 
    u.Email        AS [Email],
    (u.Prenom + ' ' + u.Nom) AS [Name],
    l.Titre        AS [Title],
    e.DateEmprunt  AS [Borrowing Date],
    e.DateRetour   AS [Return Date]
FROM dbo.Emprunts e
JOIN dbo.[MembershipUser] u ON u.UserId = e.UserId
JOIN dbo.livres  l ON l.Id     = e.LivreId
ORDER BY e.DateEmprunt DESC", cn))
            {
                da.Fill(dt);
            }

            dgvAdminEmprunts.DataSource = dt;

            if (dgvAdminEmprunts.Columns.Contains("Borrowing Date"))
                dgvAdminEmprunts.Columns["Borrowing Date"].DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dgvAdminEmprunts.Columns.Contains("Return Date"))
                dgvAdminEmprunts.Columns["Return Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void BtnRetour_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var dashboard = new FormDashboard())
                dashboard.ShowDialog();
            this.Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "FormAdminEmprunts";
            this.ResumeLayout(false);
        }
    }
}
