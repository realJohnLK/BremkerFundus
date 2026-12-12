using BremkerFundus.Core.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace BremkerFundus.Web.Data
{
    public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Item> Items => Set<Item>();
        public DbSet<Person> People => Set<Person>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Item>(e =>
            {
                e.HasIndex(x => x.InventoryNumber).IsUnique();
                e.ToTable(t => t.HasCheckConstraint("CK_Item_Number", "length(InventoryNumber) = 6 AND InventoryNumber NOT GLOB '*[^0-9]*'"));
            });

            builder.Entity<Loan>(e =>
            {
                e.HasIndex(x => x.ItemId).IsUnique().HasFilter("ReturnedAtUtc IS NULL");
                e.HasIndex(x => x.RequestId).IsUnique();
                e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.IssuedById).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.ReturnedById).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
