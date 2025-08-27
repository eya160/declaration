namespace PlateformeDeclaration.Models
{
	public class DemandeConseil
	{
		public int Id { get; set; }
		public string Matricule { get; set; } = "";
		public string NomPrenom { get; set; } = "";
		public string Email { get; set; } = "";
		public string? Telephone { get; set; }
		public DateTime DateDemande { get; set; } = DateTime.Now;
		public string Objet { get; set; } = "";
		public string Description { get; set; } = "";
		public string? FichierPath { get; set; }
	}
}
