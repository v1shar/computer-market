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
        Application.SetDefaultFont(new Font("Segoe UI", 10));

        var databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "components.db");
        var repo = new SqliteCompRepo(databasePath);
        repo.Initialize();
        var products = ProductCatalog.Create();
        foreach (var product in products)
            product.ImageBytes = ProductArtwork.LoadPhoto(product);
        repo.SeedDemoCatalog(
            products.Where(product => product.ImageBytes is not null),
            products.Where(product => product.ImageBytes is null).Select(product =>
                (product.Name, product.Category, ProductArtwork.Placeholder(product.Category))));
        Application.Run(new Main(repo));
    }    
}