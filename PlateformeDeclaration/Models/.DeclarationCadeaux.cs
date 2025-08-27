namespace PlateformeDeclaration.Models
{
    public class DeclarationCadeaux
    {
        public int Id { get; set; }
        public string Matricule { get; set; } = "";
        public DateTime DateDeclaration { get; set; } = DateTime.Now;
        public DateTime DateReception { get; set; }
        public string Description { get; set; } = "";
        public decimal ValeurEstimee { get; set; }
        public string DonneurIdentite { get; set; } = "";
        public string RelationAvecBanque { get; set; } = "";
        public string Circonstances { get; set; } = "";
        public string? JustificatifPath { get; set; }
        public bool CertifieExact { get; set; }
    }
}

