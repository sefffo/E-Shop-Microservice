using Marten;
using Marten.Schema;

namespace Catalog.APi.Data;

public class CatalogInitialData : IInitialData
{
    public async Task Populate(IDocumentStore store, CancellationToken cancellation)
    {
        // to check if there is data in the database, and that's how we actually initiate a session to 
        var session = store.LightweightSession(); 
        // we neeed to check if there is seeding already done or not 
        //query is the way to check or read the data in Marten 
        if (await session.Query<Models.Product>().AnyAsync() )return; // if not exisit we gonna continue the seeding
        // upsert marten function to seed the data
        //TODO:adding the polly mechanism
        session.Store(PreConfiguredProductsData()); // it already checks the duplication 
        await session.SaveChangesAsync();
    }

    private static IEnumerable<Models.Product> PreConfiguredProductsData() => new List<Models.Product>()
    {
        new Models.Product()
        {
            Id = new Guid("5334c996-8457-4cf0-815c-ed2b77c4ff61"),
            Name = "IPhone X",
            Description = "This phone is the company's biggest change to its flagship smartphone in years.",
            ImageFile = "product-1.png",
            Price = 950.00M,
            Category = new List<string> { "Smart Phone" }
        },
        new Models.Product()
        {
            Id = new Guid("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914"),
            Name = "Samsung 10",
            Description = "High-performance flagship smartphone with a dynamic AMOLED display.",
            ImageFile = "product-2.png",
            Price = 840.00M,
            Category = new List<string> { "Smart Phone" }
        },
        new Models.Product()
        {
            Id = new Guid("4f136e9f-ff8c-4c1f-9a33-d12f689bdab8"),
            Name = "Huawei Plus",
            Description = "Sleek design with an advanced multi-lens camera system and long battery life.",
            ImageFile = "product-3.png",
            Price = 650.00M,
            Category = new List<string> { "White Appliances" }
        },
        new Models.Product()
        {
            Id = new Guid("6ec1297b-ec0a-4aa1-be25-6726e3b51a27"),
            Name = "Xiaomi Mi 9",
            Description = "Flagship specs at a budget-friendly price with fast wireless charging.",
            ImageFile = "product-4.png",
            Price = 470.00M,
            Category = new List<string> { "White Appliances" }
        },
        new Models.Product()
        {
            Id = new Guid("b786103d-c621-4f5a-b498-23452610f88c"),
            Name = "HTC U11+ Plus",
            Description = "Edge-to-edge display with squeezable frame controls and boom sound audio.",
            ImageFile = "product-5.png",
            Price = 380.00M,
            Category = new List<string> { "Smart Phone" }
        }
    };
}