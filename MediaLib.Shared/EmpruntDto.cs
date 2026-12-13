namespace MediaLib.Shared
{
    public class EmpruntDto
    {
        public int Id { get; set; }
        public int LivreId { get; set; }
        public string LivreTitre { get; set; } = string.Empty;
        public string UtilisateurId { get; set; } = string.Empty;
        public string UtilisateurNom { get; set; } = string.Empty;
        public DateTime DateEmprunt { get; set; }
        public DateTime DateRetourPrevue { get; set; }
        public DateTime? DateRetourEffective { get; set; }
        public bool EnRetard { get; set; }
    }
}
