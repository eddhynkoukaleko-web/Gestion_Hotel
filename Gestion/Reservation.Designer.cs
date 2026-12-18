namespace Gestion_Hotel.Gestion
{
    partial class Reservation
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
            "CREATE TABLE reservations (",
            "    reservation_id INT AUTO_INCREMENT PRIMARY KEY,",
            "",
            "    numero_reservation VARCHAR(30) NOT NULL UNIQUE,",
            "",
            "    client_id INT NOT NULL,",
            "    chambre_id INT NOT NULL,",
            "    pension_id INT NOT NULL,",
            "    promotion_id INT NULL,",
            "    utilisateur_id INT NOT NULL,",
            "",
            "    date_reservation DATETIME DEFAULT CURRENT_TIMESTAMP,",
            "    date_arrivee DATE NOT NULL,",
            "    date_depart DATE NOT NULL,",
            "",
            "    nombre_adultes INT NOT NULL DEFAULT 1,",
            "    nombre_enfants INT DEFAULT 0,",
            "",
            "    nombre_nuits INT NOT NULL,",
            "",
            "    prix_nuit DECIMAL(10,2) NOT NULL,",
            "    prix_initial DECIMAL(10,2) NOT NULL DEFAULT 0,",
            "    montant_remise DECIMAL(10,2) DEFAULT 0,",
            "    montant_total DECIMAL(10,2) NOT NULL,",
            "",
            "    montant_paye DECIMAL(10,2) DEFAULT 0,",
            "    reste_a_payer DECIMAL(10,2) NOT NULL,",
            "",
            "    statut ENUM(",
            "        \'En attente\',",
            "        \'Confirmee\',",
            "        \'En cours\',",
            "        \'Terminee\',",
            "        \'Annulee\'",
            "    ) DEFAULT \'En attente\',",
            "",
            "    observations TEXT,",
            "",
            "    CONSTRAINT fk_reservation_client",
            "        FOREIGN KEY (client_id)",
            "        REFERENCES clients(client_id)",
            "        ON UPDATE CASCADE",
            "        ON DELETE RESTRICT,",
            "",
            "    CONSTRAINT fk_reservation_chambre",
            "        FOREIGN KEY (chambre_id)",
            "        REFERENCES chambres(chambre_id)",
            "        ON UPDATE CASCADE",
            "        ON DELETE RESTRICT,",
            "",
            "    CONSTRAINT fk_reservation_pension",
            "        FOREIGN KEY (pension_id)",
            "        REFERENCES types_pension(pension_id)",
            "        ON UPDATE CASCADE",
            "        ON DELETE RESTRICT,",
            "",
            "    CONSTRAINT fk_reservation_promotion",
            "        FOREIGN KEY (promotion_id)",
            "        REFERENCES promotions(promotion_id)",
            "        ON UPDATE CASCADE",
            "        ON DELETE SET NULL,",
            "",
            "    CONSTRAINT fk_reservation_utilisateur",
            "        FOREIGN KEY (utilisateur_id)",
            "        REFERENCES utilisateurs(utilisateur_id)",
            "        ON UPDATE CASCADE",
            "        ON DELETE RESTRICT,",
            "",
            "    INDEX idx_dates_reservation (date_arrivee, date_depart),",
            "    INDEX idx_statut_reservation (statut),",
            "    INDEX idx_reservation_client (client_id),",
            "    INDEX idx_reservation_chambre (chambre_id)",
            ") ENGINE=InnoDB;"});
            this.comboBox1.Location = new System.Drawing.Point(635, 441);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 28);
            this.comboBox1.TabIndex = 0;
            // 
            // Reservation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 641);
            this.Controls.Add(this.comboBox1);
            this.Name = "Reservation";
            this.Text = "Reservation";
            this.Load += new System.EventHandler(this.Reservation_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
    }
}