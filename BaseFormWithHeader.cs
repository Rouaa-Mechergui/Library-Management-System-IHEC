using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public class BaseFormWithHeader : Form
    {
        protected Panel titlePanel;
        protected Label lblTitre;
        protected Panel navPanel;

        public BaseFormWithHeader(string windowTitle, string headerText)
        {
            // 1) Form
            Text = windowTitle;
            WindowState = FormWindowState.Maximized;
            BackColor = Color.White;

            // 2) Background
            BackgroundImage = Properties.Resources.biblio;
            BackgroundImageLayout = ImageLayout.Stretch;

            // 3) Title panel
            titlePanel = new Panel
            {
                Size = new Size(1400, 200),
                BackColor = Color.FromArgb(150, 0, 102, 204),
                BorderStyle = BorderStyle.None
            };
            Controls.Add(titlePanel);

            lblTitre = new Label
            {
                Text = headerText,
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true
            };
            titlePanel.Controls.Add(lblTitre);

            // 4) Navigation panel (même pour les deux forms)
            navPanel = new Panel
            {
                Size = new Size(800, 50),
                BackColor = Color.Transparent
            };
            Controls.Add(navPanel);

            // Exemple : on peut peupler navPanel ici, ou dans chaque fille…
            // navPanel.Controls.Add(new Button{…});

            // 5) Repositionnement lors du Resize
            Resize += (s, e) => RepositionHeader();
            Load += (s, e) => RepositionHeader();
        }

        private void RepositionHeader()
        {
            // centre le titre
            titlePanel.Location = new Point(
                (ClientSize.Width - titlePanel.Width) / 2,
                 20
            );
            lblTitre.Location = new Point(
                (titlePanel.Width - lblTitre.Width) / 2,
                (titlePanel.Height - lblTitre.Height) / 2
            );

            // centre navPanel juste en dessous du titre
            navPanel.Location = new Point(
                (ClientSize.Width - navPanel.Width) / 2,
                titlePanel.Bottom + 10
            );
        }
    }

}
