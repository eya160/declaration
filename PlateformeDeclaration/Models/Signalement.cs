namespace PlateformeDeclaration.Models
{
    public class Signalement
    {
        public int Id { get; set; }
        public string? NomPrenom { get; set; }    // Auto si connecté
        public string? Matricule { get; set; }
        public string? Email { get; set; }
        public string Objet { get; set; } = "";
        public string Description { get; set; } = "";
        public string PersonnesConcernees { get; set; } = "";
        public DateTime DateObservation { get; set; }
        public string? JustificatifPath { get; set; }
    }
}

