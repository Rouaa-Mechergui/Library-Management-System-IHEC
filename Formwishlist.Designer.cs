namespace gestion_biblio_ihec
{
    partial class FormWishlist
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // 1) Les champs de votre template commun
        private System.Windows.Forms.Panel titlePanel;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Panel navPanel;
        private System.Windows.Forms.Button btnDeconnexion;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormWishlist
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "FormWishlist";
            this.Load += new System.EventHandler(this.FormWishlist_Load);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
