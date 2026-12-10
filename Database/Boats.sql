CREATE TABLE Boats
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    CustomerId INT NOT NULL,

    BoatName NVARCHAR(150) NOT NULL,
    Brand NVARCHAR(100) NULL,
    Model NVARCHAR(100) NULL,

    ProductionYear INT NULL,

    BoatSerialNumber NVARCHAR(100) NULL,

    EngineBrand NVARCHAR(100) NULL,
    EngineModel NVARCHAR(100) NULL,
    EngineSerialNumber NVARCHAR(100) NULL,

    PurchaseDate DATE NULL,

    WarrantyStartDate DATE NULL,
    WarrantyEndDate DATE NULL,

    Notes NVARCHAR(MAX) NULL,

    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Boats_Customers
        FOREIGN KEY(CustomerId)
        REFERENCES Customers(Id)
);
