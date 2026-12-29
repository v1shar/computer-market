using computer_market.Domain;
using computer_market.Infrastructure;

namespace computer_market;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        var databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "components.db");
        var repo = new SqliteCompRepo(databasePath);
        repo.Initialize();
        repo.SeedDemoCatalog(DemoCatalog.Create());
        var catalog = repo.GetAll();
        Application.Run(new Form1(catalog));
    }    
}