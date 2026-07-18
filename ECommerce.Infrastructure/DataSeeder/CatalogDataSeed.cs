using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.Orders;
using ECommerce.Domin.Entities.Products;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.DataSeeder
{
    public class CatalogDataSeed(AppDbContext dbContext ) : IDataSeeder
    {
        //Conection Database :
       


        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                // 1 اشوف في Migration Or Not // Check :
                // 2 roote Path .. App context 
                //3 SeedData 
                //4 Save Changes 

            var PindingMigration = await dbContext.Database.GetPendingMigrationsAsync();

            if (PindingMigration.Any())
        
              await dbContext.Database.MigrateAsync(); // == Update data base



            var rootPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");


            await SeedDataIfEmptyAsync<ProductBrand, int>(rootPath, "brands.json", ct);

            await SeedDataIfEmptyAsync<ProductType, int>(rootPath, "types.json", ct);

            await SeedDataIfEmptyAsync<Product, int>(rootPath, "products.json", ct);

            await SeedDataIfEmptyAsync<DelivaryMethod, int>(rootPath, "delivery.json", ct);

            var result = await dbContext.SaveChangesAsync(ct);


            if (result > 0)
            {
                    Console.WriteLine("Data Seeded Successfully");
            }
            else
                    Console.WriteLine("Failed To Seed Data");
            }


            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); 
            }

        }

        //Method To Read Data From json :
        private async Task SeedDataIfEmptyAsync<T ,Tkey>(string rootPath , string fileName , CancellationToken ct ) where T : BaseEntite<Tkey> // Products Only 
        {
            if ( await dbContext.Set<T>().AnyAsync())
            { // في حاله اني عندي داتا 
                return;
            }

            // لو معنديش داتا :

            var filePath = Path.Combine(rootPath , fileName);

            if (!File.Exists(filePath))
            {
                return; //  لو ملقاش الفيل اخرج ومتكملش 
            }
            //  لقيت الداتا :
            using var fileStream = File.OpenRead(filePath);
            // الداتا بيز مش هتعرف تقرا ال json  لازم نحولها ل text 
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream);

            if (items?.Any() ?? false)
                dbContext.Set<T>().AddRange(items);
            // لو فاضي رجع False 
            // لو في داتا حطها في الTable AddRange 

        }


    }
}
