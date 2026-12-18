namespace Gestion_Hotel.Gestion
{
    partial class Promotions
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
            "CREATE TABLE promotions (",
            "    promotion_id INT AUTO_INCREMENT PRIMARY KEY,",
            "    nom_promotion VARCHAR(150) NOT NULL,",
            "    description TEXT,",
            "",
            "    type_reduction ENUM(\'Pourcentage\',\'Montant fixe\')",
            "        NOT NULL,",
            "",
            "    valeur_reduction DECIMAL(10,2) NOT NULL,",
            "",
            "    date_debut DATE NOT NULL,",
            "    date_fin DATE NOT NULL,",
            "",
            "    categorie_id INT NULL,",
            "    actif TINYINT(1) DEFAULT 1,",
            "",
            "    CONSTRAINT fk_promotion_categorie",
            "        FOREIGN KEY (categorie_id)",
            "        REFERENCES categories_chambres(categorie_id)",
            "        ON UPDATE CASCADE",
            "        ON DELETE SET NULL",
            ") ENGINE=InnoDB;",
            "",
            "-- "});
            this.comboBox1.Location = new System.Drawing.Point(882, 421);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 28);
            this.comboBox1.TabIndex = 0;
            // 
            // Promotions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 645);
            this.Controls.Add(this.comboBox1);
            this.Name = "Promotions";
            this.Text = "Promotions";
            this.Load += new System.EventHandler(this.Promotions_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
    }
}