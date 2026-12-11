CREATE TABLE Boats
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,

    BoatName NVARCHAR(150),
    Brand NVARCHAR(100),
    Model NVARCHAR(100),
    ProductionYear INT,

    EngineBrand NVARCHAR(100),
    EngineModel NVARCHAR(100),
    EngineSerialNumber NVARCHAR(100),

    ChassisNumber NVARCHAR(100),

    PurchaseDate DATE,

    Notes NVARCHAR(MAX),

    CreatedDate DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_Boats_Customers
        FOREIGN KEY(CustomerId)
        REFERENCES Customers(Id)
);
