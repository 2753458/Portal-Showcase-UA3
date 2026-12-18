// UC-3 / Diagramme de séquence 3 : Soumission d'un projet
// Auteure : Flora - Classe CaptureEcran

namespace PortalShowcase.Models
{
    public class CaptureEcran
    {
        public string NomFichier { get; set; }
        public long Taille { get; set; } // en octets
        public string Extension { get; set; }

        // Diagramme de séquence : validerTailleEtExtension(capture, maxMo=5)
        public bool ValiderTaille(double maxMo = 5.0)
        {
            return Taille <= maxMo * 1024 * 1024;
        }

        public bool ValiderExtension()
        {
            string ext = Extension.ToLower();
            return ext == "jpg" || ext == "jpeg" || ext == "png";
        }

        // StorageMiddleware : enregistrerStockage()
        public string EnregistrerStockage()
        {
            return "storage/" + NomFichier;
        }
    }
}
