using CulinaryVault.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CulinaryVault.Server.Data;

public static class SeedData
{
    public static async Task InitializeAsync(CulinaryVaultDbContext context)
    {
        // Only seed if database is empty
        if (await context.Recipes.AnyAsync())
        {
            return;
        }

        var recipes = new List<Recipe>
        {
            // Romanian cuisine
            new Recipe
            {
                Title = "Sarmale Tradiționale",
                Description = "Sarmale delicioase în foi de varză, gătite după rețeta tradițională românească. Un preparat clasic pentru sărbători și ocazii speciale.",
                CuisineType = "Românească",
                PrepTime = TimeSpan.FromMinutes(60),
                CookTime = TimeSpan.FromHours(3),
                Servings = 8,
                Difficulty = Difficulty.Medium,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Varză murată", Amount = 1, Unit = "căpățână", Order = 1 },
                    new Ingredient { Name = "Carne tocată de porc", Amount = 500, Unit = "g", Order = 2 },
                    new Ingredient { Name = "Carne tocată de vită", Amount = 250, Unit = "g", Order = 3 },
                    new Ingredient { Name = "Orez", Amount = 150, Unit = "g", Order = 4 },
                    new Ingredient { Name = "Ceapă", Amount = 2, Unit = "buc", Order = 5 },
                    new Ingredient { Name = "Ulei", Amount = 4, Unit = "linguri", Order = 6 },
                    new Ingredient { Name = "Boia dulce", Amount = 2, Unit = "lingurițe", Order = 7 },
                    new Ingredient { Name = "Cimbru", Amount = 1, Unit = "linguriță", Order = 8 },
                    new Ingredient { Name = "Bulion de roșii", Amount = 200, Unit = "g", Order = 9 },
                    new Ingredient { Name = "Sare și piper", Amount = 0, Unit = "după gust", Order = 10 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Pregătiți foile de varză murată, îndepărtând cotorul gros." },
                    new Instruction { StepNumber = 2, Text = "Căliți ceapa tocată în ulei până devine translucidă." },
                    new Instruction { StepNumber = 3, Text = "Amestecați carnea tocată cu orezul spălat, ceapa călită, boia și condimentele." },
                    new Instruction { StepNumber = 4, Text = "Puneți câte o lingură de compoziție pe fiecare foaie și rulați strâns." },
                    new Instruction { StepNumber = 5, Text = "Așezați sarmalele în straturi într-o oală mare, alternând cu varză tocată." },
                    new Instruction { StepNumber = 6, Text = "Adăugați bulionul diluat cu apă caldă și lăsați la fiert încet 2-3 ore." },
                    new Instruction { StepNumber = 7, Text = "Serviți fierbinți cu smântână și mămăliguță." }
                }
            },
            new Recipe
            {
                Title = "Ciorbă de Burtă",
                Description = "Ciorbă de burtă tradițională românească, cremoasă și aromată, cu usturoi și smântână.",
                CuisineType = "Românească",
                PrepTime = TimeSpan.FromMinutes(30),
                CookTime = TimeSpan.FromHours(2),
                Servings = 6,
                Difficulty = Difficulty.Hard,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Burtă de vită", Amount = 1, Unit = "kg", Order = 1 },
                    new Ingredient { Name = "Morcovi", Amount = 2, Unit = "buc", Order = 2 },
                    new Ingredient { Name = "Țelină", Amount = 100, Unit = "g", Order = 3 },
                    new Ingredient { Name = "Ceapă", Amount = 1, Unit = "buc", Order = 4 },
                    new Ingredient { Name = "Usturoi", Amount = 6, Unit = "căței", Order = 5 },
                    new Ingredient { Name = "Smântână", Amount = 400, Unit = "g", Order = 6 },
                    new Ingredient { Name = "Gălbenușuri", Amount = 3, Unit = "buc", Order = 7 },
                    new Ingredient { Name = "Oțet", Amount = 100, Unit = "ml", Order = 8 },
                    new Ingredient { Name = "Sare și piper", Amount = 0, Unit = "după gust", Order = 9 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Curățați și spălați bine burta, apoi fierbeți-o în apă cu sare 1.5-2 ore." },
                    new Instruction { StepNumber = 2, Text = "Tăiați burta fiartă în fâșii subțiri." },
                    new Instruction { StepNumber = 3, Text = "Pregătiți supa de legume cu morcovi, țelină și ceapă." },
                    new Instruction { StepNumber = 4, Text = "Adăugați burta tăiată în supă și fierbeți încă 30 minute." },
                    new Instruction { StepNumber = 5, Text = "Amestecați smântâna cu gălbenușurile și adăugați treptat în ciorbă." },
                    new Instruction { StepNumber = 6, Text = "Adăugați usturoiul pisat și oțetul după gust." },
                    new Instruction { StepNumber = 7, Text = "Serviți fierbinte cu ardei iute." }
                }
            },
            new Recipe
            {
                Title = "Mămăligă cu Brânză și Smântână",
                Description = "Mămăligă pufoasă servită cu brânză de burduf și smântână proaspătă. Un preparat simplu dar delicios.",
                CuisineType = "Românească",
                PrepTime = TimeSpan.FromMinutes(5),
                CookTime = TimeSpan.FromMinutes(30),
                Servings = 4,
                Difficulty = Difficulty.Easy,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Mălai", Amount = 300, Unit = "g", Order = 1 },
                    new Ingredient { Name = "Apă", Amount = 1, Unit = "litru", Order = 2 },
                    new Ingredient { Name = "Sare", Amount = 1, Unit = "linguriță", Order = 3 },
                    new Ingredient { Name = "Unt", Amount = 50, Unit = "g", Order = 4 },
                    new Ingredient { Name = "Brânză de burduf", Amount = 200, Unit = "g", Order = 5 },
                    new Ingredient { Name = "Smântână", Amount = 200, Unit = "g", Order = 6 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Puneți apa cu sare la fiert într-o oală cu fund gros." },
                    new Instruction { StepNumber = 2, Text = "Când apa clocotește, adăugați mălaiul în ploaie, amestecând continuu." },
                    new Instruction { StepNumber = 3, Text = "Reduceți focul și fierbeți amestecând constant 25-30 minute." },
                    new Instruction { StepNumber = 4, Text = "Adăugați untul la final și amestecați bine." },
                    new Instruction { StepNumber = 5, Text = "Răsturnați mămăliga pe un fund de lemn." },
                    new Instruction { StepNumber = 6, Text = "Serviți caldă cu brânză de burduf și smântână." }
                }
            },

            // Italian cuisine
            new Recipe
            {
                Title = "Spaghete Carbonara",
                Description = "Paste carbonara autentice, cremoase, cu guanciale, ou și parmezan. Rețetă italiană clasică din Roma.",
                CuisineType = "Italiană",
                PrepTime = TimeSpan.FromMinutes(10),
                CookTime = TimeSpan.FromMinutes(20),
                Servings = 4,
                Difficulty = Difficulty.Medium,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Spaghete", Amount = 400, Unit = "g", Order = 1 },
                    new Ingredient { Name = "Guanciale sau pancetta", Amount = 200, Unit = "g", Order = 2 },
                    new Ingredient { Name = "Gălbenușuri", Amount = 4, Unit = "buc", Order = 3 },
                    new Ingredient { Name = "Ou întreg", Amount = 1, Unit = "buc", Order = 4 },
                    new Ingredient { Name = "Pecorino Romano", Amount = 100, Unit = "g", Order = 5 },
                    new Ingredient { Name = "Piper negru proaspăt măcinat", Amount = 0, Unit = "după gust", Order = 6 },
                    new Ingredient { Name = "Sare", Amount = 0, Unit = "pentru paste", Order = 7 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Fierbeți pastele în apă cu multă sare conform instrucțiunilor de pe pachet." },
                    new Instruction { StepNumber = 2, Text = "Tăiați guanciale în cuburi și prăjiți-l la foc mediu până devine crocant." },
                    new Instruction { StepNumber = 3, Text = "Amestecați gălbenușurile cu oul întreg și brânza rasă." },
                    new Instruction { StepNumber = 4, Text = "Scurgeți pastele, păstrând o cană din apa de fierbere." },
                    new Instruction { StepNumber = 5, Text = "Adăugați pastele calde peste guanciale (cu focul oprit)." },
                    new Instruction { StepNumber = 6, Text = "Turnați amestecul de ou și amestecați rapid pentru a crea crema." },
                    new Instruction { StepNumber = 7, Text = "Adăugați puțină apă de paste pentru consistență și serviți cu piper." }
                }
            },
            new Recipe
            {
                Title = "Pizza Margherita",
                Description = "Pizza clasică napolitană cu sos de roșii, mozzarella și busuioc proaspăt. Simplă și perfectă.",
                CuisineType = "Italiană",
                PrepTime = TimeSpan.FromMinutes(120),
                CookTime = TimeSpan.FromMinutes(15),
                Servings = 2,
                Difficulty = Difficulty.Medium,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Făină tip 00", Amount = 500, Unit = "g", Order = 1 },
                    new Ingredient { Name = "Apă călduță", Amount = 325, Unit = "ml", Order = 2 },
                    new Ingredient { Name = "Drojdie uscată", Amount = 7, Unit = "g", Order = 3 },
                    new Ingredient { Name = "Sare", Amount = 10, Unit = "g", Order = 4 },
                    new Ingredient { Name = "Roșii San Marzano", Amount = 400, Unit = "g", Order = 5 },
                    new Ingredient { Name = "Mozzarella di Bufala", Amount = 250, Unit = "g", Order = 6 },
                    new Ingredient { Name = "Busuioc proaspăt", Amount = 1, Unit = "legătură", Order = 7 },
                    new Ingredient { Name = "Ulei de măsline", Amount = 2, Unit = "linguri", Order = 8 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Dizolvați drojdia în apă călduță și lăsați 5 minute." },
                    new Instruction { StepNumber = 2, Text = "Amestecați făina cu sarea, adăugați apa cu drojdie și frământați 10 minute." },
                    new Instruction { StepNumber = 3, Text = "Lăsați aluatul să crească 2 ore într-un loc cald." },
                    new Instruction { StepNumber = 4, Text = "Striviti roșiile cu mâna și condimentați cu sare." },
                    new Instruction { StepNumber = 5, Text = "Întindeți aluatul în formă rotundă și puneți sosul de roșii." },
                    new Instruction { StepNumber = 6, Text = "Adăugați bucăți de mozzarella și coaceți la 250°C timp de 10-15 minute." },
                    new Instruction { StepNumber = 7, Text = "Decorați cu busuioc proaspăt și un fir de ulei de măsline." }
                }
            },

            // Mexican cuisine
            new Recipe
            {
                Title = "Tacos cu Carne Asada",
                Description = "Tacos mexicane autentice cu carne de vită marinată la grătar, salsa proaspătă și guacamole.",
                CuisineType = "Mexicană",
                PrepTime = TimeSpan.FromMinutes(30),
                CookTime = TimeSpan.FromMinutes(15),
                Servings = 4,
                Difficulty = Difficulty.Easy,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Carne de vită (flank steak)", Amount = 500, Unit = "g", Order = 1 },
                    new Ingredient { Name = "Tortillas de porumb", Amount = 8, Unit = "buc", Order = 2 },
                    new Ingredient { Name = "Lime", Amount = 3, Unit = "buc", Order = 3 },
                    new Ingredient { Name = "Coriandru proaspăt", Amount = 1, Unit = "legătură", Order = 4 },
                    new Ingredient { Name = "Ceapă albă", Amount = 1, Unit = "buc", Order = 5 },
                    new Ingredient { Name = "Usturoi", Amount = 4, Unit = "căței", Order = 6 },
                    new Ingredient { Name = "Chili pudră", Amount = 2, Unit = "lingurițe", Order = 7 },
                    new Ingredient { Name = "Cumin", Amount = 1, Unit = "linguriță", Order = 8 },
                    new Ingredient { Name = "Ulei de măsline", Amount = 3, Unit = "linguri", Order = 9 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Marinați carnea cu suc de lime, usturoi, chili și cumin timp de 30 minute." },
                    new Instruction { StepNumber = 2, Text = "Încălziți grătarul sau tigaia la foc mare." },
                    new Instruction { StepNumber = 3, Text = "Prăjiți carnea 4-5 minute pe fiecare parte pentru medium-rare." },
                    new Instruction { StepNumber = 4, Text = "Lăsați carnea să se odihnească 5 minute, apoi tăiați-o în fâșii subțiri." },
                    new Instruction { StepNumber = 5, Text = "Încălziți tortillas pe grătar câteva secunde pe fiecare parte." },
                    new Instruction { StepNumber = 6, Text = "Asamblați tacos cu carne, ceapă tocată și coriandru." },
                    new Instruction { StepNumber = 7, Text = "Serviți cu felii de lime și salsa preferată." }
                }
            },

            // Asian cuisine
            new Recipe
            {
                Title = "Pad Thai",
                Description = "Tăiței Thai prăjiți cu creveți, ou, germeni de soia și arahide. Echilibrul perfect între dulce, sărat și acru.",
                CuisineType = "Asiatică",
                PrepTime = TimeSpan.FromMinutes(20),
                CookTime = TimeSpan.FromMinutes(15),
                Servings = 4,
                Difficulty = Difficulty.Medium,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Tăiței de orez", Amount = 250, Unit = "g", Order = 1 },
                    new Ingredient { Name = "Creveți", Amount = 300, Unit = "g", Order = 2 },
                    new Ingredient { Name = "Ouă", Amount = 2, Unit = "buc", Order = 3 },
                    new Ingredient { Name = "Tofu", Amount = 150, Unit = "g", Order = 4 },
                    new Ingredient { Name = "Germeni de soia", Amount = 100, Unit = "g", Order = 5 },
                    new Ingredient { Name = "Ceapă verde", Amount = 4, Unit = "fire", Order = 6 },
                    new Ingredient { Name = "Arahide", Amount = 50, Unit = "g", Order = 7 },
                    new Ingredient { Name = "Sos de pește", Amount = 3, Unit = "linguri", Order = 8 },
                    new Ingredient { Name = "Zahăr de palmier", Amount = 2, Unit = "linguri", Order = 9 },
                    new Ingredient { Name = "Tamarind", Amount = 2, Unit = "linguri", Order = 10 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Înmuiați tăițeii în apă caldă 20 minute, apoi scurgeți." },
                    new Instruction { StepNumber = 2, Text = "Pregătiți sosul: amestecați sosul de pește, zahărul și tamarindul." },
                    new Instruction { StepNumber = 3, Text = "Încălziți wok-ul la foc mare cu ulei." },
                    new Instruction { StepNumber = 4, Text = "Prăjiți tofu-ul până devine auriu, apoi scoateți-l." },
                    new Instruction { StepNumber = 5, Text = "Prăjiți creveții 2 minute, adăugați ouăle și amestecați." },
                    new Instruction { StepNumber = 6, Text = "Adăugați tăițeii și sosul, amestecați constant." },
                    new Instruction { StepNumber = 7, Text = "Adăugați germenii de soia și ceapa, serviți cu arahide." }
                }
            },
            new Recipe
            {
                Title = "Sushi Maki",
                Description = "Rulouri de sushi clasice cu somon proaspăt și avocado. Perfect pentru o seară japoneză.",
                CuisineType = "Asiatică",
                PrepTime = TimeSpan.FromMinutes(45),
                CookTime = TimeSpan.FromMinutes(30),
                Servings = 4,
                Difficulty = Difficulty.Hard,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Orez pentru sushi", Amount = 400, Unit = "g", Order = 1 },
                    new Ingredient { Name = "Somon proaspăt", Amount = 300, Unit = "g", Order = 2 },
                    new Ingredient { Name = "Avocado", Amount = 2, Unit = "buc", Order = 3 },
                    new Ingredient { Name = "Foi de nori", Amount = 8, Unit = "buc", Order = 4 },
                    new Ingredient { Name = "Oțet de orez", Amount = 60, Unit = "ml", Order = 5 },
                    new Ingredient { Name = "Zahăr", Amount = 30, Unit = "g", Order = 6 },
                    new Ingredient { Name = "Sare", Amount = 10, Unit = "g", Order = 7 },
                    new Ingredient { Name = "Wasabi", Amount = 0, Unit = "după gust", Order = 8 },
                    new Ingredient { Name = "Sos de soia", Amount = 0, Unit = "pentru servit", Order = 9 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Spălați orezul de mai multe ori până apa devine limpede." },
                    new Instruction { StepNumber = 2, Text = "Fierbeți orezul conform instrucțiunilor și lăsați-l să se răcească." },
                    new Instruction { StepNumber = 3, Text = "Amestecați oțetul cu zahărul și sarea, turnați peste orez." },
                    new Instruction { StepNumber = 4, Text = "Tăiați somonul și avocado în fâșii lungi și subțiri." },
                    new Instruction { StepNumber = 5, Text = "Așezați o foaie de nori pe rogojina de bambus." },
                    new Instruction { StepNumber = 6, Text = "Întindeți orezul uniform, adăugați somonul și avocado." },
                    new Instruction { StepNumber = 7, Text = "Rulați strâns cu ajutorul rogojinii și tăiați în 8 bucăți." }
                }
            },

            // French cuisine
            new Recipe
            {
                Title = "Ratatouille",
                Description = "Tocană provensală de legume, colorată și aromată. Un preparat vegetarian franțuzesc clasic.",
                CuisineType = "Franceză",
                PrepTime = TimeSpan.FromMinutes(30),
                CookTime = TimeSpan.FromMinutes(60),
                Servings = 6,
                Difficulty = Difficulty.Easy,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Vinete", Amount = 2, Unit = "buc", Order = 1 },
                    new Ingredient { Name = "Dovlecei", Amount = 2, Unit = "buc", Order = 2 },
                    new Ingredient { Name = "Ardei gras roșu", Amount = 2, Unit = "buc", Order = 3 },
                    new Ingredient { Name = "Ardei gras galben", Amount = 2, Unit = "buc", Order = 4 },
                    new Ingredient { Name = "Roșii", Amount = 4, Unit = "buc", Order = 5 },
                    new Ingredient { Name = "Ceapă", Amount = 2, Unit = "buc", Order = 6 },
                    new Ingredient { Name = "Usturoi", Amount = 4, Unit = "căței", Order = 7 },
                    new Ingredient { Name = "Ulei de măsline", Amount = 100, Unit = "ml", Order = 8 },
                    new Ingredient { Name = "Cimbru și rozmarin", Amount = 0, Unit = "după gust", Order = 9 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Tăiați toate legumele în cuburi de dimensiuni egale." },
                    new Instruction { StepNumber = 2, Text = "Prăjiți separat fiecare legumă în ulei de măsline până se rumenesc." },
                    new Instruction { StepNumber = 3, Text = "Căliți ceapa și usturoiul într-o oală mare." },
                    new Instruction { StepNumber = 4, Text = "Adăugați roșiile și lăsați să se formeze un sos." },
                    new Instruction { StepNumber = 5, Text = "Combinați toate legumele prăjite în oală." },
                    new Instruction { StepNumber = 6, Text = "Adăugați ierburile aromatice și gătiți la foc mic 30 minute." },
                    new Instruction { StepNumber = 7, Text = "Serviți cald sau la temperatura camerei." }
                }
            },
            new Recipe
            {
                Title = "Crème Brûlée",
                Description = "Desert franțuzesc elegant cu cremă de vanilie și crustă caramelizată. Rafinament în fiecare lingură.",
                CuisineType = "Franceză",
                PrepTime = TimeSpan.FromMinutes(20),
                CookTime = TimeSpan.FromMinutes(50),
                Servings = 6,
                Difficulty = Difficulty.Expert,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Smântână pentru frișcă", Amount = 500, Unit = "ml", Order = 1 },
                    new Ingredient { Name = "Gălbenușuri", Amount = 6, Unit = "buc", Order = 2 },
                    new Ingredient { Name = "Zahăr", Amount = 100, Unit = "g", Order = 3 },
                    new Ingredient { Name = "Păstaie de vanilie", Amount = 1, Unit = "buc", Order = 4 },
                    new Ingredient { Name = "Zahăr brun pentru caramelizat", Amount = 60, Unit = "g", Order = 5 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Preîncălziți cuptorul la 150°C." },
                    new Instruction { StepNumber = 2, Text = "Încălziți smântâna cu semințele de vanilie până aproape de fierbere." },
                    new Instruction { StepNumber = 3, Text = "Bateți gălbenușurile cu zahărul până devin pale și cremoase." },
                    new Instruction { StepNumber = 4, Text = "Turnați smântâna caldă încet peste gălbenușuri, amestecând constant." },
                    new Instruction { StepNumber = 5, Text = "Turnați compoziția în ramechine și coaceți în bain-marie 40-50 minute." },
                    new Instruction { StepNumber = 6, Text = "Răciți complet, apoi refrigerați cel puțin 4 ore." },
                    new Instruction { StepNumber = 7, Text = "Presărați zahăr brun și caramelizați cu un arzător sau la grill." }
                }
            },

            // Greek cuisine
            new Recipe
            {
                Title = "Musaca",
                Description = "Musaca grecească clasică cu vinete, carne tocată și sos béchamel. Un preparat copios și savuros.",
                CuisineType = "Grecească",
                PrepTime = TimeSpan.FromMinutes(45),
                CookTime = TimeSpan.FromHours(1),
                Servings = 8,
                Difficulty = Difficulty.Hard,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Vinete", Amount = 3, Unit = "buc mari", Order = 1 },
                    new Ingredient { Name = "Carne tocată de miel", Amount = 500, Unit = "g", Order = 2 },
                    new Ingredient { Name = "Ceapă", Amount = 2, Unit = "buc", Order = 3 },
                    new Ingredient { Name = "Roșii pasate", Amount = 400, Unit = "g", Order = 4 },
                    new Ingredient { Name = "Vin roșu", Amount = 100, Unit = "ml", Order = 5 },
                    new Ingredient { Name = "Scorțișoară", Amount = 1, Unit = "linguriță", Order = 6 },
                    new Ingredient { Name = "Lapte", Amount = 500, Unit = "ml", Order = 7 },
                    new Ingredient { Name = "Unt", Amount = 60, Unit = "g", Order = 8 },
                    new Ingredient { Name = "Făină", Amount = 60, Unit = "g", Order = 9 },
                    new Ingredient { Name = "Ou", Amount = 1, Unit = "buc", Order = 10 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Tăiați vinetele în rondele, sărați-le și lăsați-le 30 minute." },
                    new Instruction { StepNumber = 2, Text = "Prăjiți vinetele în ulei până se rumenesc pe ambele părți." },
                    new Instruction { StepNumber = 3, Text = "Preparați sosul de carne: căliți ceapa, adăugați carnea, roșiile și condimentele." },
                    new Instruction { StepNumber = 4, Text = "Preparați sosul béchamel: topiți untul, adăugați făina, apoi laptele." },
                    new Instruction { StepNumber = 5, Text = "Adăugați oul în sosul béchamel răcit ușor." },
                    new Instruction { StepNumber = 6, Text = "Asamblați straturile: vinete, sos de carne, vinete, béchamel." },
                    new Instruction { StepNumber = 7, Text = "Coaceți la 180°C timp de 45-60 minute până se rumenește." }
                }
            },

            // Indian cuisine
            new Recipe
            {
                Title = "Chicken Tikka Masala",
                Description = "Pui în sos cremos de roșii cu garam masala. Unul dintre cele mai populare preparate indiene din lume.",
                CuisineType = "Indiană",
                PrepTime = TimeSpan.FromMinutes(30),
                CookTime = TimeSpan.FromMinutes(40),
                Servings = 4,
                Difficulty = Difficulty.Medium,
                IsFavorite = true,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Piept de pui", Amount = 600, Unit = "g", Order = 1 },
                    new Ingredient { Name = "Iaurt grecesc", Amount = 200, Unit = "g", Order = 2 },
                    new Ingredient { Name = "Garam masala", Amount = 2, Unit = "linguri", Order = 3 },
                    new Ingredient { Name = "Curcuma", Amount = 1, Unit = "linguriță", Order = 4 },
                    new Ingredient { Name = "Ghimbir proaspăt", Amount = 30, Unit = "g", Order = 5 },
                    new Ingredient { Name = "Usturoi", Amount = 4, Unit = "căței", Order = 6 },
                    new Ingredient { Name = "Roșii pasate", Amount = 400, Unit = "g", Order = 7 },
                    new Ingredient { Name = "Smântână", Amount = 200, Unit = "ml", Order = 8 },
                    new Ingredient { Name = "Ceapă", Amount = 2, Unit = "buc", Order = 9 },
                    new Ingredient { Name = "Coriandru proaspăt", Amount = 1, Unit = "legătură", Order = 10 }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction { StepNumber = 1, Text = "Marinați puiul în iaurt cu jumătate din garam masala și curcuma 2 ore." },
                    new Instruction { StepNumber = 2, Text = "Prăjiți puiul la grătar sau pe tigaie până se rumenește." },
                    new Instruction { StepNumber = 3, Text = "Căliți ceapa cu ghimbirul și usturoiul într-o tigaie adâncă." },
                    new Instruction { StepNumber = 4, Text = "Adăugați restul condimentelor și roșiile pasate." },
                    new Instruction { StepNumber = 5, Text = "Lăsați sosul să fiarbă 15 minute la foc mediu." },
                    new Instruction { StepNumber = 6, Text = "Adăugați smântâna și puiul prăjit, fierbeți încă 10 minute." },
                    new Instruction { StepNumber = 7, Text = "Decorați cu coriandru și serviți cu orez basmati." }
                }
            }
        };

        await context.Recipes.AddRangeAsync(recipes);
        await context.SaveChangesAsync();
    }
}
