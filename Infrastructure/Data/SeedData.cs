using System.Text.Encodings.Web;
using System.Text.Json;
using Core.Entities;

namespace Infrastructure.Data;

public class SeedData
{
    public static void AddData(BakeryDbContext context)
    {
        var options = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        if (!context.Cities.Any())
        {
            var data = File.ReadAllText("../Infrastructure/Data/TestData/cities.json");
            var cities = JsonSerializer.Deserialize<List<City>>(data, options);
            if (cities is null) return;

            context.Cities.AddRange(cities);
            context.SaveChanges();
        }

        if (!context.PostalCodes.Any())
        {
            var data = File.ReadAllText("../Infrastructure/Data/TestData/postalCodes.json");
            var postalCodes = JsonSerializer.Deserialize<List<PostalCode>>(data, options);

            if (postalCodes is null) return;

            context.PostalCodes.AddRange(postalCodes);
            context.SaveChanges();
        }

        if (!context.Addresses.Any())
        {
            var data = File.ReadAllText("../Infrastructure/Data/TestData/addresses.json");
            var addresses = JsonSerializer.Deserialize<List<Address>>(data, options);

            if (addresses is null) return;

            context.Addresses.AddRange(addresses);
            context.SaveChanges();
        }

        if (!context.ContactPersons.Any())
        {
            var data = File.ReadAllText("../Infrastructure/Data/TestData/contactPersons.json");
            var contactPersons = JsonSerializer.Deserialize<List<ContactPerson>>(data, options);

            if (contactPersons is null) return;

            context.ContactPersons.AddRange(contactPersons);
            context.SaveChanges();
        }

        if (!context.Suppliers.Any())
        {
            var data = File.ReadAllText("../Infrastructure/Data/TestData/suppliers.json");
            var suppliers = JsonSerializer.Deserialize<List<Supplier>>(data, options);

            if (suppliers is null) return;

            context.Suppliers.AddRange(suppliers);
            context.SaveChanges();
        }

    }
}
