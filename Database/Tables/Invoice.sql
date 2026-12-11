CREATE TABLE Invoices
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    InvoiceNo NVARCHAR(100),

    WorkOrderId INT NOT NULL,

    InvoiceDate DATE,

    SubTotal DECIMAL(18,2),

    VatAmount DECIMAL(18,2),

    TotalAmount DECIMAL(18,2),

    Status NVARCHAR(50),

    CONSTRAINT FK_Invoices_WorkOrders
        FOREIGN KEY(WorkOrderId)
        REFERENCES WorkOrders(Id)
);
