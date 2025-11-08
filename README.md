# CrudNet

Projet d’API REST en ASP.NET Core 9.0 qui illustre une architecture en couches (`Application`, `Domain`, `Infrastructure`) pour la gestion de produits. Le projet exploite Entity Framework Core pour l’accès aux données et expose un CRUD via un contrôleur `ProductController`.

## Sommaire

- [Structure du projet](#structure-du-projet)
- [Prérequis](#prérequis)
- [Configuration](#configuration)
- [Commandes utiles](#commandes-utiles)
- [Endpoints](#endpoints)
- [Tests rapides avec Swagger](#tests-rapides-avec-swagger)
- [Migrations et base de données](#migrations-et-base-de-données)
- [Problèmes courants](#problèmes-courants)

## Structure du projet

```
CrudNet.sln
CrudNet.Api/
 ├─ Application/
 │   ├─ DTOs/
 │   ├─ Interfaces/
 │   ├─ Mapping/
 │   └─ Services/
 ├─ Controllers/
 ├─ Domain/
 │   ├─ Entities/
 │   └─ Interfaces/
 ├─ Infrastructure/
 │   ├─ Data/
 │   └─ Repositories/
 ├─ Migrations/
 ├─ Program.cs
 └─ appsettings*.json
```

- `Application` : logique métier, DTOs, services, profils AutoMapper.
- `Domain` : entités et interfaces, sans dépendance au framework.
- `Infrastructure` : EF Core (`ApplicationDbContext`), dépôts concrets.
- `Controllers` : surface HTTP de l’API (ici `ProductController`).

## Prérequis

- [.NET SDK 9.x](https://dotnet.microsoft.com/)
- [SQL Server Express](https://aka.ms/sqlexpress) ou toute instance SQL Server disponible
- (Optionnel) [SQL Server Management Studio](https://aka.ms/ssmsfullsetup) pour administrer la base

## Configuration

1. Cloner le dépôt :

   ```bash
   git clone https://github.com/<utilisateur>/crud-net.git
   cd crud-net
   ```

2. Renseigner une chaîne de connexion valide dans `CrudNet.Api/appsettings.json`, par exemple avec SQL Server Express :

   ```json
   {
     "ConnectionStrings": {
       "connectionString": "Server=localhost\\SQLEXPRESS;Database=CrudNet;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

   Pour LocalDB :

   ```json
   {
     "ConnectionStrings": {
       "connectionString": "Server=(localdb)\\MSSQLLocalDB;Database=CrudNet;Trusted_Connection=True;"
     }
   }
   ```

3. Restaurer les dépendances :

   ```bash
   dotnet restore
   ```

4. (Facultatif) Mettre à jour AutoMapper si d’autres profils sont ajoutés :

   ```csharp
   builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
   ```

## Commandes utiles

```bash
# Build
dotnet build CrudNet.Api/CrudNet.Api.csproj

# Lancer l'API
dotnet run --project CrudNet.Api

# Exécuter les migrations (après configuration de la chaîne de connexion)
dotnet ef database update --project CrudNet.Api/CrudNet.Api.csproj --startup-project CrudNet.Api/CrudNet.Api.csproj

# Ajouter une migration
dotnet ef migrations add <NomMigration> --project CrudNet.Api/CrudNet.Api.csproj --startup-project CrudNet.Api/CrudNet.Api.csproj
```

## Endpoints

Tous les endpoints sont préfixés par `api/Product`.

| Verbe | Route         | Description                  |
|-------|---------------|------------------------------|
| GET   | `/api/Product`        | Liste tous les produits         |
| GET   | `/api/Product/{id}`   | Récupère un produit par son id  |
| POST  | `/api/Product`        | Crée un produit (`CreateProductDto`) |
| PUT   | `/api/Product`        | Met à jour un produit (`UpdateProductDto`) |
| DELETE| `/api/Product?id=42`  | Supprime un produit             |

Les DTOs sont définis dans `Application/DTOs`.

## Tests rapides avec Swagger

L’API référence Swashbuckle. En lançant `dotnet run --project CrudNet.Api`, Swagger UI est exposée à `https://localhost:<port>/swagger`. Vous pouvez y tester le CRUD sans outil externe.

## Migrations et base de données

1. Ajouter une migration :

   ```bash
   dotnet ef migrations add <NomMigration> --project CrudNet.Api/CrudNet.Api.csproj --startup-project CrudNet.Api/CrudNet.Api.csproj
   ```

2. Appliquer les migrations :

   ```bash
   dotnet ef database update --project CrudNet.Api/CrudNet.Api.csproj --startup-project CrudNet.Api/CrudNet.Api.csproj
   ```

3. Retirer la dernière migration (non appliquée) :

   ```bash
   dotnet ef migrations remove --project CrudNet.Api/CrudNet.Api.csproj --startup-project CrudNet.Api/CrudNet.Api.csproj
   ```

> **Note :** EF Core avertit que la colonne `Price` est de type `decimal` sans précision. Ajustez via `HasPrecision(18,2)` ou `HasColumnType("decimal(18,2)")` dans `OnModelCreating` si nécessaire.

## Problèmes courants

- **`Add-Migration` ou `Update-Database` introuvable** : ce sont des commandes de la console Package Manager Visual Studio. Utilisez `dotnet ef ...` à la place.
- **Erreur `No project was found`** : assurez-vous d’exécuter les commandes EF Core depuis la racine de la solution et de préciser `--project` et `--startup-project`.
- **Erreur de connexion SQL (`Named Pipes Provider, error: 40`)** : vérifiez que SQL Server est démarré et que la chaîne de connexion pointe vers une instance réelle (`localhost\\SQLEXPRESS`, `(localdb)\\MSSQLLocalDB`, etc.).
- **Image Docker SQL Server inaccessible** : problème réseau vers `mcr.microsoft.com`. Retenter plus tard ou utiliser SQL Server Express en local.

---

