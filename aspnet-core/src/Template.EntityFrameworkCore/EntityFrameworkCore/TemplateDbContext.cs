using App.IdentityServer4vNext;
using App.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Template.Authorization.Roles;
using Template.Authorization.Users;
using Template.CompanyData;
using Template.MultiTenancy;
using Template.Organizations;
using Template.Storage;


namespace Template.EntityFrameworkCore
{
    public class TemplateDbContext : AppZeroDbContext<Tenant, Role, User, TemplateDbContext>, IAppPersistedGrantDbContext
    {
        public virtual DbSet<OrganizationUnitExtended> OrganizationUnitsExtended { get; set; }
        public virtual DbSet<BinaryObject> BinaryObjects { get; set; }
        public virtual DbSet<PersistedGrantEntity> PersistedGrants { get; set; }
        public virtual DbSet<RecentPassword> RecentPasswords { get; set; }
        public virtual DbSet<DataCategory> DataCategories { get; set; }
        public virtual DbSet<DataUnit> DataUnits { get; set; }
        public virtual DbSet<DataSource> DataSources { get; set; }
        public virtual DbSet<DataField> DataFields { get; set; }
        public virtual DbSet<DataFinancialYear> DataFinancialYears { get; set; }
        public virtual DbSet<DataFieldRecord> DataFieldRecords { get; set; }

        public TemplateDbContext(DbContextOptions<TemplateDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<BinaryObject>(b =>
            {
                b.HasIndex(e => new { e.TenantId });
            });

            modelBuilder.ConfigurePersistedGrantEntity();
            modelBuilder.ChangeAppTablePrefix<Tenant, Role, User>("");

            modelBuilder.Entity<DataCategory>()
            .HasMany(s => s.DataFields)
            .WithOne(a => a.Category)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DataUnit>()
                .HasMany(a => a.DataFields)
                .WithOne(a => a.Unit)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DataSource>()
            .HasMany(s => s.DataFields)
            .WithOne(a => a.Source)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DataField>()
                .HasMany(a => a.DataFieldRecords)
                .WithOne(a => a.Field)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DataFinancialYear>()
                .HasMany(a => a.DataFieldRecords)
                .WithOne(a => a.FinancialYear)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
