using Microsoft.EntityFrameworkCore;

namespace dz;

public static class DbInitializer
{
    public static void Initialize(GamesDbContext context)
    {
        context.Database.Migrate();

        if (context.Countries.Any())
        {
            return;
        }

        var ukraine = new Country { Name = "Україна" };
        var usa = new Country { Name = "США" };
        var poland = new Country { Name = "Польща" };
        context.Countries.AddRange(ukraine, usa, poland);
        context.SaveChanges();

        var kyiv = new City { Name = "Київ", Country = ukraine };
        var lviv = new City { Name = "Львів", Country = ukraine };
        var warsaw = new City { Name = "Варшава", Country = poland };
        var seattle = new City { Name = "Сіетл", Country = usa };
        context.Cities.AddRange(kyiv, lviv, warsaw, seattle);
        context.SaveChanges();

        var gsc = new Studio
        {
            Name = "GSC Game World",
            FoundationYear = 1995,
            Country = ukraine
        };

        var valve = new Studio
        {
            Name = "Valve Corporation",
            FoundationYear = 1996,
            Country = usa
        };

        var cdpr = new Studio
        {
            Name = "CD Projekt RED",
            FoundationYear = 2002,
            Country = poland
        };

        context.Studios.AddRange(gsc, valve, cdpr);
        context.SaveChanges();

        var b1 = new StudioBranch { Studio = gsc, City = kyiv, Address = "вул. Ділова, 5" };
        var b2 = new StudioBranch { Studio = cdpr, City = warsaw, Address = "Jagiellonska 74" };
        var b3 = new StudioBranch { Studio = cdpr, City = lviv, Address = "вул. Героїв УПА, 73" };
        var b4 = new StudioBranch { Studio = valve, City = seattle, Address = "Bellevue, NE 4th St" };
        context.StudioBranches.AddRange(b1, b2, b3, b4);
        context.SaveChanges();

        var game1 = new Game
        {
            Title = "S.T.A.L.K.E.R. 2: Heart of Chornobyl",
            Genre = "Action / Survival Horror / FPS",
            ReleaseYear = 2024,
            GameMode = "Single-player",
            Studio = gsc
        };

        var game2 = new Game
        {
            Title = "Cossacks 3",
            Genre = "RTS",
            ReleaseYear = 2016,
            GameMode = "Single-player / Multiplayer",
            Studio = gsc
        };

        var game3 = new Game
        {
            Title = "Half-Life: Alyx",
            Genre = "VR FPS",
            ReleaseYear = 2020,
            GameMode = "Single-player",
            Studio = valve
        };

        var game4 = new Game
        {
            Title = "The Witcher 3: Wild Hunt",
            Genre = "Action RPG",
            ReleaseYear = 2015,
            GameMode = "Single-player",
            Studio = cdpr
        };

        var game5 = new Game
        {
            Title = "Cyberpunk 2077",
            Genre = "Action RPG / Sci-Fi",
            ReleaseYear = 2020,
            GameMode = "Single-player",
            Studio = cdpr
        };

        context.Games.AddRange(game1, game2, game3, game4, game5);
        context.SaveChanges();
    }
}
