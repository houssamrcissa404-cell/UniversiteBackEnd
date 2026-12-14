# Chapitre 7 : sécurisation

ASP.NET Core Identity stocke les comptes, les rôles et les empreintes des mots de passe. Le Domain porte les règles d’accès sans dépendre d’Identity. Les dépôts de compte utilisent des identifiants Identity de type chaîne et passent par les managers, pas par le CRUD générique à clé numérique.

| Route | Autorisation |
| --- | --- |
| `POST /api/Account/login` | Ouverte. Envoie `email` et `password` ; retourne un jeton JWT expirant au bout de 15 minutes par défaut. |
| `GET /api/Etudiant/{id}` | Responsable, scolarité ou étudiant concerné. |
| `GET /api/Etudiant/complet/{id}` | Mêmes droits ; renvoie le parcours, les notes et les UE en une requête EF avec `Include`. |
| `POST /api/Etudiant` | Responsable et scolarité. Envoie `numEtud`, `nom`, `prenom`, `email` et `password`. La fiche et le compte étudiant sont créés dans une seule transaction. |

Un utilisateur non connecté reçoit **401** ; un utilisateur connecté sans le droit reçoit **403**. Le jeton identifie le compte ; l’API relit ses droits en base. Aucun mot de passe par défaut n’est utilisé pour les comptes réels.

## Démonstration sur Windows

Depuis la racine du dépôt, sous PowerShell 7 :

```powershell
.\scripts\Verifier-Chapitre7.ps1
```

Le script compile, démarre une API locale sur une base SQLite isolée, crée des comptes fictifs avec un mot de passe temporaire hors du dépôt et vérifie les vrais codes HTTP. Pour conserver le Swagger visible après les tests, ajouter `-LaisserOuvert` ; pour changer de port, ajouter `-Port 5078`.

Pour tester à la main avec le profil de démonstration SQLite, renseigner un mot de passe de démonstration via la configuration `Demo:Password` (par exemple dans les secrets utilisateur, sans le mettre dans Git). Choisir 12 caractères avec au moins une majuscule, une minuscule, un chiffre et un symbole. Les comptes fictifs sont `responsable@example.test`, `scolarite@example.test` et `etudiant01@example.test` à `etudiant06@example.test`. Le paramètre sert à la création des comptes, pas à réinitialiser leurs mots de passe. Dans Swagger, appeler la route de connexion, coller le jeton seul dans **Authorize** puis essayer `GET /api/Etudiant/complet/1` et `/2` avec le premier étudiant.

## MySQL

La chaîne de connexion reste dans `ConnectionStrings:MySqlConnection`, hors du dépôt. Pour une base du chapitre 6 déjà remplie, faire une sauvegarde et activer `Database__InstallIdentityTables=true` pendant un démarrage en Development. Cette étape ajoute uniquement les tables et index Identity ; aucune table existante n’est supprimée. Si une installation partielle est détectée, le démarrage s’arrête au lieu d’écraser des données.

Pour créer le premier responsable, fournir temporairement `Bootstrap:ResponsableEmail` et `Bootstrap:ResponsablePassword` par configuration locale, puis retirer ces paramètres après création. Pour un déploiement, prévoir HTTPS, une clé `Jwt:SigningKey` en Base64 d’au moins 32 octets dans le gestionnaire de secrets, et une version corrigée du runtime ASP.NET Core. Sans clé explicite, le mode Development génère une clé locale éphémère : les jetons ne survivent pas au redémarrage.
