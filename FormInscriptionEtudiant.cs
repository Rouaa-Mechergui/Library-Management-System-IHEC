using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormInscriptionEtudiant : Form
    {
        public FormInscriptionEtudiant()
        {
            InitializeComponent();
            this.Text = "Inscription Étudiant - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.image_8; // Ton image d'école
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Panel semi-transparent au centre ======
            RoundedPanel registerPanel = new RoundedPanel();
            registerPanel.Size = new Size(500, 550);
            registerPanel.Location = new Point((this.ClientSize.Width - registerPanel.Width) / 2, 100);
            registerPanel.CornerRadius = 40;
            //registerPanel.BackColor = Color.FromArgb(220, 255, 220, 180); // Jaune clair semi-transparent
            //registerPanel.Location = new Point((this.ClientSize.Width - registerPanel.Width) / 2, (this.ClientSize.Height - registerPanel.Height) / 2);
            this.Controls.Add(registerPanel);

            // ====== Bouton "Back to home" ======
            LinkLabel linkBack = new LinkLabel();
            linkBack.Text = "← Back to home";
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
            registerPanel.Controls.Add(linkBack);

            // ====== Lien "Already have account ? Sign in" ======
            LinkLabel linkSignIn = new LinkLabel();
            linkSignIn.Text = "Sign in";
            linkSignIn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            linkSignIn.LinkColor = Color.Blue;
            linkSignIn.Location = new Point(320, 20);
            linkSignIn.AutoSize = true;
            linkSignIn.Click += (s, e) =>
            {
                this.Hide();
                using (var f = new FormConnexionEtudiant())
                    f.ShowDialog();
                this.Close();
            };
            registerPanel.Controls.Add(linkSignIn);

            // ====== Label "Create your account" ======
            Label lblTitle = new Label();
            lblTitle.Text = "Create your account";
            lblTitle.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point((registerPanel.Width - lblTitle.PreferredWidth) / 2,40);
            registerPanel.Controls.Add(lblTitle);

            // ====== First Name ======
            Label lblFirstName = new Label { Text = "First name", Font = new Font("Segoe UI", 12), Location = new Point(30, 120), AutoSize = true };
            registerPanel.Controls.Add(lblFirstName);
            //RoundedTextBox txtFirstName = new RoundedTextBox();
            //txtFirstName.PlaceholderText = "First name";
            //txtFirstName.Size = new Size(200, 30);
            //txtFirstName.Location = new Point(30, 150); // Exemple
            //registerPanel.Controls.Add(txtFirstName);
            //registerPanel.Controls.Add(txtFirstName);
            TextBox txtFirstName = new TextBox { Font = new Font("Segoe UI", 12), Size = new Size(200, 30), Location = new Point(30, 150) };
            registerPanel.Controls.Add(txtFirstName);

            // ====== Last Name ======
            Label lblLastName = new Label { Text = "Last name", Font = new Font("Segoe UI", 12), Location = new Point(260, 120), AutoSize = true };
            registerPanel.Controls.Add(lblLastName);
            TextBox txtLastName = new TextBox { Font = new Font("Segoe UI", 12), Size = new Size(200, 30), Location = new Point(260, 150) };
            //RoundedTextBox txtLastName = new RoundedTextBox();
            //txtLastName.PlaceholderText = "Last name";
            //txtLastName.Size = new Size(200, 30);
            //txtLastName.Location = new Point(260, 150); // Exemple
            //registerPanel.Controls.Add(txtLastName);
            registerPanel.Controls.Add(txtLastName);

            // ====== Email ======
            Label lblEmail = new Label { Text = "Email", Font = new Font("Segoe UI", 12), Location = new Point(30, 200), AutoSize = true };
            registerPanel.Controls.Add(lblEmail);
            TextBox txtEmail = new TextBox { Font = new Font("Segoe UI", 12), Size = new Size(300, 40), Location = new Point(50, 230) };
            //RoundedTextBox txtEmail = new RoundedTextBox();
            //txtEmail.PlaceholderText = "Email";
            //txtEmail.Size = new Size(300, 40);
            //txtEmail.Location = new Point(50, 230); // Exemple
            registerPanel.Controls.Add(txtEmail);


            // ====== Password ======
            Label lblPassword = new Label { Text = "Password", Font = new Font("Segoe UI", 12), Location = new Point(30, 280), AutoSize = true };
            registerPanel.Controls.Add(lblPassword);
            //RoundedTextBox txtPassword = new RoundedTextBox();
            //txtPassword.PlaceholderText = " Password ";
            //txtPassword.Size = new Size(430, 30);
            //txtPassword.Location = new Point(30, 310); // Exemple
            TextBox txtPassword = new TextBox { Font = new Font("Segoe UI", 12), Size = new Size(430, 30), Location = new Point(30, 310), PasswordChar = '*' };
            registerPanel.Controls.Add(txtPassword);

            // ====== Checkbox Terms and Conditions ======
            CheckBox chkTerms = new CheckBox();
            chkTerms.Text = "I have accepted the terms and conditions";
            chkTerms.Font = new Font("Segoe UI", 10);
            chkTerms.AutoSize = true;
            chkTerms.Location = new Point(30, 360);
            registerPanel.Controls.Add(chkTerms);

            // ====== Bouton "Create Account" ======
            Button btnCreateAccount = new Button();
            btnCreateAccount.Text = "Create Account";
            btnCreateAccount.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnCreateAccount.Size = new Size(430, 50);
            btnCreateAccount.BackColor = Color.Olive;
            btnCreateAccount.ForeColor = Color.White;
            btnCreateAccount.FlatStyle = FlatStyle.Flat;
            btnCreateAccount.Location = new Point(30, 410);
            btnCreateAccount.Click += (s, e) =>
            {
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                    string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!chkTerms.Checked)
                {
                    MessageBox.Show("Vous devez accepter les conditions d'utilisation.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insertion SQL dans la table User
                using (var cn = DbHelper.GetConnection())
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"
INSERT INTO [MembershipUser] (Nom, Prenom, Email, MotDePasse, RoleId, IsVerified)
VALUES (@nom, @prenom, @email, @pwd, 2, 0);";
                    cmd.Parameters.AddWithValue("@nom", lastName);
                    cmd.Parameters.AddWithValue("@prenom", firstName);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pwd", password);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Inscription réussie !\nVeuillez attendre la validation par l'administrateur.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Rediriger vers la page de connexion
                this.Hide();
                using (var login = new FormConnexionEtudiant())
                    login.ShowDialog();
                this.Close();
            };
            registerPanel.Controls.Add(btnCreateAccount);

            // ====== Resize Adaptation ======
            this.Resize += (s, e) =>
            {
                registerPanel.Location = new Point((this.ClientSize.Width - registerPanel.Width) / 2, (this.ClientSize.Height - registerPanel.Height) / 2);
            };
        }

        private void FormInscriptionEtudiant_Load(object sender, EventArgs e)
        {
            // Rien ici
        }
    }
}
