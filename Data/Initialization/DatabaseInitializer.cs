using Data.Context;
using Data.Import;

namespace Data.Initialization;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using var context = new FootballTransferDbContext();
        var importer = new FootballTransferCsvImporter(
            context,
            Path.Combine(AppContext.BaseDirectory, "SourceData"));

        if (context.Countries.Any() || context.Players.Any())
        {
            return;
        }

        using var transaction = context.Database.BeginTransaction();
        try
        {
            importer.Import();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
