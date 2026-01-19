using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormAddBooks : Form
    {
        private Label lblTitre, lblAuteur, lblNbPages, lblDateEdition;
        private TextBox txtTitre, txtAuteur, txtNbPages;
        private DateTimePicker dtpDateEdition;
        private Button btnSave;
        private Button btnRetour;

        public FormAddBooks()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        // Constructeur avec titre et auteur pré-remplis
        public FormAddBooks(string titre, string auteur) : this()
        {
            txtTitre.Text = titre;
            txtAuteur.Text = auteur;
        }

        private void InitializeCustomComponents()
        {
            // Création du panel central
            var panel = new RoundedPanel
            {
                CornerRadius = 30,
                Size = new Size(500, 400),
                Location = new Point(150, 120),
                BackColor = Color.Transparent
                //BackColor = Color.FromArgb(180, Color.WhiteSmoke)
            };
            this.Controls.Add(panel);

            int paddingX = 30;
            int startY = 30;
            int spacingY = 70;

            Font labelFont = new Font("Segoe UI", 14, FontStyle.Bold);
            Font inputFont = new Font("Segoe UI", 14);

            // Fenêtre principale
            this.Text = "Add Book";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackgroundImage = Properties.Resources.image_13;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            //int startX = 150;
            //int startY = 150;
            //int spacingY = 60;

            // Titre
            lblTitre = new Label
            {
                Text = "Title",
                Location = new Point(paddingX, startY),
                AutoSize = true,
                Font = labelFont,
                //Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.SaddleBrown
            };
            txtTitre = new TextBox
            {
                Location = new Point(paddingX, startY + 30),
                Width = 400,
                Font=inputFont
                //Font = new Font("Segoe UI", 12)
            };
            panel.Controls.Add(lblTitre);
            panel.Controls.Add(txtTitre);

            // Auteur
            lblAuteur = new Label
            {
                Text = "Author",
                Location = new Point(paddingX, startY + spacingY),
                AutoSize = true,
                Font = labelFont,
                //Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.SaddleBrown
            };
            txtAuteur = new TextBox
            {
                Location = new Point(paddingX, startY + spacingY + 30),
                Width = 400,
                Font = inputFont
                //Font = new Font("Segoe UI", 12)
            };
            panel.Controls.Add(lblAuteur);
            panel.Controls.Add(txtAuteur);

            // Nombre de Pages
            lblNbPages = new Label
            {
                Text = "Number of Pages",
                Location = new Point(paddingX, startY + spacingY * 2),
                AutoSize = true,
                Font = labelFont,
                //Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.SaddleBrown
            };
            txtNbPages = new TextBox
            {
                Location = new Point(paddingX, startY + spacingY * 2 + 30),
                Width = 400,
                Font = inputFont
                //Font = new Font("Segoe UI", 12)
            };
            panel.Controls.Add(lblNbPages);
            panel.Controls.Add(txtNbPages);

            // Date Edition
            lblDateEdition = new Label
            {
                Text = "Date Edition",
                Location = new Point(paddingX, startY + spacingY * 3),
                AutoSize = true,
                Font = labelFont,
                //Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.SaddleBrown
            };
            dtpDateEdition = new DateTimePicker
            {
                Location = new Point(paddingX, startY + spacingY * 3 + 30),
                Width = 400,
                Format = DateTimePickerFormat.Short,
                Font = inputFont,
                //Font = new Font("Segoe UI", 12)
            };
            panel.Controls.Add(lblDateEdition);
            panel.Controls.Add(dtpDateEdition);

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

            // Bouton Save
            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(paddingX, startY + spacingY * 4 + 30),
                Size = new Size(150, 45),
                BackColor = Color.Olive,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;
            panel.Controls.Add(btnSave);
        }


        private void BtnRetour_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var dashboard = new FormDashboard())
                dashboard.ShowDialog();
            this.Close();
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string titre = txtTitre.Text.Trim();
                string auteur = txtAuteur.Text.Trim();
                string nbPages = txtNbPages.Text.Trim();
                DateTime dateEdition = dtpDateEdition.Value;

                if (string.IsNullOrWhiteSpace(titre) || string.IsNullOrWhiteSpace(auteur) || string.IsNullOrWhiteSpace(nbPages))
                {
                    MessageBox.Show("Please fill all required fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var cn = DbHelper.GetConnection())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO dbo.livres (Titre, Auteur, Nb_Page, Date_edition)
                        VALUES (@titre, @auteur, @nb, @date);";

                    cmd.Parameters.AddWithValue("@titre", titre);
                    cmd.Parameters.AddWithValue("@auteur", auteur);
                    cmd.Parameters.AddWithValue("@nb", nbPages);
                    cmd.Parameters.AddWithValue("@date", dateEdition);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
