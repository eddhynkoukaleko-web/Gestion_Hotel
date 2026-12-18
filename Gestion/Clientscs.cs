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
using GestionClients.Classes;

namespace Gestion_Hotel.Gestion
{
    public partial class Clientscs : Form
    {
        public Clientscs()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Client cl= new Client();
            cl.Nom = nom.Text;
            cl.Prenom = prenom.Text;
            cl.CIN = cin.Text;
            cl.Telephone = telephone.Text;
            cl.Email = email.Text;
            cl.Adresse = adresse.Text;
            cl.Ville = ville.Text;
            cl.Pays = pays.Text;
            cl.DateNaissance= date_naissance.Value;
            ClientDAO op = new ClientDAO();
            op.Ajouter(cl);
            AfficherClients();

        }
        private void AfficherClients()
        {
            try
            {
                ClientDAO dao = new ClientDAO();
                DataTable dt = dao.Afficher();

                dataGridView1.DataSource = dt;

                // Configuration du DataGridView
                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dataGridView1.MultiSelect = false;

                dataGridView1.ReadOnly = true;

                dataGridView1.AllowUserToAddRows = false;

                dataGridView1.RowHeadersVisible = false;

                dataGridView1.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.AllCells;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void Clientscs_Load(object sender, EventArgs e)
        {
            AfficherClients();
        }
    }
}
