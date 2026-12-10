CREATE TABLE ServiceRecords
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    BoatId INT NOT NULL,

    ServiceDate DATETIME NOT NULL,

    Description NVARCHAR(MAX) NULL,

    WorkPerformed NVARCHAR(MAX) NULL,

    TechnicianName NVARCHAR(200) NULL,

    EngineHour INT NULL,

    NextMaintenanceHour INT NULL,

    NextMaintenanceDate DATE NULL,

    CustomerApproval BIT NOT NULL DEFAULT 0,

    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_ServiceRecords_Boats
        FOREIGN KEY(BoatId)
        REFERENCES Boats(Id)
);
