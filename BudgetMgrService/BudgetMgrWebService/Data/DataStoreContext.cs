using BudgetMgrServiceLib.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetMgrWebService.Data
{
    public class DataStoreContext : DbContext
    {


        public DataStoreContext(DbContextOptions<DataStoreContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transaction>()
                .Property(transaction => transaction.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CreditTypeReference>()
                .HasOne(reference => reference.TransType)
                .WithMany()
                .HasForeignKey(reference => reference.TransTypeId);

            modelBuilder.Entity<DebitTypeReference>()
                .HasOne(reference => reference.TransType)
                .WithMany()
                .HasForeignKey(reference => reference.TransTypeId);

            modelBuilder.Entity<TransGroupReference>()
                .HasOne(reference => reference.TransGroupType)
                .WithMany()
                .HasForeignKey(reference => reference.TransGroupTypeId);

            modelBuilder.Entity<TransNameReference>()
                .HasOne(reference => reference.TransGroupType)
                .WithMany()
                .HasForeignKey(reference => reference.TransGroupTypeId);

            modelBuilder.Entity<TransNameReference>()
                .HasOne(reference => reference.TransName)
                .WithMany()
                .HasForeignKey(reference => reference.TransNameId);
        }

        public DbSet<Transaction> Transaction { get; set; }

        public DbSet<CreditTypeReference> CreditTypeReference { set; get; }

        public DbSet<DebitTypeReference> DebitTypeReference { set; get; }

        public DbSet<TransName> TransName { set; get; }
        public DbSet<TransType> TransType { set; get; }

        public DbSet<TransGroupType> TransGroupType { set; get; }

        public DbSet<TransGroupReference> TransGroupReference { set; get; }

        public DbSet<TransNameReference> TransNameReference { set; get; }
    }
}
