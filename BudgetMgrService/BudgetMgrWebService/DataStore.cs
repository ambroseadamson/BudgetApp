using BudgetMgrServiceLib.Models;
using Microsoft.EntityFrameworkCore;

public class DataStore : DbContext
{


    public DataStore(DbContextOptions<DataStore> options) : base(options)
    {
    }

    //  CREATE TABLE [Transaction] (
    //    [Id] int IDENTITY(1,1) NOT NULL,
    //    [DateStamp] datetime NOT NULL, 
    //    [TransType] nvarchar (255) NOT NULL,
    //    [Description] nvarchar (255) NOT NULL,
    //    [Amount] decimal (6, 2) NOT NULL,
    //    CONSTRAINT PRIMARY KEY pk_Transaction ([Id])
    //  );
    public DbSet<Transaction> Transaction { get; set; }

    //  CREATE TABLE [CreditTypeReference] (
    //    [Id] int IDENTITY(1,1) NOT NULL,
    //    [CreditTransTypeFK] int NOT NULL,
    //    CONSTRAINT PRIMARY KEY pk_CreditTypeReference ([Id])
    //    CONSTRAINT fk_CreditTransType FOREIGN KEY([CreditTransTypeFK]) REFERENCES dbo.TransType([Id])
    //  );
    public DbSet<CreditTypeReference> CreditTypeReference { set; get; }

    //  CREATE TABLE[dbo].[DebitTypeReference] (
    //    [Id] int IDENTITY(1,1) NOT NULL,
    //    [DebitTransTypeFK] int NOT NULL,
    //    CONSTRAINT PRIMARY KEY pk_DebitTypeReference ([Id])
    //    CONSTRAINT fk_DebitTransType FOREIGN KEY([DebitTransTypeFK]) REFERENCES dbo.TransType([Id])
    //  );
    public DbSet<DebitTypeReference> DebitTypeReference { set; get; }

    //    CREATE TABLE[dbo].[TransName] (
    //      [Id] int IDENTITY(1,1) NOT NULL,
    //      [Name] nvarchar(255) NOT NULL,
    //      CONSTRAINT PRIMARY KEY pk_TransName ([Id])
    //    );
    public DbSet<TransName> TransName { set; get; }

    //    CREATE TABLE[dbo].[TransType] (
    //      [Id] INT IDENTITY(1,1) NOT NULL,
    //      [Type] nvarchar (255) NOT NULL,
    //      CONSTRAINT PRIMARY KEY pk_TransType ([Id])
    //    );
    public DbSet<TransType> TransType { set; get; }

    //    CREATE TABLE[dbo].[TransGroupType] (
    //      [Id] INT IDENTITY(1,1) NOT NULL,
    //      [Type] nvarchar(255) NOT NULL,
    //      CONSTRAINT PRIMARY KEY pk_TransGroupType ([Id])
    //    );
    public DbSet<TransGroupType> TransGroupType { set; get; }

    //  CREATE TABLE[dbo].[TransGroupReference] (
    //    [Id] INT IDENTITY(1,1) NOT NULL,
    //    [GroupName] nvarchar(255) NOT NULL,
    //    TransGroupRefTypeFK INT NOT NULL,
    //    CONSTRAINT PRIMARY KEY pk_TransGroupReference ([Id])
    //    CONSTRAINT fk_GroupType FOREIGN KEY(TransGroupRefTypeFK) REFERENCES dbo.TransGroupType(Id)
    //  );
    public DbSet<TransGroupReference> TransGroupReference { set; get; }

    //  CREATE TABLE[dbo].[TransNameReference] (
    //    [Id] INT IDENTITY(1,1) NOT NULL,
    //    TransNameRefGroupTypeFK INT NOT NULL,
    //    TransNameRefTransNameFK INT NOT NULL,
    //    CONSTRAINT PRIMARY KEY pk_TransNameReference ([Id])
    //    CONSTRAINT fk_TransGroup FOREIGN KEY(TransNameRefGroupTypeFK) REFERENCES dbo.TransGroupType(Id),
    //    CONSTRAINT fk_TransName FOREIGN KEY(TransNameRefTransNameFK) REFERENCES dbo.TransName(Id)
    //  );
    public DbSet<TransNameReference> TransNameReference { set; get; }
}
