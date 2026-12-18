
# Portal Showcase

## 1. Présentation du projet

Portal Showcase est une plateforme web qui permet aux étudiants de créer leur compte, de publier leurs projets dans un portfolio et de présenter leurs réalisations.

La plateforme permet également aux professeurs d'évaluer les projets et aux employeurs de consulter les portfolios publiés.

## 2. Fonctionnalités principales

- Création de compte et connexion des étudiants.
- Soumission de projets avec titre, description et lien GitHub.
- Téléversement de captures d'écran.
- Évaluation des projets par les professeurs.
- Consultation des notes et des rétroactions.
- Recherche et consultation des portfolios publiés.

## 3. Technologies utilisées

- C#
- ASP.NET Core
- .NET 11
- Entity Framework Core
- SQL Server Express
- Git et GitHub
- Visual Studio Code

## 4. Organisation du projet

- Controllers : gestion des requêtes.
- Data : contexte de la base de données.
- DTOs : objets de transfert de données.
- Models : modèles de données.
- Services : logique des services.
- Views : interfaces utilisateur.
- wwwroot : fichiers statiques (CSS, JavaScript et images).

## 5. Base de données

Nom de la base de données : PortalShowcaseDb

Tables principales :
- Students
- Portfolios
- Projects
- Evaluations

## 6. Évaluation des projets, notes et rétroactions

Les professeurs peuvent attribuer ou modifier une note et une rétroaction pour un projet. Les notes peuvent ensuite être consultées par projet ou par portfolio.

| Méthode | Route | Fonction |
| --- | --- | --- |
| `POST` | `/api/projects/{projectId}/evaluation` | Attribue une première note et une rétroaction à un projet. |
| `PUT` | `/api/projects/{projectId}/evaluation` | Ajoute ou met à jour la note et la rétroaction d'un projet. |
| `GET` | `/api/projects/{projectId}/evaluation` | Consulte la note et la rétroaction d'un projet. |
| `GET` | `/api/portfolios/{portfolioId}/evaluations` | Consulte les notes et rétroactions des projets d'un portfolio. |

La note doit être comprise entre 0 et 100, et la rétroaction ne peut pas dépasser 2 000 caractères. Un projet ne peut avoir qu'une seule évaluation.

**Accès :** le projet n'a pas encore de système de connexion opérationnel. Les routes d'évaluation ne vérifient donc pas encore que la personne est professeure ou l'étudiant concerné.

## 7. Recherche des portfolios publiés

La recherche porte uniquement sur les portfolios publiés et accepte un mot-clé dans le titre, la description, le nom de l'étudiant ou les projets.

| Méthode | Route | Fonction |
| --- | --- | --- |
| `GET` | `/api/portfolios?search=web&page=1&pageSize=20` | Recherche les portfolios publiés avec pagination; la taille d'une page est limitée à 100 résultats. |

## 8. Installation et exécution

### Prérequis

- .NET SDK 11
- SQL Server Express
- Git

### Étapes

1. Cloner le dépôt GitHub.
2. Ouvrir le projet dans Visual Studio Code.
3. Configurer la chaîne de connexion SQL Server dans appsettings.json.
4. Ouvrir le terminal dans le dossier du projet.
5. Exécuter les commandes suivantes :

```bash
dotnet restore
dotnet ef database update
dotnet run
```

6. Ouvrir l'adresse locale affichée dans le terminal.

## 9. Équipe du projet

- Aziza Benhaddad
- Flora Ait Mebarek
- Lila Abadja

### Tâches de Lila Abadja

- Évaluation des projets.
- Consultation des notes et des rétroactions.
- Recherche et consultation des portfolios publiés.

## 10. Collaboration

Le projet est réalisé dans le cadre de l'évaluation UA3 – Git et GitHub.

Chaque membre contribue au projet par des commits personnels et des Pull Requests.