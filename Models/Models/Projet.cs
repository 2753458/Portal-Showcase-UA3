// UC-3 : Classe Projet - Diagramme de classes
// Auteure : Flora
namespace PortalShowcase.Models
{
    public class Projet
    {
        public string Titre { get; set; }
        public string Description { get; set; }
        public string LienGitHub { get; set; }
        public string Statut { get; set; } = "brouillon";
        public List<CaptureEcran> Captures { get; set; } = new List<CaptureEcran>();

        // Diagramme de classes : ajouterCapture(capture)
        public void AjouterCapture(CaptureEcran capture)
        {
            Captures.Add(capture);
        }
    }
}
