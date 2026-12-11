CREATE TABLE WarrantyRecords
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    BoatId INT NOT NULL,

    WarrantyStartDate DATE,

    WarrantyEndDate DATE,

    WarrantyProvider NVARCHAR(200),

    Notes NVARCHAR(MAX),

    CONSTRAINT FK_WarrantyRecords_Boats
        FOREIGN KEY(BoatId)
        REFERENCES Boats(Id)
);
