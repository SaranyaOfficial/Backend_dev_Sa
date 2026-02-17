
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Common;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.History;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Data.Model.Repair;
using QuiltTracker.Data.Model.Shipment;
using QuiltTracker.Data.Model.User;
using QuiltTracker.Shared.ViewModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;
using QuiltTracker.Shared.Dto.Reports;
namespace QuiltTracker.Data
{
    public class ApplicationIdentityUser : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool isDeleted { get; set; }
        public bool Active { get; set; } = true;
        public virtual List<RefreshToken> RefreshTokens { get; set; }
        public int? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual UserProperties UserProperties { get; set; }
        public virtual UserMappings UserMappings { get; set; }
    }
    public class QTDBContext : IdentityDbContext<ApplicationIdentityUser, IdentityRole<int>, int>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public QTDBContext(
            DbContextOptions<QTDBContext> options,
             IHttpContextAccessor httpContextAccessor
            ) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            //builder.Entity<Customer>()
            //  .HasIndex(u => u.CustomerNumber)
            //  .IsUnique();
            //builder.Entity<Order>()
            //  .HasIndex(o => o.OrderNumber)
            //  .IsUnique();
            builder.Entity<InventoryMappings>()
              .HasIndex(o => o.PartNumber)
              .IsUnique();
            builder.Entity<Location>()
              .Property(l => l.Longitude).HasPrecision(12, 9);
            builder.Entity<Location>()
              .Property(l => l.Latitude).HasPrecision(12, 9);
            builder.Entity<Location>()
              .Property(l => l.Address2).IsRequired(false);
            builder.Entity<Location>()
              .Property(l => l.Address3).IsRequired(false);
            builder.Entity<Location>()
              .Property(l => l.ShipToNum).IsRequired(false);
            builder.Entity<Order>()
               .Property(o => o.PONumber).IsRequired(false);
            builder.Entity<Order>()
               .Property(o => o.ShipToNum).IsRequired(false);
            builder.Entity<Order>()
                .HasMany<QuiltLocation>("QuiltLocations")
                .WithOne(t => t.Order)
                .HasForeignKey(m => m.OrderId)
                .OnDelete(DeleteBehavior.SetNull);

            //builder.Entity<LocationType>()
            //    .HasMany<ShipmentConfiguration>()
            //    .WithOne(t => t.ToLocationType)
            //    .HasForeignKey(m => m.ToLocationTypeId)
            //    .OnDelete(DeleteBehavior.SetNull);


            builder.Entity<QuiltRepairType>()
                .HasOne(qrt => qrt.Quilt)
                .WithMany() // if Quilt has ICollection<QuiltRepairType>, replace with .WithMany(q => q.QuiltRepairTypes)
                .HasForeignKey(qrt => qrt.QuiltId)
                .OnDelete(DeleteBehavior.Restrict);

            // QuiltRepairType → RepairType (many-to-one)
            builder.Entity<QuiltRepairType>()
                .HasOne(qrt => qrt.RepairType)
                .WithMany()
                .HasForeignKey(qrt => qrt.RepairTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // QuiltRepairTypeHistory → QuiltHistory
            builder.Entity<QuiltRepairTypeHistory>()
                .HasOne(qrth => qrth.QuiltHistory)
                .WithMany() // if QuiltHistory has ICollection<QuiltRepairTypeHistory>, update here
                .HasForeignKey(qrth => qrth.QuiltHistoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // QuiltRepairTypeHistory → RepairType
            builder.Entity<QuiltRepairTypeHistory>()
                .HasOne(qrth => qrth.RepairType)
                .WithMany()
                .HasForeignKey(qrth => qrth.RepairTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ⭐⭐⭐ ADD THIS BLOCK (VERY IMPORTANT)
            builder.Entity<ServiceCenterSummarySqlRow>(entity =>
            {
                entity.HasNoKey();
                entity.ToView(null); // prevents EF migration from creating table
            });

            builder.Entity<RepairSummaryWithQuiltsSqlRow>()
            .HasNoKey()
            .ToView(null);

            builder.SeedAsync();
        }
        /// <summary>
        /// Save Changes
        /// </summary>
        /// <param name="acceptAllChangesonSuccess"></param>
        /// <returns></returns>
        public override int SaveChanges(bool acceptAllChangesonSuccess)
        {
            SetProperties();
            return base.SaveChanges(acceptAllChangesonSuccess);
        }

        /// <summary>
        /// Save Changes Async
        /// </summary>
        /// <param name="acceptAllChangesOnSuccess"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            SetProperties();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        private void SetProperties()
        {
            var entries = ChangeTracker.Entries();
            for (int i = 0; i < entries.Count(); i++)
            {
                var entry = entries.ElementAt(i);
                UpdateBaseEntity(entry);
            }
        }

        private void UpdateBaseEntity(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
        {
            if (entry.Entity is BaseEntity entity)
            {
                var now = DateTime.UtcNow;
                var user = _httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (user == null)
                    user = Users.Any() ? Users.FirstOrDefault().Id.ToString() : "0";

                switch (entry.State)
                {
                    case EntityState.Modified:
                        entity.UpdatedDate = now;
                        entity.UpdatedBy = user;
                        break;
                    case EntityState.Added:
                        entity.CreatedBy = user;
                        entity.CreatedDate = now;
                        entity.UpdatedBy = user;
                        entity.UpdatedDate = now;
                        entity.isDeleted = false;
                        entity.Active = true;
                        break;
                }
            }
        }

        public DbSet<ApplicationIdentityUser> User { get; set; }
        public DbSet<UserProperties> UserProperties { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }
        public DbSet<QuiltDefinition> QuiltDefinition { get; set; }
        public DbSet<QuiltConstruction> QuiltConstruction { get; set; }
        public DbSet<QuiltSize> QuiltSize { get; set; }
        public DbSet<QuiltType> QuiltTypes { get; set; }
        public DbSet<QuiltStatus> QuiltStatuses { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<OrderType> OrderType { get; set; }
        public DbSet<OrderStatus> OrderStatus { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerGroup> CustomerGroups { get; set; }
        public DbSet<CustGroup> CustGroups { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderInfo> OrderInfo { get; set; }
        public DbSet<OrderInfoDetail> OrderInfoDetail { get; set; }
        public DbSet<OrderNickName> OrderNickName { get; set; }
        public DbSet<ThirdPartyBilling> ThirdPartyBillings { get; set; }
        public DbSet<FAQ> FAQ { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<DistributionList> DistributionList { get; set; }
        public DbSet<DistributionListMember> DistributionListMember { get; set; }
        public DbSet<EmailScenario> EmailScenarios { get; set; }
        public DbSet<Carrier> Carriers { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<LocationType> LocationTypes { get; set; }
        public DbSet<UserMappings> UserMappings { get; set; }
        public DbSet<Quilt> Quilts { get; set; }
        public DbSet<Pallet> Pallets { get; set; }
        public DbSet<ShipmentETA> ShipmentETAs { get; set; }
        public DbSet<QuiltMappings> QuiltMappings { get; set; }
        public DbSet<PalletMappings> PalletMappings { get; set; }
        public DbSet<ShipmentType> ShipmentTypes { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<MasterQuiltType> MasterQuiltTypes { get; set; }
        public DbSet<PalletStatus> PalletStatuses { get; set; }
        public DbSet<ReportType> ReportTypes { get; set; }
        public DbSet<QuiltLocation> QuiltLocations { get; set; }
        public DbSet<InventoryMappings> InventoryMappings { get; set; }
        public DbSet<QuiltSeries> QuiltSeries { get; set; }
        public DbSet<Document> Document { get; set; }
        public DbSet<QuiltSeriesDocumentMapping> QuiltSeriesDocumentMappings { get; set; }
        public DbSet<ShipmentDetail> ShipmentDetails { get; set; }
        public DbSet<QuiltMovementHistory> QuiltMovementHistories { get; set; }
        public DbSet<QuiltReceiveHistory> QuiltReceiveHistories { get; set; }
        public DbSet<HelpDocumentMapping> HelpDocumentMapping { get; set; }
        public DbSet<MovementType> MovementType { get; set; }
        public DbSet<CustomerInventoryHistory> CustomerInventoryHistory { get; set; }
        public DbSet<ReportRoles> ReportRoles { get; set; }
        public DbSet<UserFeedback> UserFeedback { get; set; }
        public DbSet<LogInHistory> LogInHistory { get; set; }
        public DbSet<ConsignedCustomer> ConsignedCustomer { get; set; }
        public DbSet<RoleConfiguration> RoleConfiguration { get; set; }
        public DbSet<InventoryStatusConfiguration> InventoryStatusConfiguration { get; set; }
        public DbSet<ShipmentConfiguration> ShipmentConfiguration { get; set; }
        public DbSet<ReceiveShipmentConfiguration> ReceiveShipmentConfiguration { get; set; }
        public DbSet<QuiltAction> QuiltAction { get; set; }
        public DbSet<QuiltHistory> QuiltHistory { get; set; }
        public DbSet<SaleOrderMappings> SaleOrderMappings { get; set; }
        public DbSet<LoginActivityDetail> LoginActivityDetail { get; set; }

        public DbSet<CustomerType> CustomerType { get; set; }
        public DbSet<LocationThreshold> LocationThreshold { get; set; }
        public DbSet<ReplenishedOrder> ReplenishedOrder { get; set; }
        public DbSet<Email> Email { get; set; }
        public DbSet<Browsers> Browsers { get; set; }
        public DbSet<IssueTypes> IssueTypes { get; set; }
        public DbSet<Severity> Severity { get; set; }
        public DbSet<JiraFeedback> JiraFeedback { get; set; }
        public DbSet<AppModes> AppMode { get; set; }
        public DbSet<MobilePlatforms> MobilePlatform { get; set; }
        public DbSet<CustomerGroupMappings> CustomerGroupMappings { get; set; }
        public DbSet<Continent> Continent { get; set; }
        public DbSet<CountryContinentMapping> CountryContinentMapping { get; set; }
        // Repair
        public DbSet<RepairType> RepairTypes { get; set; }
        public DbSet<QuiltRepairType> QuiltRepairTypes { get; set; }
        public DbSet<QuiltRepairTypeHistory> QuiltRepairTypeHistories { get; set; }
        public DbSet<RepairSummaryWithQuiltsSqlRow>RepairSummaryWithQuiltsSqlRows{ get; set; }
        public DbSet<PalletRepairType> PalletRepairTypes { get; set; }

        //new 
        public DbSet<ServiceCenterSummarySqlRow> ServiceCenterSummarySqlRows { get; set; }
    }
}
