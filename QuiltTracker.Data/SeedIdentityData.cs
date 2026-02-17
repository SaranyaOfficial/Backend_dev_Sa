using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.User;
using QuiltTracker.Shared.Utilities;

namespace QuiltTracker.Data
{
    public static class SeedIdentityData
    {
        public static async Task SeedAsync(RoleManager<IdentityRole<int>> roleManager, UserManager<ApplicationIdentityUser> userManager, QTDBContext context)
        {
            //await SeedRoles(roleManager);
            await SeedLocations(context);
            await SeedUsers(userManager, context);
        }
        //private static async Task SeedRoles(RoleManager<IdentityRole<int>> roleManager)
        //{
        //    if (roleManager.Roles.Count() == 0)
        //    {
        //        await roleManager.CreateAsync(new IdentityRole<int>("Master Admin"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Warehouse User"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Customer Admin"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Customer Manager"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Customer User"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Consignment Admin"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Consignment Manager"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Consignment User"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Service Center Manager"));
        //        await roleManager.CreateAsync(new IdentityRole<int>("Service Center User"));
        //    }
        //}
        private static async Task SeedUsers(UserManager<ApplicationIdentityUser> userManager, QTDBContext context)
        {
            var serviceLocation = context.Locations.FirstOrDefault(l => l.Name == "QSALESServiceCenter" && l.LocationTypeId == 4);
            if (userManager.FindByEmailAsync("klynch@qsales.com").Result == null)
            {
                var user = new ApplicationIdentityUser()
                {
                    FirstName = "Kevin",
                    LastName = "Lynch",
                    Email = "klynch@qsales.com",
                    UserName = "klynch@qsales.com",
                    PhoneNumber = "",
                    UserProperties = new UserProperties() { FullName = "Kevin Lynch", RoleId = 1 }
                };

                IdentityResult result = userManager.CreateAsync(user, "KLynch@123").Result;
                if (result.Succeeded)
                {
                    var identityUser = userManager.FindByEmailAsync(user.Email);
                    await userManager.AddToRoleAsync(identityUser.Result, UserRole.MasterAdmin.ToString());
                    if (!await context.UserMappings.AnyAsync(u => u.UserId == identityUser.Id))
                    {
                        var userMapping = new UserMappings()
                        {
                            UserId = identityUser.Result.Id,
                            CustomerId = null,
                            LocationId = (serviceLocation != null) ? serviceLocation.Id : 0,
                            RegionId = 1
                        };
                        context.UserMappings.AddRange(userMapping);
                        await context.SaveChangesAsync();
                    }
                    // userManager.AddToRoleAsync(user, "User").Wait();
                }
            }
            if (userManager.FindByEmailAsync("robin.kumar@algoworks.com").Result == null)
            {
                var user = new ApplicationIdentityUser()
                {
                    FirstName = "Robin",
                    LastName = "Kumar",
                    Email = "robin.kumar@algoworks.com",
                    UserName = "robin.kumar@algoworks.com",
                    PhoneNumber = "",
                    UserProperties = new UserProperties() { FullName = "Robin Kumar", RoleId = 1 }
                };

                IdentityResult result = userManager.CreateAsync(user, "Robin@123").Result;

                if (result.Succeeded)
                {
                    var identityUser = userManager.FindByEmailAsync(user.Email);
                    await userManager.AddToRoleAsync(identityUser.Result, UserRole.MasterAdmin.ToString());
                    if (!await context.UserMappings.AnyAsync(u => u.UserId == identityUser.Id)) 
                    {
                        var userMapping = new UserMappings()
                        {
                            UserId = identityUser.Result.Id,
                            CustomerId = null,
                            LocationId = (serviceLocation != null) ? serviceLocation.Id : 0,
                            RegionId = 1
                        };
                        context.UserMappings.AddRange(userMapping);
                        await context.SaveChangesAsync();
                    }
                    // userManager.AddToRoleAsync(user, "User").Wait();
                }
            }
        }

        private static async Task SeedLocations(QTDBContext context)
        {
            if (!await context.Locations.AnyAsync(c => c.Name == "QSALESServiceCenter" && c.LocationTypeId == 4))
            {
                var loc = new Location()
                {
                    Name = "QSALESServiceCenter",
                    LocationTypeId = 4,
                    Address = "",
                    City = "",
                    Zip = "",
                    RegionId = 1
                };

                context.Locations.AddRange(loc);
                await context.SaveChangesAsync();
            }
            if (!await context.Locations.AnyAsync(c => c.Name == "QSVIETServiceCenter" && c.LocationTypeId == 4))
            {
                var loc = new Location()
                {
                    Name = "QSVIETServiceCenter",
                    LocationTypeId = 4,
                    Address = "",
                    City = "",
                    Zip = "",
                    RegionId = 2
                };

                context.Locations.AddRange(loc);
                await context.SaveChangesAsync();
            }
            if (!await context.Locations.AnyAsync(c => c.Name == "QSINDIAServiceCenter" && c.LocationTypeId == 4))
            {
                var loc = new Location()
                {
                    Name = "QSINDIAServiceCenter",
                    LocationTypeId = 4,
                    Address = "",
                    City = "",
                    Zip = "",
                    RegionId = 3
                };

                context.Locations.AddRange(loc);
                await context.SaveChangesAsync();
            }
            if (!await context.Locations.AnyAsync(c => c.Name == "QSBELGMServiceCenter" && c.LocationTypeId == 4))
            {
                var loc = new Location()
                {
                    Name = "QSBELGMServiceCenter",
                    LocationTypeId = 4,
                    Address = "",
                    City = "",
                    Zip = "",
                    RegionId = 4
                };

                context.Locations.AddRange(loc);
                await context.SaveChangesAsync();
            }
        }
    }

    //public static class SeedQuiltInventoryData
    //{
    //    public static async Task SeedAsync(QTDBContext context)
    //    {
    //        await SeedDefinition(context);
    //        await SeedSize(context);
    //        await SeedConstruction(context);
    //    }

    //    private static async Task SeedDefinition(QTDBContext context)
    //    {
    //        if (!context.QuiltDefinition.Any())
    //        {
    //            Console.WriteLine("--> Seeding data now in QuiltDefinition table. <--");
    //            var quiltDefinitions = new List<QuiltDefinition>()
    //            {
    //                new QuiltDefinition() { Description = "Cargo", Type = "C", PartNumber = "6900", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Drum", Type = "D", PartNumber = "6900", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Foil", Type = "F", PartNumber = "6916", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Kit", Type = "K", PartNumber = "6900", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Pallet", Type = "P", PartNumber = "6900", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Pallet Q", Type = "Q", PartNumber = "6902", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Cover", Type = "S", PartNumber = "6902", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Tharma Pak", Type = "T", PartNumber = "6901", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Tote", Type = "O", PartNumber = "6900", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "ULD", Type = "U", PartNumber = "6902", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Cap & Wrap", Type = "W", PartNumber = "6900", MaxPallet = 30 },
    //                new QuiltDefinition() { Description = "Master Box", Type = "M", PartNumber = "0000", MaxPallet = 30 }
    //            };

    //            foreach (var quiltDefinition in quiltDefinitions)
    //            {
    //                quiltDefinition.isDeleted = false;
    //                quiltDefinition.Active = true;
    //            }

    //            context.QuiltDefinition.AddRange(quiltDefinitions);
    //            await context.SaveChangesAsync();
    //        }
    //        else
    //        {
    //            Console.WriteLine("--> Already have data in QuiltDefinition table. <--");
    //        }
    //    }

    //    private static async Task SeedSize(QTDBContext context)
    //    {
    //        if (!context.QuiltSize.Any())
    //        {
    //            Console.WriteLine("--> Seeding data now in QuiltSize table. <--");
    //            var quiltSizes = new List<QuiltSize>()
    //            {
    //                new QuiltSize() { Size = "2 tub", Type = "02" },
    //                new QuiltSize() { Size = "4 tub", Type = "05" },
    //                new QuiltSize() { Size = "15\" tall", Type = "15" },
    //                new QuiltSize() { Size = "24\" tall", Type = "24" },
    //                new QuiltSize() { Size = "26\" tall", Type = "26" },
    //                new QuiltSize() { Size = "36\" tall", Type = "36" },
    //                new QuiltSize() { Size = "50\" tall", Type = "50" },
    //                new QuiltSize() { Size = "54\" tall", Type = "54" },
    //                new QuiltSize() { Size = "60\" tall", Type = "60" },
    //                new QuiltSize() { Size = "64\" tall", Type = "64" },
    //                new QuiltSize() { Size = "72\" tall", Type = "72" }
    //            };

    //            foreach (var quiltSize in quiltSizes)
    //            {
    //                quiltSize.isDeleted = false;
    //                quiltSize.Active = true;
    //            }

    //            context.QuiltSize.AddRange(quiltSizes);
    //            await context.SaveChangesAsync();
    //        }
    //        else
    //        {
    //            Console.WriteLine("--> Already have data in QuiltSize table. <--");
    //        }
    //    }

    //    private static async Task SeedConstruction(QTDBContext context)
    //    {
    //        if (!context.QuiltConstruction.Any())
    //        {
    //            Console.WriteLine("--> Seeding data now in QuiltConstruction table. <--");
    //            var quiltConstructions = new List<QuiltConstruction>()
    //            {
    //                new QuiltConstruction() { Construction = "Standard", Type = "Q" },
    //                new QuiltConstruction() { Construction = "Breathable", Type = "B" },
    //                new QuiltConstruction() { Construction = "White Skin", Type = "W" },
    //                new QuiltConstruction() { Construction = "Grey Typar", Type = "G" },
    //                new QuiltConstruction() { Construction = "Reflective", Type = "R" },
    //                new QuiltConstruction() { Construction = "Perforated", Type = "A" },
    //                new QuiltConstruction() { Construction = "Ballistic 1680", Type = "P" },
    //                new QuiltConstruction() { Construction = "Kit versions of any product", Type = "K" },
    //                new QuiltConstruction() { Construction = "Master Box", Type = "B" }
    //            };

    //            foreach (var quiltConstruction in quiltConstructions)
    //            {
    //                quiltConstruction.isDeleted = false;
    //                quiltConstruction.Active = true;
    //            }

    //            context.QuiltConstruction.AddRange(quiltConstructions);
    //            await context.SaveChangesAsync();
    //        }
    //        else
    //        {
    //            Console.WriteLine("--> Already have data in QuiltConstruction table. <--");
    //        }
    //    }
    //}

    //public static class SeedStatesData
    //{
    //    public static async Task SeedAsync(QTDBContext context)
    //    {
    //        if (!context.States.Any())
    //        {
    //            Console.WriteLine("--> Seeding data now in States table. <--");

    //            var states = "Alabama,Alaska,Arizona,Arkansas,California,Colorado,Connecticut,Delaware,Florida,Georgia," +
    //                         "Hawaii,Idaho,Illinois,Indiana,Iowa,Kansas,Kentucky,Louisiana,Maine,Maryland," +
    //                         "Massachusetts,Michigan,Minnesota,Mississippi,Missouri,Montana,Nebraska,Nevada,New Hampshire,New Jersey," +
    //                         "New Mexico,New York,North Carolina,North Dakota,Ohio,Oklahoma,Oregon,Pennsylvania,Rhode Island,South Carolina," +
    //                         "South Dakota,Tennessee,Texas,Utah,Vermont,Virginia,Washington,West Virginia,Wisconsin,Wyoming";

    //            var statesList = states.Split(",");

    //            foreach (var state in statesList)
    //                context.States.Add(new State() { Name = state });

    //            await context.SaveChangesAsync();
    //        }
    //        else
    //        {
    //            Console.WriteLine("--> Already have data in States table. <--");
    //        }
    //    }
    //}

    //public static class SeedOrderData
    //{
    //    public static async Task SeedAsync(QTDBContext context)
    //    {
    //        await SeedOrderTypes(context);
    //        await SeedOrderStatus(context);
    //    }

    //    private static async Task SeedOrderTypes(QTDBContext context)
    //    {
    //        if (!context.OrderType.Any())
    //        {
    //            Console.WriteLine("--> Seeding data now in OrderType table. <--");
    //            var orderTypes = new List<OrderType>()
    //            {
    //                new OrderType() { Type = OrderType.Leased},
    //                new OrderType() { Type = OrderType.Purchased}
    //            };

    //            context.OrderType.AddRange(orderTypes);
    //            await context.SaveChangesAsync();
    //        }
    //        else
    //        {
    //            Console.WriteLine("--> Already have data in OrderType table. <--");
    //        }
    //    }

    //    private static async Task SeedOrderStatus(QTDBContext context)
    //    {
    //        if (!context.OrderStatus.Any())
    //        {
    //            Console.WriteLine("--> Seeding data now in OrderStatus table. <--");
    //            var orderStatuses = new List<OrderStatus>()
    //            {
    //                new OrderStatus() { Status = OrderStatus.Open },                    
    //                new OrderStatus() { Status = OrderStatus.PartiallyShipped },
    //                new OrderStatus() { Status = OrderStatus.Active},
    //                new OrderStatus() { Status = OrderStatus.Closed }
    //            };

    //            context.OrderStatus.AddRange(orderStatuses);
    //            await context.SaveChangesAsync();
    //        }
    //        else
    //        {
    //            Console.WriteLine("--> Already have data in OrderStatus table. <--");
    //        }
    //    }
    //}
}
