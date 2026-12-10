CREATE TABLE ServiceRecords
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    BoatId INT NOT NULL,

    ServiceDate DATETIME NOT NULL,

    Description NVARCHAR(MAX),

    WorkPerformed NVARCHAR(MAX),

    TechnicianName NVARCHAR(150),

    EngineHour INT,

    NextMaintenanceHour INT,
    NextMaintenanceDate DATE,

    CustomerApproval BIT NOT NULL DEFAULT 0,

    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_ServiceRecords_Boats
        FOREIGN KEY (BoatId)
        REFERENCES Boats(Id)
);
