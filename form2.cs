using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gestion_Hotel.Classe;
using Gestion_Hotel.Etats_et_rapport;
using Gestion_Hotel.Gestion;
using Gestion_Hotel.Parametres;

namespace Gestion_Hotel
{
    public partial class form2 : Form
    {
        public form2()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void form2_Load(object sender, EventArgs e)
        {

        }

        private void clientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void chambreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Chambre CH= new Chambre();
            CH.Show();

        }

        private void promotionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Promotions P= new Promotions();
            P.Show();
        }

        private void reservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reservation R= new Reservation();
            R.Show();
        }

        private void categorieDeChambreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Categorie_de_chambre CC= new Categorie_de_chambre();
            CC.Show();
        }

        private void rapportMensuelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Rapport_mensuel RM= new Rapport_mensuel();
            RM.Show();
        }

        private void facturesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Factures F= new Factures();
            F.Show();
        }

        private void recettesJournalièresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Recettes_journalières RJ = new Recettes_journalières();
            RJ.Show();
        }

        private void tarifsDesChambresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Tarifs_chambres TC= new Tarifs_chambres();
            TC.Show();
        }

        private void modesDePaiementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Modes_de_paiement MP= new Modes_de_paiement();
            MP.Show();
        }

        private void typesDePensionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Types_de_pension TP= new Types_de_pension();
            TP.Show();
        }

        private void utilisateursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Utilisateurs U= new Utilisateurs();
            U.Show();
        }
    }
}
