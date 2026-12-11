CREATE TABLE Signatures
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    WorkOrderId INT NOT NULL,

    SignatureImage NVARCHAR(500),

    SignedBy NVARCHAR(150),

    SignedDate DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_Signatures_WorkOrders
        FOREIGN KEY(WorkOrderId)
        REFERENCES WorkOrders(Id)
);
