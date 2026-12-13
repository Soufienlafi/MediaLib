# MediaLib

## Structure
- MediaLib.Api : API REST ASP.NET Core
- MediaLib.Shared : DTO partages
- MediaLib.Web : client Blazor WebAssembly

## Base de donnees
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
- Base : `MediaLibDb` (creee automatiquement au demarrage de l API)

## Lancer le projet
1. Demarrer l API :
   - `dotnet run --project MediaLib.Api`
2. Demarrer le client Blazor :
   - `dotnet run --project MediaLib.Web`

API : https://localhost:7273  
Swagger : https://localhost:7273/swagger  
Client : https://localhost:7104

## Comptes de test
- Admin : `admin@medialib.local` / `Admin123!`
- Bibliothecaire : `biblio@medialib.local` / `Biblio123!`
- Membre : `membre@medialib.local` / `Membre123!`
