using Microsoft.EntityFrameworkCore;

namespace dz;

public static class DbInitializer
{
    public static void Initialize(AirlineDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Airplanes.Any())
        {
            return;
        }

        var plane1 = new Airplane
        {
            Model = "Boeing 737-800",
            Type = "Пасажирський",
            MaxPassengers = 189,
            Country = "США"
        };

        var plane2 = new Airplane
        {
            Model = "Airbus A320",
            Type = "Пасажирський",
            MaxPassengers = 180,
            Country = "Франція"
        };

        var plane3 = new Airplane
        {
            Model = "Embraer E195",
            Type = "Регіональний",
            MaxPassengers = 124,
            Country = "Бразилія"
        };

        context.Airplanes.AddRange(plane1, plane2, plane3);
        context.SaveChanges();

        var client1 = new Client
        {
            FirstName = "Олександр",
            LastName = "Коваленко",
            Email = "oleksandr.kovalenko@gmail.com",
            Gender = "Чоловіча",
            Account = new Account
            {
                Login = "koval_alex",
                Password = "hashed_pass_123"
            }
        };

        var client2 = new Client
        {
            FirstName = "Марія",
            LastName = "Шевченко",
            Email = "maria.shevchenko@ukr.net",
            Gender = "Жіноча",
            Account = new Account
            {
                Login = "maria_sheva",
                Password = "securePassword!45"
            }
        };

        var client3 = new Client
        {
            FirstName = "Дмитро",
            LastName = "Бондаренко",
            Email = "d.bondar@outlook.com",
            Gender = "Чоловіча",
            Account = new Account
            {
                Login = "bondar_d",
                Password = "dmitriyPass2026"
            }
        };

        context.Clients.AddRange(client1, client2, client3);
        context.SaveChanges();

        var flight1 = new Flight
        {
            FlightNumber = "PS-701",
            Airplane = plane1,
            DepartureTime = DateTime.UtcNow.AddDays(1).Date.AddHours(8).AddMinutes(30),
            ArrivalTime = DateTime.UtcNow.AddDays(1).Date.AddHours(10).AddMinutes(15),
            DeparturePlace = "Київ (Бориспіль)",
            ArrivalPlace = "Варшава (Шопен)",
            Clients = new List<Client> { client1, client2 }
        };

        var flight2 = new Flight
        {
            FlightNumber = "LH-1490",
            Airplane = plane2,
            DepartureTime = DateTime.UtcNow.AddDays(2).Date.AddHours(14).AddMinutes(0),
            ArrivalTime = DateTime.UtcNow.AddDays(2).Date.AddHours(16).AddMinutes(45),
            DeparturePlace = "Франкфурт-на-Майні",
            ArrivalPlace = "Париж (Шарль-де-Голль)",
            Clients = new List<Client> { client2, client3 }
        };

        var flight3 = new Flight
        {
            FlightNumber = "W6-6121",
            Airplane = plane3,
            DepartureTime = DateTime.UtcNow.AddDays(3).Date.AddHours(6).AddMinutes(15),
            ArrivalTime = DateTime.UtcNow.AddDays(3).Date.AddHours(9).AddMinutes(0),
            DeparturePlace = "Краків (Іоанн Павло II)",
            ArrivalPlace = "Рим (Фьюмічіно)",
            Clients = new List<Client> { client1, client3 }
        };

        context.Flights.AddRange(flight1, flight2, flight3);
        context.SaveChanges();
    }
}
