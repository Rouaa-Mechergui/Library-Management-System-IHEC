using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormConnexion : Form
    {
        public FormConnexion()
        {
            InitializeComponent();
            this.Text = "Connexion Admin - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.image_7; // Ton image_7 (bibliothèque)
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Panel semi-transparent ======
            RoundedPanel loginPanel = new RoundedPanel();
            loginPanel.Size = new Size(450, 500);
            loginPanel.Location = new Point((this.ClientSize.Width - loginPanel.Width) / 2, 100);
            loginPanel.CornerRadius = 40; // Plus le nombre est élevé, plus l’arrondi est prononcé
            //loginPanel.BackColor = Color.FromArgb(200, 255, 204, 153); // Jaune clair semi-transparent
            this.Controls.Add(loginPanel);
            //loginPanel.Location = new Point((this.ClientSize.Width - loginPanel.Width) / 2, (this.ClientSize.Height - loginPanel.Height) / 2);
            //this.Controls.Add(loginPanel);

            // ====== Bouton "Back to home" ======
            LinkLabel linkBack = new LinkLabel();
            linkBack.Text = "← Back to home";
            linkBack.Font = new Font("Georgia", 10, FontStyle.Bold);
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
            // ====== Création du Panel arrondi ======
            RoundedPanel welcomeBox = new RoundedPanel();
            welcomeBox.Size = new Size(400, 100);
            welcomeBox.BackColor = Color.WhiteSmoke;
            welcomeBox.Location = new Point((loginPanel.Width - welcomeBox.Width) / 2, 60);
            welcomeBox.CornerRadius = 25;
            // ====== Label Welcome ======
            Label lblWelcome = new Label();
            lblWelcome.Text = "welcome !";
            lblWelcome.Font = new Font("Georgia", 28, FontStyle.Bold);
            lblWelcome.ForeColor = Color.DarkSlateGray;
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point((welcomeBox.Width - lblWelcome.PreferredWidth) / 2, (welcomeBox.Height - lblWelcome.PreferredHeight) / 2 + 10);
            loginPanel.Controls.Add(lblWelcome);

            // ====== "create an account" + "or sign in..." ======
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "create an account or sign in to get started with us";
            lblSubtitle.Font = new Font("Georgia", 10, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.Black;
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(30, 120);
            loginPanel.Controls.Add(lblSubtitle);

            // ====== Label Email ======
            Label lblEmail = new Label();
            lblEmail.Text = "Email";
            lblEmail.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 160);
            loginPanel.Controls.Add(lblEmail);

            // ====== TextBox Email ======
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
            TextBox txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.Size = new Size(380, 35);
            txtPassword.Location = new Point(30, 270);
            txtPassword.PasswordChar = '*';
            loginPanel.Controls.Add(txtPassword);

            // ====== "Forgot password?" (statique, sans action) ======
            Label lblForgot = new Label();
            lblForgot.Text = "forgot password ?";
            lblForgot.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblForgot.ForeColor = Color.Black;
            lblForgot.AutoSize = true;
            lblForgot.Location = new Point(300, 310);
            loginPanel.Controls.Add(lblForgot);

            // ====== Bouton "Sign In" ======
            Button btnSignIn = new Button();
            btnSignIn.Text = "Sign in";
            btnSignIn.Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold);
            btnSignIn.Size = new Size(380, 45);
            btnSignIn.BackColor = Color.Black;
            btnSignIn.ForeColor = Color.White;
            //btnSignIn.BorderRadius = 25;
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.Location = new Point(30, 340);
            btnSignIn.Click += async (s, e) =>
            {
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text;

                using (var cn = DbHelper.GetConnection())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"
SELECT r.RoleName
FROM dbo.[MembershipUser] u
JOIN dbo.MembershipRole r ON u.RoleId = r.RoleId
WHERE u.Email = @email AND u.MotDePasse = @pwd;";
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pwd", password);

                    await cn.OpenAsync();
                    var roleObj = await cmd.ExecuteScalarAsync();

                    if (roleObj != null && roleObj.ToString().Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Connexion réussie !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        var dashboard = new FormDashboard();
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Email ou mot de passe incorrect, ou vous n'êtes pas admin.", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            };
            loginPanel.Controls.Add(btnSignIn);

            // ====== Resize Adaptation ======
            this.Resize += (s, e) =>
            {
                loginPanel.Location = new Point((this.ClientSize.Width - loginPanel.Width) / 2, (this.ClientSize.Height - loginPanel.Height) / 2);
            };
        }

        private void FormConnexion_Load(object sender, EventArgs e)
        {
            // Vide
        }
    }
}
