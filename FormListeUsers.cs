using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormListeUsers : Form
    {
        private DataGridView dgvUsers;
        private Panel panelPrincipal;
        private Button btnBack;

        public FormListeUsers()
        {
            InitializeComponent();
            InitializeCustomComponents();
            LoadUsers();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Inscription Requests";
            this.WindowState = FormWindowState.Maximized;
            this.BackgroundImage = Properties.Resources.image_11; // Background image_11
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.FormBorderStyle = FormBorderStyle.None;

            // ====== Bouton Retour en haut à gauche ======
            btnBack = new Button
            {
                Text = "← Back",
                Size = new Size(100, 40),
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);

            // ====== Panel semi-transparent au centre ======
            panelPrincipal = new Panel
            {
                Size = new Size(800, 500),
                BackColor = Color.FromArgb(180, Color.LightYellow),
                Location = new Point((this.ClientSize.Width - 800) / 2, (this.ClientSize.Height - 500) / 2),
                BorderStyle = BorderStyle.None
            };
            this.Controls.Add(panelPrincipal);

            // ====== Titre ======
            Label lblTitle = new Label
            {
                Text = "Inscription requests",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                Location = new Point(20, 20),
                AutoSize = true
            };
            panelPrincipal.Controls.Add(lblTitle);

            // ====== Tableau (DataGridView) ======
            dgvUsers = new DataGridView
            {
                Width = 750,
                Height = 350,
                Location = new Point(25, 80),
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                ColumnHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 12),
                    ForeColor = Color.Black,
                    SelectionBackColor = Color.LightGray,
                    SelectionForeColor = Color.Black
                }
            };
            panelPrincipal.Controls.Add(dgvUsers);

            dgvUsers.CellClick += DgvUsers_CellClick;

            // Adapter position en cas de resize
            this.Resize += (s, e) =>
            {
                panelPrincipal.Location = new Point((this.ClientSize.Width - panelPrincipal.Width) / 2, (this.ClientSize.Height - panelPrincipal.Height) / 2);
                btnBack.Location = new Point(20, 20);
            };
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var dashboard = new FormDashboard())
            {
                dashboard.ShowDialog();
            }
            this.Close();
        }

        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string query = @"
                        SELECT UserId, Email
                        FROM [MembershipUser]
                        WHERE RoleId = 2 AND IsVerified = 0"; // Non vérifiés

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvUsers.Columns.Clear();
                    dgvUsers.DataSource = dt;

                    // Ajoute la colonne bouton "Inspect"
                    DataGridViewButtonColumn btnInspect = new DataGridViewButtonColumn
                    {
                        Text = "🔎 inspect",
                        UseColumnTextForButtonValue = true,
                        Width = 120
                    };
                    dgvUsers.Columns.Add(btnInspect);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message);
            }
        }

        private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                int userId = (int)dgvUsers.Rows[e.RowIndex].Cells["UserId"].Value;
                string email = dgvUsers.Rows[e.RowIndex].Cells["Email"].Value.ToString();

                using (var con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (var cmd = new SqlCommand("SELECT Nom, Prenom FROM [MembershipUser] WHERE UserId = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string nom = reader.GetString(0);
                                string prenom = reader.GetString(1);

                                var f = new FormInspectUser(userId, nom, prenom, email);
                                f.ShowDialog();

                                // Refresh après validation/rejet
                                LoadUsers();
                            }
                        }
                    }
                }
            }
        }

        private void FormListeUsers_Load(object sender, EventArgs e)
        {
            // Vide
        }
    }
}
