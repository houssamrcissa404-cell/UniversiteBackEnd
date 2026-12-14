# API Universite

La version actuelle protege les routes etudiant par JWT : [voir le chapitre 7](Chapitre7.md).

# Chapitre 5 : couche Entry Points

L’API transmet les requêtes aux cas d’usage du Domain. Elle ne manipule pas directement les tables depuis les contrôleurs.

| Requête | Résultat |
| --- | --- |
| `POST /api/etudiant` | `201 Created` avec le DTO et l’URL de l’étudiant ; `400` si la demande n’est pas valide. |
| `GET /api/etudiant/{id}` | `200 OK` avec le DTO, ou `404` si l’identifiant est inconnu. |

Exemple de corps pour le POST :

```json
{ "numEtud": "E2026001", "nom": "Martin", "prenom": "Camille", "email": "camille@example.test" }
```

## Essai dans Rider

Choisir **UniversiteRestApi (demo SQLite)**, démarrer et ouvrir `http://localhost:5000/swagger`. Le profil utilise une base locale de démonstration, ignorée par Git.

## Connexion MySQL du TP

Créer ou sélectionner le schéma `universitedb` dans MySQL. Renseigner la chaîne de connexion dans les secrets utilisateur du projet (clé `ConnectionStrings:MySqlConnection`) ou la variable d’environnement `ConnectionStrings__MySqlConnection`. Format : `Server=localhost;Port=3306;Database=universitedb;User Id=...;Password=...;`. Ne pas placer le véritable mot de passe dans un fichier versionné.

Lancer ensuite le profil **UniversiteRestApi**. Le démarrage ne supprime pas de base existante.

## Jeu de données (chapitre 6)

Le profil SQLite de démonstration active Database:SeedDemoData. Au démarrage, il ajoute 6 étudiants fictifs, 4 parcours, 4 UE et 9 notes. Un nouveau lancement ne duplique pas les données et ne supprime pas la base. Pour démarrer sans ces données, désactiver Database:SeedDemoData. Le profil MySQL ne charge pas ce jeu de données.
