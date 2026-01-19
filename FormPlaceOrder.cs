using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestion_biblio_ihec
{
    public partial class FormPlaceOrder: Form
    {
        public FormPlaceOrder()
        {
            InitializeComponent();
            this.Text = "Place Order - IHEC";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // ====== Background Image ======
            this.BackgroundImage = Properties.Resources.biblio;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ====== Title Panel (Center) ======
            Panel titlePanel = new Panel();
            titlePanel.Size = new Size(700, 100);
            titlePanel.Location = new Point((this.ClientSize.Width - 700) / 2, 50);
            titlePanel.BackColor = Color.FromArgb(150, 0, 64, 128); // Bleu semi-transparent
            titlePanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(titlePanel);

            Label lblTitle = new Label();
            lblTitle.Text = "Système de Gestion de Bibliothèque\nIHEC";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.AutoSize = true;
            titlePanel.Controls.Add(lblTitle);
            lblTitle.Location = new Point((titlePanel.Width - lblTitle.Width) / 2, (titlePanel.Height - lblTitle.Height) / 2);

            // ====== Navigation Panel (Below Title) ======
            Panel navPanel = new Panel();
            navPanel.Size = new Size(700, 60);
            navPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 160);
            navPanel.BackColor = Color.Transparent;
            this.Controls.Add(navPanel);

            // Navigation Buttons
            Button btnBooksSearch = new Button();
            btnBooksSearch.Text = "Book Search";
            btnBooksSearch.Font = new Font("Segoe UI", 12);
            btnBooksSearch.Size = new Size(120, 40);
            btnBooksSearch.Location = new Point(10, 10);
            btnBooksSearch.BackColor = Color.FromArgb(0, 64, 128);
            btnBooksSearch.ForeColor = Color.White;
            btnBooksSearch.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnBooksSearch);

            Button btnViewDataInfo = new Button();
            btnViewDataInfo.Text = "View Data Info";
            btnViewDataInfo.Font = new Font("Segoe UI", 12);
            btnViewDataInfo.Size = new Size(120, 40);
            btnViewDataInfo.Location = new Point(140, 10);
            btnViewDataInfo.BackColor = Color.FromArgb(0, 64, 128);
            btnViewDataInfo.ForeColor = Color.White;
            btnViewDataInfo.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnViewDataInfo);

            Button btnReturnBook = new Button();
            btnReturnBook.Text = "Return Book";
            btnReturnBook.Font = new Font("Segoe UI", 12);
            btnReturnBook.Size = new Size(120, 40);
            btnReturnBook.Location = new Point(270, 10);
            btnReturnBook.BackColor = Color.FromArgb(0, 64, 128);
            btnReturnBook.ForeColor = Color.White;
            btnReturnBook.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnReturnBook);

            Button btnPlaceOrder = new Button();
            btnPlaceOrder.Text = "Place Order";
            btnPlaceOrder.Font = new Font("Segoe UI", 12);
            btnPlaceOrder.Size = new Size(120, 40);
            btnPlaceOrder.Location = new Point(400, 10);
            btnPlaceOrder.BackColor = Color.FromArgb(0, 64, 128);
            btnPlaceOrder.ForeColor = Color.White;
            btnPlaceOrder.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnPlaceOrder);

            Button btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Font = new Font("Segoe UI", 12);
            btnLogout.Size = new Size(120, 40);
            btnLogout.Location = new Point(530, 10);
            btnLogout.BackColor = Color.FromArgb(0, 64, 128);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            navPanel.Controls.Add(btnLogout);

            // ====== Order Panel (Centered Below Navigation) ======
            Panel orderPanel = new Panel();
            orderPanel.Size = new Size(500, 350);
            orderPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 350) / 2);
            orderPanel.BackColor = Color.FromArgb(150, 0, 64, 128); // Bleu semi-transparent
            orderPanel.BorderStyle = BorderStyle.None;
            this.Controls.Add(orderPanel);

            // Place Order Label
            Label lblPlaceOrder = new Label();
            lblPlaceOrder.Text = "Place Order";
            lblPlaceOrder.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblPlaceOrder.ForeColor = Color.White;
            lblPlaceOrder.AutoSize = true;
            lblPlaceOrder.Location = new Point(20, 20);
            orderPanel.Controls.Add(lblPlaceOrder);

            // Book Name Label and TextBox
            Label lblBookName = new Label();
            lblBookName.Text = "Book Name";
            lblBookName.Font = new Font("Segoe UI", 12);
            lblBookName.AutoSize = true;
            lblBookName.Location = new Point(20, 60);
            orderPanel.Controls.Add(lblBookName);

            TextBox txtBookName = new TextBox();
            txtBookName.Text = "Secret Agent";
            txtBookName.Font = new Font("Segoe UI", 12);
            txtBookName.Size = new Size(200, 30);
            txtBookName.Location = new Point(150, 55);
            txtBookName.ReadOnly = true;
            orderPanel.Controls.Add(txtBookName);

            // Author Name Label and TextBox
            Label lblAuthorName = new Label();
            lblAuthorName.Text = "Author Name";
            lblAuthorName.Font = new Font("Segoe UI", 12);
            lblAuthorName.AutoSize = true;
            lblAuthorName.Location = new Point(20, 100);
            orderPanel.Controls.Add(lblAuthorName);

            TextBox txtAuthorName = new TextBox();
            txtAuthorName.Text = "Joseph Conrad";
            txtAuthorName.Font = new Font("Segoe UI", 12);
            txtAuthorName.Size = new Size(200, 30);
            txtAuthorName.Location = new Point(150, 95);
            txtAuthorName.ReadOnly = true;
            orderPanel.Controls.Add(txtAuthorName);

            // Student Id Label and TextBox
            Label lblStudentId = new Label();
            lblStudentId.Text = "Student Id";
            lblStudentId.Font = new Font("Segoe UI", 12);
            lblStudentId.AutoSize = true;
            lblStudentId.Location = new Point(20, 140);
            orderPanel.Controls.Add(lblStudentId);

            TextBox txtStudentId = new TextBox();
            txtStudentId.Text = "101";
            txtStudentId.Font = new Font("Segoe UI", 12);
            txtStudentId.Size = new Size(200, 30);
            txtStudentId.Location = new Point(150, 135);
            txtStudentId.ReadOnly = true;
            orderPanel.Controls.Add(txtStudentId);

            // Student Name Label and TextBox
            Label lblStudentName = new Label();
            lblStudentName.Text = "Student Name";
            lblStudentName.Font = new Font("Segoe UI", 12);
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(20, 180);
            orderPanel.Controls.Add(lblStudentName);

            TextBox txtStudentName = new TextBox();
            txtStudentName.Text = "John";
            txtStudentName.Font = new Font("Segoe UI", 12);
            txtStudentName.Size = new Size(200, 30);
            txtStudentName.Location = new Point(150, 175);
            txtStudentName.ReadOnly = true;
            orderPanel.Controls.Add(txtStudentName);

            // Issue Date Label and TextBox
            Label lblIssueDate = new Label();
            lblIssueDate.Text = "Issue Date";
            lblIssueDate.Font = new Font("Segoe UI", 12);
            lblIssueDate.AutoSize = true;
            lblIssueDate.Location = new Point(20, 220);
            orderPanel.Controls.Add(lblIssueDate);

            TextBox txtIssueDate = new TextBox();
            txtIssueDate.Text = "12/12/2021";
            txtIssueDate.Font = new Font("Segoe UI", 12);
            txtIssueDate.Size = new Size(200, 30);
            txtIssueDate.Location = new Point(150, 215);
            txtIssueDate.ReadOnly = true;
            orderPanel.Controls.Add(txtIssueDate);

            // Expiriy Date Label and TextBox
            Label lblExpiriyDate = new Label();
            lblExpiriyDate.Text = "Expiriy Date";
            lblExpiriyDate.Font = new Font("Segoe UI", 12);
            lblExpiriyDate.AutoSize = true;
            lblExpiriyDate.Location = new Point(20, 260);
            orderPanel.Controls.Add(lblExpiriyDate);

            TextBox txtExpiriyDate = new TextBox();
            txtExpiriyDate.Text = "12/01/2022";
            txtExpiriyDate.Font = new Font("Segoe UI", 12);
            txtExpiriyDate.Size = new Size(200, 30);
            txtExpiriyDate.Location = new Point(150, 255);
            txtExpiriyDate.ReadOnly = true;
            orderPanel.Controls.Add(txtExpiriyDate);

            // Place Order Button
            Button btnPlaceOrderAction = new Button();
            btnPlaceOrderAction.Text = "Place Order";
            btnPlaceOrderAction.Font = new Font("Segoe UI", 12);
            btnPlaceOrderAction.Size = new Size(120, 40);
            btnPlaceOrderAction.Location = new Point(350, 290);
            btnPlaceOrderAction.BackColor = Color.White;
            btnPlaceOrderAction.ForeColor = Color.Black;
            btnPlaceOrderAction.FlatStyle = FlatStyle.Flat;
            orderPanel.Controls.Add(btnPlaceOrderAction);

            // Adjust positions when the form is resized
            this.Resize += (s, e) =>
            {
                titlePanel.Location = new Point((this.ClientSize.Width - 700) / 2, 50);
                lblTitle.Location = new Point((titlePanel.Width - lblTitle.Width) / 2, (titlePanel.Height - lblTitle.Height) / 2);
                navPanel.Location = new Point((this.ClientSize.Width - 700) / 2, 160);
                orderPanel.Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 350) / 2);
            };
        }

        private void FormPlaceOrder_Load(object sender, EventArgs e)
        {
            // Laisser vide car l'initialisation est dans le constructeur
        }
    }
}