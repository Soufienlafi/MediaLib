using MediaLib.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<AppDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<Utilisateur>>();

            await context.Database.EnsureCreatedAsync();

            string[] roles = { "Membre", "Bibliothecaire", "Admin" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            if (!context.Auteurs.Any())
            {
                var auteurs = new List<Auteur>
                {
                    new Auteur { Nom = "Hugo", Prenom = "Victor", Biographie = "Ecrivain francais du XIXe siecle." },
                    new Auteur { Nom = "Camus", Prenom = "Albert", Biographie = "Ecrivain et philosophe francais." },
                    new Auteur { Nom = "Orwell", Prenom = "George", Biographie = "Romancier et essayiste britannique." },
                    new Auteur { Nom = "Rowling", Prenom = "J.K.", Biographie = "Auteure britannique de fantasy." },
                    new Auteur { Nom = "Tolkien", Prenom = "J.R.R.", Biographie = "Philologue et auteur britannique." },
                    new Auteur { Nom = "Christie", Prenom = "Agatha", Biographie = "Auteure britannique de romans policiers." },
                    new Auteur { Nom = "Verne", Prenom = "Jules", Biographie = "Ecrivain francais de science-fiction." },
                    new Auteur { Nom = "Dumas", Prenom = "Alexandre", Biographie = "Ecrivain francais du XIXe siecle." },
                    new Auteur { Nom = "Asimov", Prenom = "Isaac", Biographie = "Ecrivain americain de science-fiction." },
                    new Auteur { Nom = "Saint-Exupery", Prenom = "Antoine de", Biographie = "Ecrivain et aviateur francais." }
                };
                context.Auteurs.AddRange(auteurs);
                await context.SaveChangesAsync();
            }

            if (!context.Categories.Any())
            {
                var categories = new List<Categorie>
                {
                    new Categorie { Libelle = "Roman" },
                    new Categorie { Libelle = "Science-Fiction" },
                    new Categorie { Libelle = "Fantasy" },
                    new Categorie { Libelle = "Policier" },
                    new Categorie { Libelle = "Classique" }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            if (!context.Livres.Any())
            {
                var livres = new List<Livre>
                {
                    new Livre { Titre = "Les Miserables", ISBN = "9782070409228", Resume = "L'histoire de Jean Valjean.", AnneePublication = 1862, NombreExemplaires = 5, NombreDisponibles = 5, AuteurId = 1, CategorieId = 5 },
                    new Livre { Titre = "Notre-Dame de Paris", ISBN = "9782070413171", Resume = "Le destin de Quasimodo.", AnneePublication = 1831, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 1, CategorieId = 5 },
                    new Livre { Titre = "Le Dernier Jour d'un condamne", ISBN = "9782070368648", Resume = "Plaidoyer contre la peine de mort.", AnneePublication = 1829, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 1, CategorieId = 5 },
                    new Livre { Titre = "L'Etranger", ISBN = "9782070360024", Resume = "Meursault face a l'absurde.", AnneePublication = 1942, NombreExemplaires = 4, NombreDisponibles = 4, AuteurId = 2, CategorieId = 1 },
                    new Livre { Titre = "La Peste", ISBN = "9782070360420", Resume = "Une epidemie frappe Oran.", AnneePublication = 1947, NombreExemplaires = 4, NombreDisponibles = 4, AuteurId = 2, CategorieId = 1 },
                    new Livre { Titre = "La Chute", ISBN = "9782070360109", Resume = "Confession d'un ancien avocat.", AnneePublication = 1956, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 2, CategorieId = 1 },
                    new Livre { Titre = "1984", ISBN = "9780451524935", Resume = "Un monde sous surveillance totale.", AnneePublication = 1949, NombreExemplaires = 6, NombreDisponibles = 6, AuteurId = 3, CategorieId = 2 },
                    new Livre { Titre = "La Ferme des animaux", ISBN = "9782070375165", Resume = "Fable politique sur le totalitarisme.", AnneePublication = 1945, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 3, CategorieId = 1 },
                    new Livre { Titre = "Hommage a la Catalogne", ISBN = "9782266129950", Resume = "Recit de la guerre d'Espagne.", AnneePublication = 1938, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 3, CategorieId = 5 },
                    new Livre { Titre = "Harry Potter a l'ecole des sorciers", ISBN = "9782070584628", Resume = "Un jeune sorcier decouvre son destin.", AnneePublication = 1997, NombreExemplaires = 5, NombreDisponibles = 5, AuteurId = 4, CategorieId = 3 },
                    new Livre { Titre = "Harry Potter et la Chambre des secrets", ISBN = "9782070584642", Resume = "La deuxieme annee a Poudlard.", AnneePublication = 1998, NombreExemplaires = 4, NombreDisponibles = 4, AuteurId = 4, CategorieId = 3 },
                    new Livre { Titre = "Harry Potter et le Prisonnier d'Azkaban", ISBN = "9782070584925", Resume = "Un prisonnier s'echappe d'Azkaban.", AnneePublication = 1999, NombreExemplaires = 4, NombreDisponibles = 4, AuteurId = 4, CategorieId = 3 },
                    new Livre { Titre = "Le Seigneur des anneaux", ISBN = "9782266154112", Resume = "La quete de l'Anneau unique.", AnneePublication = 1954, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 5, CategorieId = 3 },
                    new Livre { Titre = "Le Hobbit", ISBN = "9782253049418", Resume = "Le voyage de Bilbon Sacquet.", AnneePublication = 1937, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 5, CategorieId = 3 },
                    new Livre { Titre = "Le Silmarillion", ISBN = "9782266121022", Resume = "Les mythes de la Terre du Milieu.", AnneePublication = 1977, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 5, CategorieId = 3 },
                    new Livre { Titre = "Le Crime de l'Orient-Express", ISBN = "9782253010210", Resume = "Hercule Poirot mene l'enquete.", AnneePublication = 1934, NombreExemplaires = 4, NombreDisponibles = 4, AuteurId = 6, CategorieId = 4 },
                    new Livre { Titre = "Dix petits negres", ISBN = "9782253010371", Resume = "Dix invites sur une ile.", AnneePublication = 1939, NombreExemplaires = 4, NombreDisponibles = 4, AuteurId = 6, CategorieId = 4 },
                    new Livre { Titre = "Mort sur le Nil", ISBN = "9782253014898", Resume = "Un meurtre pendant une croisiere.", AnneePublication = 1937, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 6, CategorieId = 4 },
                    new Livre { Titre = "Vingt mille lieues sous les mers", ISBN = "9782253006329", Resume = "Les aventures du capitaine Nemo.", AnneePublication = 1870, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 7, CategorieId = 2 },
                    new Livre { Titre = "Le Tour du monde en quatre-vingts jours", ISBN = "9782253006320", Resume = "Le pari de Phileas Fogg.", AnneePublication = 1872, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 7, CategorieId = 5 },
                    new Livre { Titre = "Voyage au centre de la Terre", ISBN = "9782253006312", Resume = "Une expedition extraordinaire.", AnneePublication = 1864, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 7, CategorieId = 2 },
                    new Livre { Titre = "Le Comte de Monte-Cristo", ISBN = "9782253098058", Resume = "Une vengeance magistrale.", AnneePublication = 1844, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 8, CategorieId = 5 },
                    new Livre { Titre = "Les Trois Mousquetaires", ISBN = "9782253008880", Resume = "Les aventures de d'Artagnan.", AnneePublication = 1844, NombreExemplaires = 4, NombreDisponibles = 4, AuteurId = 8, CategorieId = 5 },
                    new Livre { Titre = "La Reine Margot", ISBN = "9782253004714", Resume = "Intrigues a la cour des Valois.", AnneePublication = 1845, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 8, CategorieId = 5 },
                    new Livre { Titre = "Fondation", ISBN = "9782070360536", Resume = "La chute d'un empire galactique.", AnneePublication = 1951, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 9, CategorieId = 2 },
                    new Livre { Titre = "Fondation et Empire", ISBN = "9782070360550", Resume = "La Fondation face a l'Empire.", AnneePublication = 1952, NombreExemplaires = 3, NombreDisponibles = 3, AuteurId = 9, CategorieId = 2 },
                    new Livre { Titre = "Seconde Fondation", ISBN = "9782070360529", Resume = "La recherche de la Seconde Fondation.", AnneePublication = 1953, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 9, CategorieId = 2 },
                    new Livre { Titre = "Le Petit Prince", ISBN = "9782070612758", Resume = "Un conte poetique et philosophique.", AnneePublication = 1943, NombreExemplaires = 6, NombreDisponibles = 6, AuteurId = 10, CategorieId = 1 },
                    new Livre { Titre = "Vol de nuit", ISBN = "9782070256587", Resume = "Le courage des pilotes de nuit.", AnneePublication = 1931, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 10, CategorieId = 1 },
                    new Livre { Titre = "Terre des hommes", ISBN = "9782070256594", Resume = "Reflexions sur l'humanite.", AnneePublication = 1939, NombreExemplaires = 2, NombreDisponibles = 2, AuteurId = 10, CategorieId = 1 }
                };
                context.Livres.AddRange(livres);
                await context.SaveChangesAsync();
            }

            await CreateUserIfNotExists(userManager, "admin@medialib.local", "Admin123!", "Admin", "System", "Admin");
            await CreateUserIfNotExists(userManager, "biblio@medialib.local", "Biblio123!", "Martin", "Claire", "Bibliothecaire");
            await CreateUserIfNotExists(userManager, "membre@medialib.local", "Membre123!", "Durand", "Jean", "Membre");
        }

        private static async Task CreateUserIfNotExists(UserManager<Utilisateur> userManager, string email, string password, string nom, string prenom, string role)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null)
            {
                return;
            }

            var user = new Utilisateur
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Nom = nom,
                Prenom = prenom,
                DateInscription = DateTime.UtcNow,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
