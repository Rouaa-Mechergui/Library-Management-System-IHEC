using System;
using System.Drawing;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormWelcome : Form
    {
        private Label lblTitle;
        private RoundedButton btnGetStarted;

        public FormWelcome()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // ==== Fenêtre principale ====
            this.Text = "IHEC Carthage Library - Welcome";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackgroundImage = Properties.Resources.image_1;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.BackColor = Color.White;

            // ==== Titre principal ====
            // ==== Label de titre centré ====
            Label lblTitle = new Label
            {
                Text = "IHEC Carthage Library",
                AutoSize = true,
                Font = new Font("Segoe Script",50, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.Transparent
            };
            lblTitle.Location = new Point(
                (this.ClientSize.Width - lblTitle.PreferredWidth) / 2,
                330
            );
            lblTitle.Anchor = AnchorStyles.Top;
            this.Controls.Add(lblTitle);


            // ==== Bouton "Get Started" ====

             btnGetStarted = new RoundedButton
            {
                Text = "Get started",
                Size = new Size(200, 60),
                Location = new Point((this.ClientSize.Width - 200) / 2, (this.ClientSize.Height - 100) / 2 + 100),
                BackColor = Color.Teal,
                BackgroundColor = Color.FromArgb(100, 173, 216, 230),
                ForeColor = Color.Black,
                Font = new Font("Segoe Script", 16, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnGetStarted.FlatAppearance.BorderSize = 0;
            btnGetStarted.Click += BtnGetStarted_Click;
            this.Controls.Add(btnGetStarted);

            // ==== Ajustement dynamique au redimensionnement ====
            this.Resize += (s, e) =>
            {
                btnGetStarted.Location = new Point(
                    (this.ClientSize.Width - btnGetStarted.Width) / 2,
                    (this.ClientSize.Height - btnGetStarted.Height) / 2 + 100
                );
                lblTitle.Location = new Point(
                    (this.ClientSize.Width - lblTitle.PreferredWidth) / 2,
                    330
                );
            };
        }

        private void BtnGetStarted_Click(object sender, EventArgs e)
        {
            
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Hide();
            //using (var form1 = new Form1())
            //form1.ShowDialog();
            //this.Close();
        }
        private void FormWelcome_Load(object sender, EventArgs e)
        {
            // ce handler peut rester vide
            // ou disparaître si vous n’en avez plus besoin
        }
    }
}
