using ArtsFestivalManager.Models;
using ArtsFestivalManager.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArtsFestivalManager.Data;

public static class SeedData
{
    private static readonly IReadOnlyDictionary<string, string> EventImageUrls = new Dictionary<string, string>
    {
        ["Concert pop"] = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=1200&q=80",
        ["Seară de jazz"] = "https://images.unsplash.com/photo-1511192336575-5a79af67a629?auto=format&fit=crop&w=1200&q=80",
        ["Gală de muzică clasică"] = "https://images.unsplash.com/photo-1465847899084-d164df4dedc6?auto=format&fit=crop&w=1200&q=80",
        ["Muzică latino"] = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=1200&q=80",
        ["Blues de noapte"] = "https://images.unsplash.com/photo-1514320291840-2e0a9bf2a9ae?auto=format&fit=crop&w=1200&q=80",
        ["Expoziție artă urbană"] = "https://unsplash.com/photos/C49w-UImHoE/download?force=true&w=1200",
        ["Expoziție sculptură contemporană"] = "https://images.unsplash.com/photo-1564399579883-451a5d44ec08?auto=format&fit=crop&w=1200&q=80",
        ["Fotografie de stradă"] = "https://images.unsplash.com/photo-1519501025264-65ba15a82390?auto=format&fit=crop&w=1200&q=80",
        ["Instalație multimedia"] = "https://images.unsplash.com/photo-1550745165-9bc0b252726f?auto=format&fit=crop&w=1200&q=80",
        ["Comedie clasică"] = "https://images.unsplash.com/photo-1503095396549-807759245b35?auto=format&fit=crop&w=1200&q=80",
        ["Tragedie modernă"] = "https://unsplash.com/photos/5FDKbVlHcS0/download?force=true&w=1200",
        ["Teatru absurd"] = "https://unsplash.com/photos/01XIUcS5yq8/download?force=true&w=1200",
        ["Atelier de fotografie pentru începători"] = "https://unsplash.com/photos/Z7mZmP9AZc8/download?force=true&w=1200",
        ["Laborator de scriere creativă"] = "https://images.unsplash.com/photo-1455390582262-044cdead277a?auto=format&fit=crop&w=1200&q=80",
        ["Atelier de artă digitală"] = "https://unsplash.com/photos/nYb0h08Th14/download?force=true&w=1200",
        ["Atelier de dans contemporan"] = "https://images.unsplash.com/photo-1547153760-18fc86324498?auto=format&fit=crop&w=1200&q=80",
        ["Proiecție film cult"] = "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?auto=format&fit=crop&w=1200&q=80",
        ["Scurtmetraje independente"] = "https://images.unsplash.com/photo-1535016120720-40c646be5580?auto=format&fit=crop&w=1200&q=80",
        ["Film românesc restaurat"] = "https://images.unsplash.com/photo-1478720568477-152d9b164e26?auto=format&fit=crop&w=1200&q=80",
        ["Lansare volum poezie contemporană"] = "https://images.unsplash.com/photo-1519682337058-a94d519337bc?auto=format&fit=crop&w=1200&q=80",
        ["Lansare roman contemporan"] = "https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?auto=format&fit=crop&w=1200&q=80",
        ["Lansare eseu cultural"] = "https://images.unsplash.com/photo-1495446815901-a7297e633e8d?auto=format&fit=crop&w=1200&q=80",
        ["Indie românesc"] = "https://images.unsplash.com/photo-1506157786151-b8491531f063?auto=format&fit=crop&w=1200&q=80",
        ["Sesiune techno minimal"] = "https://images.unsplash.com/photo-1505236858219-8359eb29e329?auto=format&fit=crop&w=1200&q=80",
        ["Sesiune house"] = "https://unsplash.com/photos/fTDR-J9MRAc/download?force=true&w=1200",
        ["Sesiune trance clasică"] = "https://unsplash.com/photos/b5_PV6W1OhE/download?force=true&w=1200"
    };

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (context.Database.IsRelational())
            await context.Database.MigrateAsync();
        else
            await context.Database.EnsureCreatedAsync();

        foreach (var roleName in new[] { "Admin", "Organizer", "User" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole(roleName));
        }

        await EnsureUserAsync(userManager, "admin@artsfestival.local", "Administrator Festival", "Admin@123", "Admin");
        await EnsureUserAsync(userManager, "organizer@artsfestival.local", "Organizator Festival", "Organizer@123", "Organizer");
        var user = await EnsureUserAsync(userManager, "user@artsfestival.local", "Participant Demo", "User@123", "User");

        await ResetLegacyDemoDataAsync(context);
        await ApplySeedAdjustmentsAsync(context);

        if (await context.FestivalEditions.AnyAsync())
            return;

        var edition = new FestivalEdition
        {
            Name = "Just a Regular Arts Festival",
            Year = 2026,
            Theme = "Intersecții urbane: scenă, sunet, imagine",
            StartDate = DateTimeUtilities.UtcDateTime(2026, 6, 16),
            EndDate = DateTimeUtilities.UtcDateTime(2026, 6, 26)
        };

        var music = new FestivalSection
        {
            NameRo = "Muzică și nightlife",
            NameEn = "Music and nightlife",
            Description = "Concerte, jazz, indie, techno și sesiuni de club.",
            FestivalEdition = edition
        };
        var visualArts = new FestivalSection
        {
            NameRo = "Arte vizuale",
            NameEn = "Visual arts",
            Description = "Expoziții urbane, sculptură, fotografie și instalații multimedia.",
            FestivalEdition = edition
        };
        var stageAndFilm = new FestivalSection
        {
            NameRo = "Scenă și film",
            NameEn = "Stage and film",
            Description = "Teatru, proiecții și întâlniri cu autori din zona culturală.",
            FestivalEdition = edition
        };
        var labsAndBooks = new FestivalSection
        {
            NameRo = "Ateliere și carte",
            NameEn = "Workshops and books",
            Description = "Laboratoare practice, lansări de carte și întâlniri pentru public.",
            FestivalEdition = edition
        };

        var concert = new EventCategory { NameRo = "Concert", NameEn = "Concert" };
        var exhibition = new EventCategory { NameRo = "Expoziție de artă", NameEn = "Art exhibition" };
        var play = new EventCategory { NameRo = "Piesă de teatru", NameEn = "Theatre play" };
        var workshop = new EventCategory { NameRo = "Workshop", NameEn = "Workshop" };
        var screening = new EventCategory { NameRo = "Proiecție film", NameEn = "Film screening" };
        var bookLaunch = new EventCategory { NameRo = "Lansare carte", NameEn = "Book launch" };
        var djSet = new EventCategory { NameRo = "DJ Set", NameEn = "DJ set" };

        var nationalTheatre = new Venue
        {
            Name = "Teatrul Național I.L. Caragiale",
            Address = "Bulevardul Nicolae Bălcescu 2",
            City = "București",
            TotalCapacity = 940,
            Stages = { new Stage { Name = "Sala Mare", Capacity = 940 } }
        };
        var odeon = new Venue
        {
            Name = "Teatrul Odeon",
            Address = "Calea Victoriei 40-42",
            City = "București",
            TotalCapacity = 300,
            Stages = { new Stage { Name = "Sala Studio", Capacity = 300 } }
        };
        var radioHall = new Venue
        {
            Name = "Sala Radio",
            Address = "Strada General Berthelot 60-64",
            City = "București",
            TotalCapacity = 860,
            Stages = { new Stage { Name = "Sala de concerte", Capacity = 860 } }
        };
        var palaceHall = new Venue
        {
            Name = "Sala Palatului",
            Address = "Strada Ion Câmpineanu 28",
            City = "București",
            TotalCapacity = 4050,
            Stages = { new Stage { Name = "Auditorium", Capacity = 4050 } }
        };
        var cismigiu = new Venue
        {
            Name = "Grădina Cișmigiu",
            Address = "Bulevardul Regina Elisabeta",
            City = "București",
            TotalCapacity = 700,
            Stages = { new Stage { Name = "Galerie in aer liber", Capacity = 700 } }
        };
        var gardenFilms = new Venue
        {
            Name = "Grădina cu Filme - CREART",
            Address = "Piața Alexandru Lahovari 7",
            City = "București",
            TotalCapacity = 220,
            Stages = { new Stage { Name = "Ecran exterior", Capacity = 220 } }
        };
        var smallTheatre = new Venue
        {
            Name = "Teatrul Mic",
            Address = "Strada Constantin Mille 16",
            City = "București",
            TotalCapacity = 180,
            Stages = { new Stage { Name = "Sala atelier", Capacity = 80 } }
        };
        var controlClub = new Venue
        {
            Name = "Control Club",
            Address = "Strada Constantin Mille 4",
            City = "Bucuresti",
            TotalCapacity = 420,
            Stages = { new Stage { Name = "Live room", Capacity = 420 } }
        };
        var quantic = new Venue
        {
            Name = "Quantic Club",
            Address = "Soseaua Grozavesti 82",
            City = "Bucuresti",
            TotalCapacity = 800,
            Stages = { new Stage { Name = "Main floor", Capacity = 800 } }
        };

        var smiley = new Artist { Name = "Smiley", Profession = "Cantaret", CountryCode = "RO", Bio = "Artist pop invitat ca headliner pentru concertul pop." };
        var connectR = new Artist { Name = "Connect-R", Profession = "Cantaret", CountryCode = "RO", Bio = "Performer urban si pop pentru seara de deschidere." };
        var teodora = new Artist { Name = "Teodora Enache", Profession = "Cantareata jazz", CountryCode = "RO", Bio = "Voce de jazz asociata serilor live din program." };
        var monoJacks = new Artist { Name = "The Mono Jacks", Profession = "Trupa indie", CountryCode = "RO", Bio = "Trupa indie romaneasca invitata in programul de club." };
        var mJago = new Artist { Name = "Mr. Jago", Profession = "Artist vizual", CountryCode = "GB", Bio = "Artist vizual pentru expozitia de arta urbana." };
        var shepard = new Artist { Name = "Shepard Fairey", Profession = "Artist vizual", CountryCode = "US", Bio = "Artist contemporan folosit pentru programul expozitional." };
        var marius = new Artist { Name = "Marius Manole", Profession = "Actor", CountryCode = "RO", Bio = "Actor roman pentru productia de comedie clasica." };
        var maia = new Artist { Name = "Maia Morgenstern", Profession = "Actrita", CountryCode = "RO", Bio = "Actrita invitata in programul de teatru." };
        var victor = new Artist { Name = "Victor Rebengiuc", Profession = "Actor", CountryCode = "RO", Bio = "Actor invitat pentru seara de teatru." };
        var cristian = new Artist { Name = "Cristi Puiu", Profession = "Regizor", CountryCode = "RO", Bio = "Regizor inclus in programul de proiectii si discutii." };
        var ioana = new Artist { Name = "Ioana Pârvulescu", Profession = "Scriitoare", CountryCode = "RO", Bio = "Autoare pentru laboratorul de scriere creativa." };
        var cartarescu = new Artist { Name = "Mircea Cărtărescu", Profession = "Scriitor", CountryCode = "RO", Bio = "Scriitor invitat la lansarea de carte." };
        var ana = new Artist { Name = "Ana Blandiana", Profession = "Scriitoare", CountryCode = "RO", Bio = "Autoare invitata la lansarea de poezie contemporana." };
        var priku = new Artist { Name = "Priku", Profession = "DJ", CountryCode = "RO", Bio = "DJ invitat pentru sesiuni techno minimal." };
        var arapu = new Artist { Name = "Arapu", Profession = "DJ", CountryCode = "RO", Bio = "DJ invitat pentru programul de noapte." };
        var bocelli = new Artist { Name = "Andrea Bocelli", Profession = "Cantaret", CountryCode = "IT", Bio = "Invitat special pentru gala de muzica clasica." };
        var bregovic = new Artist { Name = "Goran Bregovic", Profession = "Muzician", CountryCode = "BA", Bio = "Muzician invitat pentru seara de muzica latino." };
        var bonamassa = new Artist { Name = "Joe Bonamassa", Profession = "Muzician", CountryCode = "US", Bio = "Chitarist principal pentru concertul blues de noapte." };
        var brancusi = new Artist { Name = "Constantin Brâncuși", Profession = "Sculptor", CountryCode = "RO", Bio = "Referinta curatoriala pentru expozitia de sculptura contemporana." };
        var cantor = new Artist { Name = "Mircea Cantor", Profession = "Artist vizual", CountryCode = "RO", Bio = "Artist vizual implicat in selectia de fotografie de strada." };
        var kapoor = new Artist { Name = "Anish Kapoor", Profession = "Sculptor", CountryCode = "GB", Bio = "Artist asociat instalatiei multimedia." };
        var iures = new Artist { Name = "Marcel Iureș", Profession = "Actor", CountryCode = "RO", Bio = "Actor invitat pentru tragedia moderna." };
        var vladIvanov = new Artist { Name = "Vlad Ivanov", Profession = "Actor", CountryCode = "RO", Bio = "Actor invitat in productia de teatru absurd." };
        var adaCondeescu = new Artist { Name = "Ada Condeescu", Profession = "Actrita", CountryCode = "RO", Bio = "Actrita invitata in distributia pentru teatru absurd." };
        var alinaCojocaru = new Artist { Name = "Alina Cojocaru", Profession = "Dansatoare", CountryCode = "RO", Bio = "Coregraf invitat pentru atelierul de dans contemporan." };
        var porumboiu = new Artist { Name = "Corneliu Porumboiu", Profession = "Regizor", CountryCode = "RO", Bio = "Regizor invitat pentru blocul de scurtmetraje independente." };
        var raduJude = new Artist { Name = "Radu Jude", Profession = "Regizor", CountryCode = "RO", Bio = "Regizor invitat pentru proiectia de film romanesc restaurat." };
        var atwood = new Artist { Name = "Margaret Atwood", Profession = "Scriitoare", CountryCode = "CA", Bio = "Scriitoare invitata la lansare de roman contemporan." };
        var rushdie = new Artist { Name = "Salman Rushdie", Profession = "Scriitor", CountryCode = "GB", Bio = "Scriitor invitat la lansare de eseu cultural." };
        var carlCox = new Artist { Name = "Carl Cox", Profession = "DJ", CountryCode = "GB", Bio = "DJ invitat pentru sesiunea house." };
        var armin = new Artist { Name = "Armin van Buuren", Profession = "DJ", CountryCode = "NL", Bio = "DJ invitat pentru sesiunea trance clasic." };

        var sponsors = new[]
        {
            new Sponsor { Name = "Lidl Romania", Category = "General", ContactName = "Andrei Ionescu", ContactEmail = "andrei.ionescu@lidl.ro", LogoUrl = "/assets/sponsors/lidl.svg", WebsiteUrl = "https://www.lidl.ro" },
            new Sponsor { Name = "OMV Petrom", Category = "General", ContactName = "Maria Popescu", ContactEmail = "maria.popescu@omvpetrom.com", LogoUrl = "/assets/sponsors/omv-petrom-light.svg", WebsiteUrl = "https://www.omvpetrom.com" },
            new Sponsor { Name = "British American Tobacco", Category = "General", ContactName = "Radu Stan", ContactEmail = "radu.stan@bat.com", LogoUrl = "/assets/sponsors/british-american-tobacco-light.svg", WebsiteUrl = "https://www.bat.com/" },
            new Sponsor { Name = "Banca Transilvania", Category = "Financiar", ContactName = "Ioana Dumitrescu", ContactEmail = "ioanadumitrescu@bancatransilvania.ro", LogoUrl = "/assets/sponsors/banca-transilvania-light.svg", WebsiteUrl = "https://www.bancatransilvania.ro/" },
            new Sponsor { Name = "Mastercard", Category = "Financiar", ContactName = "Victor Marinescu", ContactEmail = "victor.marinescu@mastercard.com", LogoUrl = "/assets/sponsors/mastercard.svg", WebsiteUrl = "https://www.mastercard.ro" },
            new Sponsor { Name = "ING Bank Romania", Category = "Financiar", ContactName = "Alina Georgescu", ContactEmail = "alina.georgescu@ing.com", LogoUrl = "/assets/sponsors/ing-light.svg", WebsiteUrl = "https://ing.ro" },
            new Sponsor { Name = "FAN Courier", Category = "Logistic", ContactName = "Ciprian Rusu", ContactEmail = "ciprian.rusu@fancourier.ro", LogoUrl = "/assets/sponsors/fan-courier-light.svg", WebsiteUrl = "https://www.fancourier.ro" },
            new Sponsor { Name = "DHL Express Romania", Category = "Logistic", ContactName = "Laura Petrescu", ContactEmail = "laura.petrescu@dhl.com", LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/a/ac/DHL_Logo.svg", WebsiteUrl = "https://www.dhl.com/ro-ro/home.html" },
            new Sponsor { Name = "Pro TV", Category = "Media", ContactName = "Alexandra Tudor", ContactEmail = "alexandra.tudor@protv.ro", LogoUrl = "/assets/sponsors/pro-tv-light.svg", WebsiteUrl = "https://protv.ro" },
            new Sponsor { Name = "Rock FM", Category = "Media", ContactName = "Mihai Enache", ContactEmail = "mihai.enache@rockfm.ro", LogoUrl = "/assets/sponsors/rock-fm.svg", WebsiteUrl = "https://www.rockfm.ro" },
            new Sponsor { Name = "Radio Guerrilla", Category = "Media", ContactName = "Raluca Iacob", ContactEmail = "iacob_raluca@radioguerrilla.ro", LogoUrl = "/assets/sponsors/radio-guerrilla.svg", WebsiteUrl = "https://www.guerrillaradio.ro/" },
            new Sponsor { Name = "Vodafone Romania", Category = "Tehnologic", ContactName = "Bogdan Matei", ContactEmail = "bogdan.matei@vodafone.ro", LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/e/ef/Vodafone_Logo.svg", WebsiteUrl = "https://www.vodafone.ro" },
            new Sponsor { Name = "Bitdefender", Category = "Tehnologic", ContactName = "Diana Costache", ContactEmail = "diana.costache@bitdefender.com", LogoUrl = "/assets/sponsors/bitdefender-light.svg", WebsiteUrl = "https://www.bitdefender.ro" },
            new Sponsor { Name = "Cărturești", Category = "Cultural", ContactName = "George Barbu", ContactEmail = "george.barbu@carturesti.com", LogoUrl = "https://7arte.org/wp-content/uploads/2024/02/Carturesti-logo-2022.svg", WebsiteUrl = "https://carturesti.ro" },
            new Sponsor { Name = "Institutul Cultural Român", Category = "Cultural", ContactName = "Irina Moldovan", ContactEmail = "irinamoldovan@icr.ro", LogoUrl = "/assets/sponsors/institutul-cultural-roman.svg", WebsiteUrl = "https://www.icr.ro" }
        };

        context.AddRange(
            edition,
            music,
            visualArts,
            stageAndFilm,
            labsAndBooks,
            concert,
            exhibition,
            play,
            workshop,
            screening,
            bookLaunch,
            djSet);
        context.AddRange(nationalTheatre, odeon, radioHall, palaceHall, cismigiu, gardenFilms, smallTheatre, controlClub, quantic);
        context.AddRange(
            smiley, connectR, teodora, monoJacks, mJago, shepard, marius, maia, victor, cristian, ioana, cartarescu, ana, priku, arapu,
            bocelli, bregovic, bonamassa, brancusi, cantor, kapoor, iures, vladIvanov, adaCondeescu, alinaCojocaru, porumboiu, raduJude, atwood, rushdie, carlCox, armin);
        context.AddRange(sponsors);
        await context.SaveChangesAsync();

        var events = new
        {
            Pop = new Event
            {
                Title = "Concert pop",
                Description = "Seară pop cu artiști români și un format de sală mare.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = concert,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 120,
                AgeRating = "All ages",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Concert pop"],
                IsPublished = true
            },
            Jazz = new Event
            {
                Title = "Seară de jazz",
                Description = "Concert de jazz cu repertoriu vocal și improvizație.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = concert,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 120,
                AgeRating = "All ages",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Seară de jazz"],
                IsPublished = true
            },
            ClassicalGala = new Event
            {
                Title = "Gală de muzică clasică",
                Description = "Gală orchestral-vocală cu repertoriu clasic și invitați internaționali.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = concert,
                Country = "Romania / Italy",
                Language = "Italian / Instrumental",
                DurationMinutes = 130,
                AgeRating = "All ages",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Gală de muzică clasică"],
                IsPublished = true
            },
            LatinNight = new Event
            {
                Title = "Muzică latino",
                Description = "Concert latino în aer liber, orientat spre ritmuri de dans și energie de seară.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = concert,
                Country = "Bosnia and Herzegovina",
                Language = "Instrumental",
                DurationMinutes = 120,
                AgeRating = "All ages",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Muzică latino"],
                IsPublished = true
            },
            NightBlues = new Event
            {
                Title = "Blues de noapte",
                Description = "Concert blues în format de club, cu accent pe improvizație și solo-uri de chitară.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = concert,
                Country = "United States",
                Language = "English",
                DurationMinutes = 110,
                AgeRating = "16+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Blues de noapte"],
                IsPublished = true
            },
            UrbanArt = new Event
            {
                Title = "Expoziție artă urbană",
                Description = "Expoziție de artă urbană cu lucrări grafice, afișe și intervenții vizuale în spațiu public.",
                FestivalEdition = edition,
                FestivalSection = visualArts,
                EventCategory = exhibition,
                Country = "Romania / United Kingdom / United States",
                Language = "Romanian / English",
                DurationMinutes = 480,
                AgeRating = "All ages",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Expoziție artă urbană"],
                IsPublished = true
            },
            Sculpture = new Event
            {
                Title = "Expoziție sculptură contemporană",
                Description = "Expoziție axată pe sculptură contemporană, volum și dialog între materiale.",
                FestivalEdition = edition,
                FestivalSection = visualArts,
                EventCategory = exhibition,
                Country = "Romania / United Kingdom",
                Language = "Romanian / English",
                DurationMinutes = 420,
                AgeRating = "All ages",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Expoziție sculptură contemporană"],
                IsPublished = true
            },
            StreetPhoto = new Event
            {
                Title = "Fotografie de stradă",
                Description = "Selecție curatorială de fotografie de stradă despre ritm urban și spațiu public.",
                FestivalEdition = edition,
                FestivalSection = visualArts,
                EventCategory = exhibition,
                Country = "Romania",
                Language = "Romanian / English",
                DurationMinutes = 420,
                AgeRating = "All ages",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Fotografie de stradă"],
                IsPublished = true
            },
            MultimediaInstallation = new Event
            {
                Title = "Instalație multimedia",
                Description = "Instalație multimedia cu sunet, proiecție și interacțiune vizuală în timp real.",
                FestivalEdition = edition,
                FestivalSection = visualArts,
                EventCategory = exhibition,
                Country = "Romania / United Kingdom / United States",
                Language = "Romanian / English",
                DurationMinutes = 240,
                AgeRating = "12+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Instalație multimedia"],
                IsPublished = true
            },
            Comedy = new Event
            {
                Title = "Comedie clasică",
                Description = "Spectacol de teatru cu distribuție românească și ritm de comedie clasică.",
                FestivalEdition = edition,
                FestivalSection = stageAndFilm,
                EventCategory = play,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 120,
                AgeRating = "12+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Comedie clasică"],
                IsPublished = true
            },
            ModernTragedy = new Event
            {
                Title = "Tragedie modernă",
                Description = "Montare de teatru contemporan, concentrată pe conflict psihologic și ritm dramatic.",
                FestivalEdition = edition,
                FestivalSection = stageAndFilm,
                EventCategory = play,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 140,
                AgeRating = "16+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Tragedie modernă"],
                IsPublished = true
            },
            AbsurdTheatre = new Event
            {
                Title = "Teatru absurd",
                Description = "Spectacol construit pe dialog fragmentat și compoziție vizuală minimalistă.",
                FestivalEdition = edition,
                FestivalSection = stageAndFilm,
                EventCategory = play,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 90,
                AgeRating = "15+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Teatru absurd"],
                IsPublished = true
            },
            Photography = new Event
            {
                Title = "Atelier de fotografie pentru începători",
                Description = "Atelier practic despre compoziție, lumină și selecție de cadre pentru publicul la început de drum.",
                FestivalEdition = edition,
                FestivalSection = labsAndBooks,
                EventCategory = workshop,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 180,
                AgeRating = "14+",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Atelier de fotografie pentru începători"],
                IsPublished = true
            },
            Writing = new Event
            {
                Title = "Laborator de scriere creativă",
                Description = "Sesiune de lucru pentru proză scurtă, dialog și observație urbană.",
                FestivalEdition = edition,
                FestivalSection = labsAndBooks,
                EventCategory = workshop,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 120,
                AgeRating = "16+",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Laborator de scriere creativă"],
                IsPublished = true
            },
            DigitalArtWorkshop = new Event
            {
                Title = "Atelier de artă digitală",
                Description = "Atelier practic despre tehnici digitale, compoziție vizuală și flux de lucru creativ.",
                FestivalEdition = edition,
                FestivalSection = labsAndBooks,
                EventCategory = workshop,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 150,
                AgeRating = "14+",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Atelier de artă digitală"],
                IsPublished = true
            },
            DanceWorkshop = new Event
            {
                Title = "Atelier de dans contemporan",
                Description = "Atelier de mișcare orientat pe tehnici de dans contemporan și expresie scenică.",
                FestivalEdition = edition,
                FestivalSection = labsAndBooks,
                EventCategory = workshop,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 120,
                AgeRating = "14+",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Atelier de dans contemporan"],
                IsPublished = true
            },
            Film = new Event
            {
                Title = "Proiecție film cult",
                Description = "Proiecție de film românesc urmată de o discuție despre restaurare și memoria culturală.",
                FestivalEdition = edition,
                FestivalSection = stageAndFilm,
                EventCategory = screening,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 120,
                AgeRating = "15+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Proiecție film cult"],
                IsPublished = true
            },
            IndieShorts = new Event
            {
                Title = "Scurtmetraje independente",
                Description = "Selecție de scurtmetraje independente urmată de discuții cu regizori invitați.",
                FestivalEdition = edition,
                FestivalSection = stageAndFilm,
                EventCategory = screening,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 110,
                AgeRating = "15+",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Scurtmetraje independente"],
                IsPublished = true
            },
            RestoredFilm = new Event
            {
                Title = "Film românesc restaurat",
                Description = "Proiecție de film românesc restaurat, cu introducere despre procesul de conservare.",
                FestivalEdition = edition,
                FestivalSection = stageAndFilm,
                EventCategory = screening,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 120,
                AgeRating = "12+",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Film românesc restaurat"],
                IsPublished = true
            },
            Book = new Event
            {
                Title = "Lansare volum poezie contemporană",
                Description = "Lansare și dialog public cu autori români contemporani.",
                FestivalEdition = edition,
                FestivalSection = labsAndBooks,
                EventCategory = bookLaunch,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 60,
                AgeRating = "All ages",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Lansare volum poezie contemporană"],
                IsPublished = true
            },
            ContemporaryNovel = new Event
            {
                Title = "Lansare roman contemporan",
                Description = "Lansare de roman contemporan cu lectură publică și sesiune de întrebări.",
                FestivalEdition = edition,
                FestivalSection = labsAndBooks,
                EventCategory = bookLaunch,
                Country = "Canada",
                Language = "English",
                DurationMinutes = 70,
                AgeRating = "All ages",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Lansare roman contemporan"],
                IsPublished = true
            },
            CulturalEssay = new Event
            {
                Title = "Lansare eseu cultural",
                Description = "Lansare de eseu cultural cu discuție moderată despre scena artistică actuală.",
                FestivalEdition = edition,
                FestivalSection = labsAndBooks,
                EventCategory = bookLaunch,
                Country = "United Kingdom",
                Language = "English",
                DurationMinutes = 75,
                AgeRating = "All ages",
                RequiresTicket = false,
                ImageUrl = EventImageUrls["Lansare eseu cultural"],
                IsPublished = true
            },
            Indie = new Event
            {
                Title = "Indie românesc",
                Description = "Concert indie cu program de seară în club.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = concert,
                Country = "Romania",
                Language = "Romanian",
                DurationMinutes = 120,
                AgeRating = "16+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Indie românesc"],
                IsPublished = true
            },
            Techno = new Event
            {
                Title = "Sesiune techno minimal",
                Description = "Program de noapte cu DJ români, gândit ca eveniment cu acces pe bază de pass.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = djSet,
                Country = "Romania",
                Language = "Instrumental",
                DurationMinutes = 240,
                AgeRating = "18+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Sesiune techno minimal"],
                IsPublished = true
            },
            HouseSession = new Event
            {
                Title = "Sesiune house",
                Description = "Program house de noapte, conceput pentru dans continuu în format de club.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = djSet,
                Country = "United Kingdom",
                Language = "Instrumental",
                DurationMinutes = 210,
                AgeRating = "18+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Sesiune house"],
                IsPublished = true
            },
            TranceSession = new Event
            {
                Title = "Sesiune trance clasică",
                Description = "Sesiune trance clasică cu seturi extinse și producție de lumini.",
                FestivalEdition = edition,
                FestivalSection = music,
                EventCategory = djSet,
                Country = "Netherlands",
                Language = "Instrumental",
                DurationMinutes = 240,
                AgeRating = "18+",
                RequiresTicket = true,
                ImageUrl = EventImageUrls["Sesiune trance clasică"],
                IsPublished = true
            }
        };

        context.Events.AddRange(
            events.Pop,
            events.Jazz,
            events.ClassicalGala,
            events.LatinNight,
            events.NightBlues,
            events.UrbanArt,
            events.Sculpture,
            events.StreetPhoto,
            events.MultimediaInstallation,
            events.Comedy,
            events.ModernTragedy,
            events.AbsurdTheatre,
            events.Photography,
            events.Writing,
            events.DigitalArtWorkshop,
            events.DanceWorkshop,
            events.Film,
            events.IndieShorts,
            events.RestoredFilm,
            events.Book,
            events.ContemporaryNovel,
            events.CulturalEssay,
            events.Indie,
            events.Techno,
            events.HouseSession,
            events.TranceSession);
        await context.SaveChangesAsync();

        context.EventArtists.AddRange(
            new EventArtist { EventId = events.Pop.Id, ArtistId = smiley.Id, Role = "Headliner" },
            new EventArtist { EventId = events.Pop.Id, ArtistId = connectR.Id, Role = "Invitat" },
            new EventArtist { EventId = events.Jazz.Id, ArtistId = teodora.Id, Role = "Solist" },
            new EventArtist { EventId = events.ClassicalGala.Id, ArtistId = bocelli.Id, Role = "Invitat special" },
            new EventArtist { EventId = events.LatinNight.Id, ArtistId = bregovic.Id, Role = "Headliner" },
            new EventArtist { EventId = events.NightBlues.Id, ArtistId = bonamassa.Id, Role = "Headliner" },
            new EventArtist { EventId = events.UrbanArt.Id, ArtistId = mJago.Id, Role = "Artist vizual" },
            new EventArtist { EventId = events.UrbanArt.Id, ArtistId = shepard.Id, Role = "Artist vizual" },
            new EventArtist { EventId = events.Sculpture.Id, ArtistId = brancusi.Id, Role = "Artist invitat" },
            new EventArtist { EventId = events.StreetPhoto.Id, ArtistId = cantor.Id, Role = "Curator invitat" },
            new EventArtist { EventId = events.MultimediaInstallation.Id, ArtistId = kapoor.Id, Role = "Artist invitat" },
            new EventArtist { EventId = events.Comedy.Id, ArtistId = marius.Id, Role = "Actor" },
            new EventArtist { EventId = events.Comedy.Id, ArtistId = maia.Id, Role = "Actrita" },
            new EventArtist { EventId = events.Comedy.Id, ArtistId = victor.Id, Role = "Actor" },
            new EventArtist { EventId = events.ModernTragedy.Id, ArtistId = iures.Id, Role = "Actor" },
            new EventArtist { EventId = events.AbsurdTheatre.Id, ArtistId = vladIvanov.Id, Role = "Actor" },
            new EventArtist { EventId = events.AbsurdTheatre.Id, ArtistId = adaCondeescu.Id, Role = "Actrita" },
            new EventArtist { EventId = events.Writing.Id, ArtistId = ioana.Id, Role = "Coordonator" },
            new EventArtist { EventId = events.DigitalArtWorkshop.Id, ArtistId = cantor.Id, Role = "Mentor" },
            new EventArtist { EventId = events.DanceWorkshop.Id, ArtistId = alinaCojocaru.Id, Role = "Coordonator" },
            new EventArtist { EventId = events.Film.Id, ArtistId = cristian.Id, Role = "Invitat" },
            new EventArtist { EventId = events.IndieShorts.Id, ArtistId = porumboiu.Id, Role = "Invitat" },
            new EventArtist { EventId = events.RestoredFilm.Id, ArtistId = raduJude.Id, Role = "Invitat" },
            new EventArtist { EventId = events.Book.Id, ArtistId = cartarescu.Id, Role = "Autor" },
            new EventArtist { EventId = events.Book.Id, ArtistId = ana.Id, Role = "Autor" },
            new EventArtist { EventId = events.ContemporaryNovel.Id, ArtistId = atwood.Id, Role = "Autor" },
            new EventArtist { EventId = events.CulturalEssay.Id, ArtistId = rushdie.Id, Role = "Autor" },
            new EventArtist { EventId = events.Indie.Id, ArtistId = monoJacks.Id, Role = "Trupa" },
            new EventArtist { EventId = events.Techno.Id, ArtistId = priku.Id, Role = "DJ" },
            new EventArtist { EventId = events.Techno.Id, ArtistId = arapu.Id, Role = "DJ" },
            new EventArtist { EventId = events.HouseSession.Id, ArtistId = carlCox.Id, Role = "DJ" },
            new EventArtist { EventId = events.TranceSession.Id, ArtistId = armin.Id, Role = "DJ" });

        var nationalTheatreStage = nationalTheatre.Stages.First();
        var odeonStage = odeon.Stages.First();
        var radioStage = radioHall.Stages.First();
        var palaceStage = palaceHall.Stages.First();
        var cismigiuStage = cismigiu.Stages.First();
        var gardenFilmStage = gardenFilms.Stages.First();
        var smallTheatreStage = smallTheatre.Stages.First();
        var controlStage = controlClub.Stages.First();
        var quanticStage = quantic.Stages.First();

        context.EventSchedules.AddRange(
            new EventSchedule { EventId = events.UrbanArt.Id, StageId = cismigiuStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 11, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 19, 0, 0), IsAllDay = true, Price = 0, Notes = "Acces liber" },
            new EventSchedule { EventId = events.Photography.Id, StageId = smallTheatreStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 13, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 16, 0, 0), Price = 0, Notes = "Necesită înscriere" },
            new EventSchedule { EventId = events.Comedy.Id, StageId = nationalTheatreStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 19, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 21, 30, 0), Price = 90 },
            new EventSchedule { EventId = events.Jazz.Id, StageId = radioStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 20, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 22, 0, 0), Price = 70 },
            new EventSchedule { EventId = events.Techno.Id, StageId = quanticStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 16, 22, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 17, 2, 30, 0), Price = 85 },
            new EventSchedule { EventId = events.Writing.Id, StageId = odeonStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 17, 12, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 17, 14, 0, 0), Price = 0 },
            new EventSchedule { EventId = events.Film.Id, StageId = gardenFilmStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 17, 17, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 17, 19, 30, 0), Price = 45 },
            new EventSchedule { EventId = events.Pop.Id, StageId = palaceStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 17, 20, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 17, 22, 30, 0), Price = 120 },
            new EventSchedule { EventId = events.ClassicalGala.Id, StageId = palaceStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 18, 20, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 18, 22, 10, 0), Price = 140 },
            new EventSchedule { EventId = events.Sculpture.Id, StageId = cismigiuStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 18, 11, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 18, 18, 0, 0), IsAllDay = true, Price = 0, Notes = "Acces liber" },
            new EventSchedule { EventId = events.DigitalArtWorkshop.Id, StageId = smallTheatreStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 18, 12, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 18, 14, 30, 0), Price = 0, Notes = "Număr limitat de locuri" },
            new EventSchedule { EventId = events.Indie.Id, StageId = controlStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 19, 20, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 19, 22, 0, 0), Price = 75 },
            new EventSchedule { EventId = events.StreetPhoto.Id, StageId = cismigiuStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 19, 10, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 19, 18, 0, 0), IsAllDay = true, Price = 0, Notes = "Acces liber" },
            new EventSchedule { EventId = events.IndieShorts.Id, StageId = gardenFilmStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 19, 21, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 19, 22, 50, 0), Price = 35 },
            new EventSchedule { EventId = events.LatinNight.Id, StageId = cismigiuStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 20, 20, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 20, 22, 0, 0), Price = 0, Notes = "Acces liber" },
            new EventSchedule { EventId = events.ModernTragedy.Id, StageId = nationalTheatreStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 20, 19, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 20, 21, 20, 0), Price = 95 },
            new EventSchedule { EventId = events.UrbanArt.Id, StageId = cismigiuStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 21, 11, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 21, 19, 0, 0), IsAllDay = true, Price = 0, Notes = "Tur ghidat la ora 17:00" },
            new EventSchedule { EventId = events.ContemporaryNovel.Id, StageId = odeonStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 21, 16, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 21, 17, 10, 0), Price = 0 },
            new EventSchedule { EventId = events.AbsurdTheatre.Id, StageId = smallTheatreStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 22, 19, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 22, 21, 0, 0), Price = 60 },
            new EventSchedule { EventId = events.NightBlues.Id, StageId = controlStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 22, 22, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 22, 23, 50, 0), Price = 80 },
            new EventSchedule { EventId = events.Book.Id, StageId = odeonStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 23, 15, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 23, 16, 0, 0), Price = 0 },
            new EventSchedule { EventId = events.Comedy.Id, StageId = nationalTheatreStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 23, 19, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 23, 21, 30, 0), Price = 90 },
            new EventSchedule { EventId = events.MultimediaInstallation.Id, StageId = cismigiuStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 24, 18, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 24, 22, 0, 0), Price = 30 },
            new EventSchedule { EventId = events.DanceWorkshop.Id, StageId = odeonStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 24, 13, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 24, 15, 0, 0), Price = 0 },
            new EventSchedule { EventId = events.HouseSession.Id, StageId = quanticStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 24, 22, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 25, 2, 0, 0), Price = 90 },
            new EventSchedule { EventId = events.RestoredFilm.Id, StageId = gardenFilmStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 25, 20, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 25, 22, 30, 0), Price = 40 },
            new EventSchedule { EventId = events.CulturalEssay.Id, StageId = odeonStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 25, 16, 0, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 25, 17, 15, 0), Price = 0 },
            new EventSchedule { EventId = events.TranceSession.Id, StageId = quanticStage.Id, StartDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 25, 22, 30, 0), EndDateTime = DateTimeUtilities.UtcDateTime(2026, 6, 26, 2, 30, 0), Price = 95 });

        await context.SaveChangesAsync();
    }

    private static async Task ResetLegacyDemoDataAsync(AppDbContext context)
    {
        var hasLegacySeed = await context.Events.AnyAsync(e =>
            e.Title == "To Be or Not To Be" ||
            e.Title == "Opening Night Concert" ||
            e.Title == "City Masks Exhibition" ||
            e.Title == "Acting for Public Spaces");

        var hasOutdatedEdition = await context.FestivalEditions.AnyAsync(e =>
            e.Name != "Just a Regular Arts Festival" ||
            e.Year != 2026);
        var hasMissingLocalizedLookups = await context.FestivalSections.AnyAsync(s => s.NameRo == "" || s.NameEn == "") ||
            await context.EventCategories.AnyAsync(c => c.NameRo == "" || c.NameEn == "");
        var hasInsufficientDemoEvents = await context.Events.CountAsync() < 20;
        var hasMissingRomanianDiacritics = await context.Events.AnyAsync(e =>
            e.Title == "Atelier de fotografie pentru incepatori" ||
            e.Title == "Expozitie arta urbana" ||
            e.Title == "Gala de muzica clasica");
        var hasMissingRomanianArtistDiacritics = await context.Artists.AnyAsync(a =>
            a.Name == "Ioana Parvulescu" ||
            a.Name == "Mircea Cartarescu" ||
            a.Name == "Constantin Brancusi" ||
            a.Name == "Marcel Iures");
        var hasOutdatedSponsors = await context.Sponsors.CountAsync() != 15 ||
            await context.Sponsors.AnyAsync(s =>
                s.WebsiteUrl == "" ||
                s.LogoUrl == "" ||
                s.LogoUrl.StartsWith("assets/sponsors/") ||
                s.Name == "glo" ||
                s.Name == "Carturesti" ||
                s.Name == "Institutul Cultural Roman" ||
                s.Name == "CÄƒrtureÈ™ti" ||
                s.Name == "Institutul Cultural RomÃ¢n" ||
                (s.Name == "Lidl Romania" && s.LogoUrl != "/assets/sponsors/lidl.svg") ||
                (s.Name == "OMV Petrom" && s.LogoUrl != "/assets/sponsors/omv-petrom-light.svg") ||
                (s.Name == "British American Tobacco" && s.LogoUrl != "/assets/sponsors/british-american-tobacco-light.svg") ||
                (s.Name == "Banca Transilvania" && s.LogoUrl != "/assets/sponsors/banca-transilvania-light.svg") ||
                (s.Name == "Mastercard" && s.LogoUrl != "/assets/sponsors/mastercard.svg") ||
                (s.Name == "ING Bank Romania" && s.LogoUrl != "/assets/sponsors/ing-light.svg") ||
                (s.Name == "FAN Courier" && s.LogoUrl != "/assets/sponsors/fan-courier-light.svg") ||
                (s.Name == "Pro TV" && s.LogoUrl != "/assets/sponsors/pro-tv-light.svg") ||
                (s.Name == "Rock FM" && s.LogoUrl != "/assets/sponsors/rock-fm.svg") ||
                (s.Name == "Radio Guerrilla" && s.LogoUrl != "/assets/sponsors/radio-guerrilla.svg") ||
                (s.Name == "Bitdefender" && s.LogoUrl != "/assets/sponsors/bitdefender-light.svg") ||
                (s.Name == "Institutul Cultural Român" && s.LogoUrl != "/assets/sponsors/institutul-cultural-roman.svg"));

        if (!hasLegacySeed && !hasOutdatedEdition && !hasMissingLocalizedLookups && !hasInsufficientDemoEvents && !hasMissingRomanianDiacritics && !hasMissingRomanianArtistDiacritics && !hasOutdatedSponsors)
            return;

        context.StaffVenueAssignments.RemoveRange(context.StaffVenueAssignments);
        context.Reservations.RemoveRange(context.Reservations);
        context.TicketPasses.RemoveRange(context.TicketPasses);
        context.EventArtists.RemoveRange(context.EventArtists);
        context.EventSponsors.RemoveRange(context.EventSponsors);
        context.EventSchedules.RemoveRange(context.EventSchedules);
        context.Events.RemoveRange(context.Events);
        context.Stages.RemoveRange(context.Stages);
        context.Venues.RemoveRange(context.Venues);
        context.Artists.RemoveRange(context.Artists);
        context.Sponsors.RemoveRange(context.Sponsors);
        context.FestivalSections.RemoveRange(context.FestivalSections);
        context.EventCategories.RemoveRange(context.EventCategories);
        context.FestivalEditions.RemoveRange(context.FestivalEditions);
        await context.SaveChangesAsync();
    }

    private static async Task ApplySeedAdjustmentsAsync(AppDbContext context)
    {
        var eventTitles = EventImageUrls.Keys.ToList();
        var seededEvents = await context.Events
            .Where(e => eventTitles.Contains(e.Title))
            .ToListAsync();

        var hasChanges = false;
        foreach (var seededEvent in seededEvents)
        {
            var imageUrl = EventImageUrls[seededEvent.Title];
            if (seededEvent.ImageUrl == imageUrl)
                continue;

            seededEvent.ImageUrl = imageUrl;
            hasChanges = true;
        }

        if (!hasChanges)
            return;

        await context.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string fullName,
        string password,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);

        return user;
    }
}

