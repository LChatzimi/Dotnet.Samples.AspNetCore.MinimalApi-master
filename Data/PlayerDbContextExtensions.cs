namespace Dotnet.Samples.AspNetCore.MinimalApi;

public static class PlayerDbContextExtensions
{
    public static void Seed(this PlayerDbContext context)
    {
        // Guard against missing tables on first-run with a real RDBMS: try to query, if it fails create schema and retry.
        try
        {
            if (!context.Players.Any())
            {
                context.Players.AddRange(PlayerData.CreateStarting11());
                context.SaveChanges();
            }
        }
        catch (Exception)
        {
            // If the Players table (or other model tables) do not exist, EnsureCreated will create schema for the model when migrations are not used.
            try
            {
                context.Database.EnsureCreated();
            }
            catch
            {
                // ignored - if EnsureCreated also fails, don't throw from the sample seeding step
            }

            // Retry seeding once after attempting to create schema
            try
            {
                if (!context.Players.Any())
                {
                    context.Players.AddRange(PlayerData.CreateStarting11());

                    context.SaveChanges();
                }
            }
            catch
            {
                // swallow - sample app should not crash because seeding couldn't run; runtime endpoints will surface real errors.
            }
        }
    }
}
