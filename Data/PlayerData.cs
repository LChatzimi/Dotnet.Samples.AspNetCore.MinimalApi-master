namespace Dotnet.Samples.AspNetCore.MinimalApi;

public static class PlayerData
{
    public static List<Player> CreateStarting11()
    {
        return
        [
            new()
            {
                Id = 1,
                FirstName = "Damián",
                MiddleName = "Emiliano",
                LastName = "Martínez",
                DateOfBirth = new DateTime(1992, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                SquadNumber = 23,
                Position = "Goalkeeper",
                AbbrPosition = "GK",
                League = "Premier League",
                Starting11 = true,
            }
        ];
    }
}
