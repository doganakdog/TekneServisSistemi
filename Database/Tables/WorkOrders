CREATE TABLE WorkOrders
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    WorkOrderNo NVARCHAR(50) UNIQUE,

    CustomerId INT NOT NULL,
    BoatId INT NOT NULL,

    AssignedTechnicianId INT NULL,

    ServiceDate DATETIME2 NOT NULL,

    ProblemDescription NVARCHAR(MAX),

    WorkPerformed NVARCHAR(MAX),

    CustomerRequest NVARCHAR(MAX),

    Status NVARCHAR(50),

    EstimatedCost DECIMAL(18,2),

    ApprovedCost DECIMAL(18,2),

    CreatedBy INT,

    CreatedDate DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_WorkOrders_Customers
        FOREIGN KEY(CustomerId)
        REFERENCES Customers(Id),

    CONSTRAINT FK_WorkOrders_Boats
        FOREIGN KEY(BoatId)
        REFERENCES Boats(Id),

    CONSTRAINT FK_WorkOrders_Users
        FOREIGN KEY(AssignedTechnicianId)
        REFERENCES Users(Id)
);
