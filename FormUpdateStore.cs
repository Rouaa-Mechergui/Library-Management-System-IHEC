using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormUpdateStore : Form
    {
        private readonly int _idLivre;
        private Panel panelForm;
        private Label lblTitre, lblAuteur, lblNbPages, lblDateEdition;
        private TextBox txtTitre, txtAuteur, txtNbPages;
        private DateTimePicker dtpDateEdition;
        private Button btnSave;

        public FormUpdateStore(int id, string titre, string auteur, string pages, DateTime dateEd)
        {
            _idLivre = id;
            InitializeComponent();
            InitializeCustomComponents(titre, auteur, pages, dateEd);
        }

        private void InitializeCustomComponents(string titre, string auteur, string pages, DateTime dateEd)
        {
            // Fenêtre principale
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.BackgroundImage = Properties.Resources.image_13;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Panel central pour contenir le formulaire
            panelForm = new Panel
            {
                Size = new Size(450, 500),
                BackColor = Color.FromArgb(220, 255, 228, 196),
                Location = new Point((this.ClientSize.Width - 450) / 2, (this.ClientSize.Height - 500) / 2)
            };
            this.Controls.Add(panelForm);

            int startX = 50;
            int startY = 40;
            int spacingY = 60;

            // Label et TextBox Titre
            lblTitre = CreateLabel("Title", startX, startY);
            txtTitre = CreateTextBox(startX, startY + 25, titre);

            // Label et TextBox Auteur
            lblAuteur = CreateLabel("Author", startX, startY + spacingY);
            txtAuteur = CreateTextBox(startX, startY + spacingY + 25, auteur);

            // Label et TextBox Nombre de Pages
            lblNbPages = CreateLabel("Number of Pages", startX, startY + spacingY * 2);
            txtNbPages = CreateTextBox(startX, startY + spacingY * 2 + 25, pages);

            // Label et DateTimePicker Date Edition
            lblDateEdition = CreateLabel("Date Edition", startX, startY + spacingY * 3);
            dtpDateEdition = new DateTimePicker
            {
                Location = new Point(startX, startY + spacingY * 3 + 25),
                Width = 300,
                Format = DateTimePickerFormat.Short,
                Value = dateEd,
                Font = new Font("Segoe UI", 12)
            };
            panelForm.Controls.Add(dtpDateEdition);

            // Bouton Save
            btnSave = new Button
            {
                Text = "Save",
                Size = new Size(150, 45),
                Location = new Point((panelForm.Width - 150) / 2, startY + spacingY * 4 + 20),
                BackColor = Color.Olive,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;
            panelForm.Controls.Add(btnSave);

            // Centrer dynamiquement même quand on redimensionne
            this.Resize += (s, e) =>
            {
                panelForm.Location = new Point((this.ClientSize.Width - panelForm.Width) / 2, (this.ClientSize.Height - panelForm.Height) / 2);
            };
        }

        private Label CreateLabel(string text, int x, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.SaddleBrown,
                AutoSize = true,
                Location = new Point(x, y)
            };
            panelForm.Controls.Add(lbl);
            return lbl;
        }

        private TextBox CreateTextBox(int x, int y, string initialText)
        {
            var txt = new TextBox
            {
                Size = new Size(300, 30),
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 12),
                Text = initialText
            };
            panelForm.Controls.Add(txt);
            return txt;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string nouveauTitre = txtTitre.Text.Trim();
                string nouvelAuteur = txtAuteur.Text.Trim();
                string nouvelleNbPages = txtNbPages.Text.Trim();
                DateTime nouvelleDate = dtpDateEdition.Value;

                if (string.IsNullOrWhiteSpace(nouveauTitre) || string.IsNullOrWhiteSpace(nouvelAuteur) || string.IsNullOrWhiteSpace(nouvelleNbPages))
                {
                    MessageBox.Show("Please fill all required fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var cn = DbHelper.GetConnection())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE dbo.livres
                        SET Titre = @titre,
                            Auteur = @auteur,
                            Nb_Page = @nb,
                            Date_edition = @date
                        WHERE Id = @id;";

                    cmd.Parameters.AddWithValue("@titre", nouveauTitre);
                    cmd.Parameters.AddWithValue("@auteur", nouvelAuteur);
                    cmd.Parameters.AddWithValue("@nb", nouvelleNbPages);
                    cmd.Parameters.AddWithValue("@date", nouvelleDate);
                    cmd.Parameters.AddWithValue("@id", _idLivre);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Book updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while updating: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormUpdateStore_Load(object sender, EventArgs e)
        {
            // ce handler peut rester vide
            // ou disparaître si vous n’en avez plus besoin
        }
    }
}
