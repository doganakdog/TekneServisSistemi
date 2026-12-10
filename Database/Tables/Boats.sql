CREATE TABLE Boats
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    CustomerId INT NOT NULL,

    BoatName NVARCHAR(150) NOT NULL,

    Brand NVARCHAR(100),

    Model NVARCHAR(100),

    SerialNumber NVARCHAR(100),

    ProductionYear INT,

    WarrantyStartDate DATE,

    WarrantyEndDate DATE,

    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Boats_Customers
        FOREIGN KEY (CustomerId)
        REFERENCES Customers(Id)
);
