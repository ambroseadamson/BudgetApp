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

        //  CREATE TABLE [Transaction] (
        //    [Id] bigint IDENTITY(1,1) NOT NULL,
        //    [DateStamp] datetime NOT NULL, 
        //    [TransType] nvarchar (max) NOT NULL,
        //    [Description] nvarchar (max) NOT NULL,
        //    [Amount] decimal (6, 2) NOT NULL,
        //    CONSTRAINT PRIMARY KEY pk_Transaction ([Id])
        //  );
        public DbSet<Transaction> Transaction { get; set; }

        //  CREATE TABLE [CreditTypeReference] (
        //    [Id] bigint IDENTITY(1,1) NOT NULL,
        //    [TransTypeId] bigint NOT NULL,
        //    CONSTRAINT PRIMARY KEY pk_CreditTypeReference ([Id])
        //    CONSTRAINT fk_CreditTransType FOREIGN KEY([TransTypeId]) REFERENCES dbo.TransType([Id])
        //  );
        public DbSet<CreditTypeReference> CreditTypeReference { set; get; }

        //  CREATE TABLE[dbo].[DebitTypeReference] (
        //    [Id] bigint IDENTITY(1,1) NOT NULL,
        //    [TransTypeId] bigint NOT NULL,
        //    CONSTRAINT PRIMARY KEY pk_DebitTypeReference ([Id])
        //    CONSTRAINT fk_DebitTransType FOREIGN KEY([TransTypeId]) REFERENCES dbo.TransType([Id])
        //  );
        public DbSet<DebitTypeReference> DebitTypeReference { set; get; }

        //    CREATE TABLE[dbo].[TransName] (
        //      [Id] bigint IDENTITY(1,1) NOT NULL,
        //      [Name] nvarchar(max) NOT NULL,
        //      CONSTRAINT PRIMARY KEY pk_TransName ([Id])
        //    );
        public DbSet<TransName> TransName { set; get; }

        //    CREATE TABLE[dbo].[TransType] (
        //      [Id] bigint IDENTITY(1,1) NOT NULL,
        //      [Type] nvarchar(max) NOT NULL,
        //      CONSTRAINT PRIMARY KEY pk_TransType ([Id])
        //    );
        public DbSet<TransType> TransType { set; get; }

        //    CREATE TABLE[dbo].[TransGroupType] (
        //      [Id] bigint IDENTITY(1,1) NOT NULL,
        //      [Type] nvarchar(max) NOT NULL,
        //      CONSTRAINT PRIMARY KEY pk_TransGroupType ([Id])
        //    );
        public DbSet<TransGroupType> TransGroupType { set; get; }

        //  CREATE TABLE[dbo].[TransGroupReference] (
        //    [Id] bigint IDENTITY(1,1) NOT NULL,
        //    [GroupName] nvarchar(max) NOT NULL,
        //    TransGroupTypeId bigint NOT NULL,
        //    CONSTRAINT PRIMARY KEY pk_TransGroupReference ([Id])
        //    CONSTRAINT fk_GroupType FOREIGN KEY(TransGroupTypeId) REFERENCES dbo.TransGroupType(Id)
        //  );
        public DbSet<TransGroupReference> TransGroupReference { set; get; }

        //  CREATE TABLE[dbo].[TransNameReference] (
        //    [Id] bigint IDENTITY(1,1) NOT NULL,
        //    TransGroupTypeId bigint NOT NULL,
        //    TransNameId bigint NOT NULL,
        //    CONSTRAINT PRIMARY KEY pk_TransNameReference ([Id])
        //    CONSTRAINT fk_TransGroup FOREIGN KEY(TransGroupTypeId) REFERENCES dbo.TransGroupType(Id),
        //    CONSTRAINT fk_TransName FOREIGN KEY(TransNameId) REFERENCES dbo.TransName(Id)
        //  );
        public DbSet<TransNameReference> TransNameReference { set; get; }
    }
}
