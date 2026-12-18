namespace Gestion_Hotel.Gestion
{
    partial class Chambre
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "CREATE TABLE chambres (",
            "    chambre_id INT AUTO_INCREMENT PRIMARY KEY,",
            "    numero_chambre VARCHAR(20) NOT NULL UNIQUE,",
            "    categorie_id INT NOT NULL,",
            "    etage INT DEFAULT 0,",
            "    description TEXT,",
            "    statut ENUM(\'Libre\',\'Occupee\',\'Maintenance\',\'Indisponible\')",
            "        DEFAULT \'Libre\',",
            "    actif TINYINT(1) DEFAULT 1,",
            "",
            "    CONSTRAINT fk_chambre_categorie",
            "        FOREIGN KEY (categorie_id)",
            "        REFERENCES categories_chambres(categorie_id)",
            "        ON UPDATE CASCADE",
            "        ON DELETE RESTRICT",
            ") ENGINE=InnoDB;",
            "",
            "-- "});
            this.comboBox1.Location = new System.Drawing.Point(903, 420);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 28);
            this.comboBox1.TabIndex = 0;
            // 
            // Chambre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 622);
            this.Controls.Add(this.comboBox1);
            this.Name = "Chambre";
            this.Text = "Chambre";
            this.Load += new System.EventHandler(this.Chambre_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
    }
}