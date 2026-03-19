using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Store.Domain.Contracts;
using Store.Domain.Entities.Identitys;
using Store.Domain.Entities.Orders;
using Store.Domain.Entities.Products;
using Store.Persistence.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.Persistence
{
    public class DbIntilizer(
        StoreDbContext context,
        IdentityStoreDbContext IdentityContext,
        RoleManager<IdentityRole> roleManager,
        UserManager<AppUser> userManager
        ) : IDbIntilizer
    {
        public async Task DbIntilizeAsync()
        {
            if (context.Database.GetPendingMigrationsAsync().GetAwaiter().GetResult().Any()) 
            {
                await context.Database.MigrateAsync();
            }

            
            if (!context.ProductBrands.Any())
            {
                //C:\Users\muhan\source\repos\Store\Store.Persistence\Data\DataSeeding\brands.json
                var BrandData = await File.ReadAllTextAsync(@"..\Store.Persistence\Data\DataSeeding\brands.json");
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(BrandData);
                if (brands is not null && brands.Count > 0)
                {
                    await context.ProductBrands.AddRangeAsync(brands);
                }

            }
            if (!context.ProductTypes.Any())
            {
                //C:\Users\muhan\source\repos\Store\Store.Persistence\Data\products.json
                var TypeData = await File.ReadAllTextAsync(@"..\Store.Persistence\Data\DataSeeding\types.json");
                var types = JsonSerializer.Deserialize<List<ProductType>>(TypeData);
                if (types is not null && types.Count > 0)
                {
                    await context.ProductTypes.AddRangeAsync(types);
                }

            }
            if (!context.Products.Any())
            {
                //C:\Users\muhan\source\repos\Store\Infurstructure\Store.Persistence\Data\DataSeeding\products.json
                var ProductData = await File.ReadAllTextAsync(@"..\Store.Persistence\Data\DataSeeding\products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(ProductData);
                if (products is not null && products.Count() > 0)
                {
                    await context.Products.AddRangeAsync(products);
                }

            }
            if (!context.DeliveryMethods.Any())
            {
                //C:\Users\muhan\source\repos\Store\Infurstructure\Store.Persistence\Data\DataSeeding\products.json
                var DeliveryData = await File.ReadAllTextAsync(@"..\Store.Persistence\Data\DataSeeding\delivery.json");
                var deliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(DeliveryData);
                if (deliveryMethods is not null && deliveryMethods.Count() > 0)
                {
                    await context.DeliveryMethods.AddRangeAsync(deliveryMethods);
                }

            }
            await context.SaveChangesAsync();
        }

        public async Task IdentityDbIntilizeAsync() 
        {
            if (IdentityContext.Database.GetPendingMigrationsAsync().GetAwaiter().GetResult().Any())
            {
               await IdentityContext.Database.MigrateAsync();
            }


            if (!IdentityContext.Roles.Any())
            {
               await roleManager.CreateAsync(new IdentityRole { Name = "SuperAdmin" });
               await roleManager.CreateAsync(new IdentityRole { Name = "Admin" });
            }

            if (!IdentityContext.Users.Any())
            {
                

                var admin = new AppUser()
                {
                    UserName = "Admin",
                    DisplayName = "Admin",                    
                    Email = "Admin@gmail.com",
                    PhoneNumber ="01098345477"
                };

                var SuperAdmin = new AppUser()
                {
                    UserName = "SuperAdmin",
                    DisplayName = "SuperAdmin",   
                    Email = "SuperAdmin@gmail.com",
                    PhoneNumber = "01098345477"
                };

                await userManager.CreateAsync(admin, "P@ssW0rd");
                await userManager.CreateAsync(SuperAdmin, "P@assW0rd");

                await userManager.AddToRoleAsync(admin, "Admin");
                await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");
            }
        }
    }
}
