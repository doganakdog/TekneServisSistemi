CREATE TABLE WarrantyClaims
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    BoatId INT NOT NULL,

    ClaimDate DATETIME NOT NULL,

    Description NVARCHAR(MAX) NOT NULL,

    Result NVARCHAR(MAX) NULL,

    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',

    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_WarrantyClaims_Boats
        FOREIGN KEY(BoatId)
        REFERENCES Boats(Id)
);
