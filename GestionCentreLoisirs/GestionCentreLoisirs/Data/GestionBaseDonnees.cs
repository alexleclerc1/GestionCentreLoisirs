using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using GestionCentreLoisirs.Models;


namespace GestionCentreLoisirs.Data
{
    internal class GestionBaseDonnees
    {
        string connectionString;
        static GestionBaseDonnees instance = null;
        private GestionBaseDonnees()
        {
        connectionString = "server=cours.cegep3r.info;uid=1596085;password=1596085;database=a2026_420335-345ri_eq5";
        }
        public static GestionBaseDonnees GetInstance()
        {
            if (instance == null)
                instance = new GestionBaseDonnees();

            return instance;
        }

        public bool TesterConnexion()
        {
            try
            {
                using MySqlConnection con = new MySqlConnection(connectionString);
                con.Open();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        } 
        public ObservableCollection<Activite> ChargerActivites()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT * FROM activites", con);
            ObservableCollection<Activite> activites = new ObservableCollection<Activite>();
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Activite activite = new Activite();
                activite.Id = reader.GetInt32("id");
                activite.Nom = reader.GetString("nom");
                activite.CategorieId = reader.GetInt32("categorie_id");
                activite.ImageUrl = reader.GetString("image_url");
                activite.CoutOrganisationParClient = reader.GetDecimal("cout_organisation_par_client");
                activite.PrixVenteParClient = reader.GetDecimal("prix_vente_par_client");
                activites.Add(activite);
            }
            return activites;
        }

        

        
    }
}
