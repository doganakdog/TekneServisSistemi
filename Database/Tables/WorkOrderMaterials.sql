CREATE TABLE WorkOrderMaterials
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    WorkOrderId INT NOT NULL,

    MaterialName NVARCHAR(200),

    Quantity DECIMAL(18,2),

    UnitPrice DECIMAL(18,2),

    TotalPrice AS Quantity * UnitPrice,

    CONSTRAINT FK_WorkOrderMaterials_WorkOrders
        FOREIGN KEY(WorkOrderId)
        REFERENCES WorkOrders(Id)
);
