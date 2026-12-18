DROP TABLE IF EXISTS dbo.TransNameReference;
DROP TABLE IF EXISTS dbo.CreditTypeReference;
DROP TABLE IF EXISTS dbo.DebitTypeReference;
DROP TABLE IF EXISTS dbo.TransGroupReference;

DROP TABLE IF EXISTS dbo.TransName;
DROP TABLE IF EXISTS dbo.TransType;
DROP TABLE IF EXISTS dbo.TransGroupType;

DROP TABLE IF EXISTS dbo.[Transaction];

CREATE TABLE[dbo].[Transaction] (
	[Id] INT IDENTITY(1,1) NOT NULL,
	[DateStamp] DATETIME NOT NULL, 
	[TransType] VARCHAR (255) NOT NULL,
	[Description] VARCHAR (255) NOT NULL,
	[Amount] DECIMAL (18, 2) NOT NULL,
	PRIMARY KEY CLUSTERED([Id] ASC)
);

CREATE TABLE[dbo].[TransName] (
	[Id] INT IDENTITY(1,1) PRIMARY KEY,
	[Name] VARCHAR(255) NOT NULL,
);

CREATE TABLE[dbo].[TransType] (
	[Id] INT IDENTITY(1,1) NOT NULL,
	[Type] VARCHAR (255) NOT NULL,
	PRIMARY KEY CLUSTERED([Id] ASC)
);

CREATE TABLE[dbo].[TransGroupType] (
	[Id] INT IDENTITY(1,1) PRIMARY KEY,
	[Type] VARCHAR(255) NOT NULL,
);

CREATE TABLE[dbo].[TransGroupReference] (
	[Id] INT IDENTITY(1,1) PRIMARY KEY,
	[GroupName] VARCHAR(255) NOT NULL,
	TransGroupRefTypeFK INT NOT NULL,
	CONSTRAINT fk_GroupType FOREIGN KEY(TransGroupRefTypeFK) REFERENCES dbo.TransGroupType(Id)
);

CREATE TABLE[dbo].[TransNameReference] (
	[Id] INT IDENTITY(1,1) PRIMARY KEY,
	TransNameRefGroupTypeFK INT NOT NULL,
	TransNameRefTransNameFK INT NOT NULL,
	CONSTRAINT fk_TransGroup FOREIGN KEY(TransNameRefGroupTypeFK) REFERENCES dbo.TransGroupType(Id),
	CONSTRAINT fk_TransName FOREIGN KEY(TransNameRefTransNameFK) REFERENCES dbo.TransName(Id)
);

CREATE TABLE[dbo].[CreditTypeReference] (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	CreditTransTypeFK INT NOT NULL,
	CONSTRAINT fk_CreditTransType FOREIGN KEY(CreditTransTypeFK) REFERENCES dbo.TransType(Id)
);

CREATE TABLE[dbo].[DebitTypeReference] (
	[Id] INT IDENTITY(1,1) PRIMARY KEY,
	DebitTransTypeFK INT NOT NULL,
	CONSTRAINT fk_DebitTransType FOREIGN KEY(DebitTransTypeFK) REFERENCES dbo.TransType(Id)
);

