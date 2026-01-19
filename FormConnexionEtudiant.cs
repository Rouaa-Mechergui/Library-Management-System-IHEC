using System;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormConnexionEtudiant : Form
    {
        public FormConnexionEtudiant()
        {
            InitializeComponent();
            this.Text = "Connexion Étudiant - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.image_7; // Ton image de bibliothèque
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Panel semi-transparent au centre ======
            RoundedPanel loginPanel = new RoundedPanel();
            loginPanel.Size = new Size(500, 550);
            loginPanel.Location = new Point((this.ClientSize.Width - loginPanel.Width) / 2, 100);
            loginPanel.CornerRadius = 40;
            //registerPanel.BackColor = Color.FromArgb(220, 255, 220, 180); // Jaune clair semi-transparent
            //registerPanel.Location = new Point((this.ClientSize.Width - registerPanel.Width) / 2, (this.ClientSize.Height - registerPanel.Height) / 2);
            this.Controls.Add(loginPanel);

            //Panel loginPanel = new Panel();
            //loginPanel.Size = new Size(450, 500);
            //loginPanel.BackColor = Color.FromArgb(200, 255, 204, 153); // Jaune clair semi-transparent
            //loginPanel.Location = new Point((this.ClientSize.Width - loginPanel.Width) / 2, (this.ClientSize.Height - loginPanel.Height) / 2);
            //this.Controls.Add(loginPanel);

            // ====== Bouton "Back to home" ======
            LinkLabel linkBack = new LinkLabel();
            linkBack.Text = "← back to home";
            linkBack.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            linkBack.LinkColor = Color.Black;
            linkBack.Location = new Point(10, 10);
            linkBack.AutoSize = true;
            linkBack.Click += (s, e) =>
            {
                this.Hide();
                using (var f = new Form1())
                    f.ShowDialog();
                this.Close();
            };
            loginPanel.Controls.Add(linkBack);

            // ====== Label "Welcome" ======
            Label lblWelcome = new Label();
            lblWelcome.Text = "welcome !";
            lblWelcome.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblWelcome.ForeColor = Color.Black;
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point((loginPanel.Width - lblWelcome.Width) / 2, 50);
            loginPanel.Controls.Add(lblWelcome);

            // ====== Texte "create an account or sign in..." ======
            // ====== Texte avec "create an account" cliquable ======
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "or sign in to get started with us";
            lblSubtitle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.Black;
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(150, 125);
            loginPanel.Controls.Add(lblSubtitle);

            // ====== Lien "create an account" ======
            LinkLabel linkCreateAccount = new LinkLabel();
            linkCreateAccount.Text = "create an account";
            linkCreateAccount.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            linkCreateAccount.LinkColor = Color.Black;
            linkCreateAccount.ActiveLinkColor = Color.DarkBlue;
            linkCreateAccount.AutoSize = true;
            linkCreateAccount.Location = new Point(30, 125);
            linkCreateAccount.Click += (s, e) =>
            {
                // Ouvrir la page d'inscription
                this.Hide();
                using (var formInscription = new FormInscriptionEtudiant())
                    formInscription.ShowDialog();
                this.Close();
            };
            loginPanel.Controls.Add(linkCreateAccount);


            // ====== Label Email ======
            Label lblEmail = new Label();
            lblEmail.Text = "Email";
            lblEmail.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 160);
            loginPanel.Controls.Add(lblEmail);

            // ====== TextBox Email ======
            //RoundedTextBox txtEmail = new RoundedTextBox();
            //txtEmail.PlaceholderText = "Email";
            //txtEmail.Size = new Size(380, 35);
            //txtEmail.Location = new Point(30, 190); // Exemple
            //loginPanel.Controls.Add(txtEmail);

            TextBox txtEmail = new TextBox();
            txtEmail.Font = new Font("Segoe UI", 12);
            txtEmail.Size = new Size(380, 35);
            txtEmail.Location = new Point(30, 190);
            loginPanel.Controls.Add(txtEmail);

            // ====== Label Password ======
            Label lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(30, 240);
            loginPanel.Controls.Add(lblPassword);

            // ====== TextBox Password ======
            //RoundedTextBox txtPassword = new RoundedTextBox();
            //txtPassword.PlaceholderText = "Password";
            //txtPassword.Size = new Size(380, 35);
            //txtPassword.Location = new Point(30, 270); // Exemple
            //loginPanel.Controls.Add(txtPassword);

            TextBox txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.Size = new Size(380, 35);
            txtPassword.Location = new Point(30, 270);
            txtPassword.PasswordChar = '*';
            loginPanel.Controls.Add(txtPassword);

            // ====== Bouton "Sign in" ======
            Button btnSignIn = new Button();
            btnSignIn.Text = "sign in";
            btnSignIn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSignIn.Size = new Size(380, 45);
            btnSignIn.BackColor = Color.Black;
            btnSignIn.ForeColor = Color.White;
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Location = new Point(30, 320);
            btnSignIn.Click += (s, e) =>
            {
                // Logique de connexion
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Vérification en base
                using (var cn = DbHelper.GetConnection())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"
SELECT 
    u.UserId,
    r.RoleName,
    u.IsVerified
FROM [Bibli_BD].[dbo].[MembershipUser] AS u
JOIN [Bibli_BD].[dbo].[MembershipRole] AS r ON u.RoleId = r.RoleId
WHERE u.Email = @email
  AND u.MotDePasse = @pwd;";
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pwd", password);

                    cn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Email ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int userId = reader.GetInt32(0);
                        string roleName = reader.GetString(1);
                        bool isVerified = reader.GetBoolean(2);

                        if (!roleName.Equals("Etudiant", StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("Ce compte n’est pas un étudiant.", "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (!isVerified)
                        {
                            MessageBox.Show("Votre compte n'a pas encore été vérifié par l'administrateur.", "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Accès autorisé
                        this.Hide();
                        using (var dash = new FormStudentDashboard(userId))
                            dash.ShowDialog();
                        this.Close();
                    }
                }
            };

            loginPanel.Controls.Add(btnSignIn);

            // ====== Bouton "log in with Google" (statique) ======
            Button btnGoogle = new Button();
            btnGoogle.Text = "log in with Google";
            btnGoogle.Font = new Font("Segoe UI", 12);
            btnGoogle.Size = new Size(380, 40);
            btnGoogle.BackColor = Color.SaddleBrown;
            btnGoogle.ForeColor = Color.White;
            btnGoogle.FlatStyle = FlatStyle.Flat;
            btnGoogle.Location = new Point(30, 380);
            loginPanel.Controls.Add(btnGoogle);

            // ====== Bouton "log in with Facebook" (statique) ======
            Button btnFacebook = new Button();
            btnFacebook.Text = "log in with Facebook";
            btnFacebook.Font = new Font("Segoe UI", 12);
            btnFacebook.Size = new Size(380, 40);
            btnFacebook.BackColor = Color.SaddleBrown;
            btnFacebook.ForeColor = Color.White;
            btnFacebook.FlatStyle = FlatStyle.Flat;
            btnFacebook.Location = new Point(30, 430);
            loginPanel.Controls.Add(btnFacebook);

            // ====== Resize Adaptation ======
            this.Resize += (s, e) =>
            {
                loginPanel.Location = new Point((this.ClientSize.Width - loginPanel.Width) / 2, (this.ClientSize.Height - loginPanel.Height) / 2);
            };
        }

        private void FormConnexionEtudiant_Load(object sender, EventArgs e)
        {
            // Vide
        }
    }
}
