using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace Gestion_des_etudiants
{
    public partial class Form1 : Form
    {
        private void dgvEtudiants_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // No action needed for now
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // No action needed for now
        }
        private string connString =
    "Host=localhost;Port=5432;Database=ecole_db;Username=postgres;Password=romayssaa@2007;";
        private void ChargerDonnees()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string query = "SELECT * FROM etudiants ORDER BY id ASC";

                    using (var adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dgvEtudiants.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ChargerDonnees();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string query = "INSERT INTO etudiants (nom, prenom, email) " +
                                   "VALUES (@nom, @prenom, @email)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("nom", txtNom.Text.Trim());
                        cmd.Parameters.AddWithValue("prenom", txtPrenom.Text.Trim());
                        cmd.Parameters.AddWithValue("email", txtEmail.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Étudiant ajouté avec succès !");

                txtNom.Clear();
                txtPrenom.Clear();
                txtEmail.Clear();

                ChargerDonnees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'insertion : " + ex.Message);
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerDonnees();

            MessageBox.Show("Liste des étudiants actualisée !");
        }
    }
}
