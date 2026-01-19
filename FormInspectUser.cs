using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormInspectUser : Form
    {
        private int userId;
        private TextBox txtPassword;
        private CheckBox chkVerified;

        public FormInspectUser(int userId, string nom, string prenom, string email)
        {
            this.userId = userId;
            this.Text = "Inspecter Étudiant";
            this.WindowState = FormWindowState.Maximized;
            this.BackgroundImage = Properties.Resources.image_12; // Ton background
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.FormBorderStyle = FormBorderStyle.None;

            // ====== Panel central semi-transparent ======
            Panel panel = new Panel
            {
                Size = new Size(500, 400),
                BackColor = Color.FromArgb(180, Color.WhiteSmoke),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 400) / 2)
            };
            this.Controls.Add(panel);

            // ====== Labels ======
            Label lblNom = new Label { Text = $"First Name : {prenom}", Location = new Point(30, 30), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.Red };
            Label lblPrenom = new Label { Text = $"Last Name : {nom}", Location = new Point(30, 80), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.Red };
            Label lblEmail = new Label { Text = $"Email : {email}", Location = new Point(30, 130), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.Red };
            Label lblPassword = new Label { Text = "Password :", Location = new Point(30, 180), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.Red };

            // ====== Password TextBox (caché) ======
            txtPassword = new TextBox
            {
                Text = "********",
                UseSystemPasswordChar = true,
                Size = new Size(250, 30),
                Location = new Point(150, 180),
                Font = new Font("Segoe UI", 12)
            };

            // ====== Bouton œil pour afficher le mot de passe ======
            Button btnEye = new Button
            {
                Size = new Size(30, 30),
                Location = new Point(410, 180),
                BackgroundImageLayout = ImageLayout.Zoom,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                BackgroundImage = Properties.Resources.Eye // Ajoute une petite icône œil dans tes ressources si tu veux
            };
            btnEye.Click += (s, e) => txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;

            // ====== Checkbox Verified ======
            chkVerified = new CheckBox
            {
                Text = "✔ Verified account",
                Location = new Point(30, 230),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Black,
                AutoSize = true,
                Checked = true, // par défaut coché
                Enabled = false // non modifiable ici
            };

            // ====== Boutons Accept/Reject ======
            Button btnAccepter = new Button
            {
                Text = "✔ Accept",
                Size = new Size(150, 50),
                Location = new Point(50, 300),
                BackColor = Color.Green,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };

            Button btnRejecter = new Button
            {
                Text = "✖ Reject",
                Size = new Size(150, 50),
                Location = new Point(250, 300),
                BackColor = Color.Red,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };

            btnAccepter.Click += BtnAccepter_Click;
            btnRejecter.Click += BtnRejecter_Click;

            // ====== Ajout des éléments au panel ======
            panel.Controls.Add(lblNom);
            panel.Controls.Add(lblPrenom);
            panel.Controls.Add(lblEmail);
            panel.Controls.Add(lblPassword);
            panel.Controls.Add(txtPassword);
            panel.Controls.Add(btnEye);
            panel.Controls.Add(chkVerified);
            panel.Controls.Add(btnAccepter);
            panel.Controls.Add(btnRejecter);

            // Resize dynamique
            this.Resize += (s, e) =>
            {
                panel.Location = new Point((this.ClientSize.Width - panel.Width) / 2, (this.ClientSize.Height - panel.Height) / 2);
            };
        }

        private void BtnAccepter_Click(object sender, EventArgs e)
        {
            using (var cn = DbHelper.GetConnection())
            {
                cn.Open();
                var cmd = cn.CreateCommand();
                cmd.CommandText = "UPDATE [MembershipUser] SET IsVerified = 1 WHERE UserId = @id";
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Compte étudiant vérifié avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void BtnRejecter_Click(object sender, EventArgs e)
        {
            using (var cn = DbHelper.GetConnection())
            {
                cn.Open();
                var cmd = cn.CreateCommand();
                cmd.CommandText = "DELETE FROM [MembershipUser] WHERE UserId = @id";
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Compte étudiant rejeté et supprimé !", "Rejeté", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.Close();
        }
        private void FormInspectUser_Load(object sender, EventArgs e)
        {
            // ce handler peut rester vide
            // ou disparaître si vous n’en avez plus besoin
        }
    }
}
