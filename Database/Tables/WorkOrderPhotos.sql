CREATE TABLE WorkOrderPhotos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    WorkOrderId INT NOT NULL,

    FileName NVARCHAR(255),

    FilePath NVARCHAR(1000),

    UploadedDate DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_WorkOrderPhotos_WorkOrders
        FOREIGN KEY(WorkOrderId)
        REFERENCES WorkOrders(Id)
);
