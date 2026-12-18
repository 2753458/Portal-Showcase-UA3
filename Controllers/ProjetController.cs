// ProjetController - Diagramme de séquence 3
// Auteure : Flora
// FormulaireSoumissionUI -> ProjetController -> Projet -> CaptureEcran
using PortalShowcase.Models;

namespace PortalShowcase.Controllers
{
    public class ProjetController
    {
        // validerChampsObligatoires(titre, description, lienGitHub)
        public bool ValiderChampsObligatoires(string titre, string description, string lienGitHub)
        {
            return !string.IsNullOrWhiteSpace(titre)
                && !string.IsNullOrWhiteSpace(description)
                && !string.IsNullOrWhiteSpace(lienGitHub);
        }

        // soumettreProjet(etudiant, titre, description, lienGitHub, captures)
        public string SoumettreProjet(string titre, string description, string lienGitHub, List<CaptureEcran> captures)
        {
            if (!ValiderChampsObligatoires(titre, description, lienGitHub))
            {
                return "Veuillez remplir titre, description et lien GitHub";
            }

            var projet = new Projet { Titre = titre, Description = description, LienGitHub = lienGitHub };

            // loop [Pour chaque capture]
            foreach (var capture in captures)
            {
                // alt [Taille <= 5 Mo ET extension valide]
                if (!capture.ValiderTaille(5.0) || !capture.ValiderExtension())
                {
                    return "Fichier rejeté : " + capture.NomFichier + " > 5 Mo ou format invalide";
                }
                capture.EnregistrerStockage();
                projet.AjouterCapture(capture);
            }

            // Portfolio.publierProjetDansPortfolio()
            projet.Statut = "publié";
            return "Projet publié dans la vitrine";
        }
    }
}
