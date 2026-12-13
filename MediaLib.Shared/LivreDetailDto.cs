namespace MediaLib.Shared
{
    public class LivreDetailDto
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string? Resume { get; set; }
        public int AnneePublication { get; set; }
        public int NombreExemplaires { get; set; }
        public int NombreDisponibles { get; set; }
        public string? CouvertureUrl { get; set; }
        public int AuteurId { get; set; }
        public string AuteurNom { get; set; } = string.Empty;
        public string AuteurPrenom { get; set; } = string.Empty;
        public int CategorieId { get; set; }
        public string CategorieLibelle { get; set; } = string.Empty;
    }
}
