using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionCentreLoisirs.Models
{
    internal class Activite
    {
        public int Id { get; set; }
        public string Nom {  get; set; } = string.Empty;
        public int CategorieId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public decimal CoutOrganisationParClient { get; set; }
        public decimal PrixVenteParClient { get; set; }
    }
}
