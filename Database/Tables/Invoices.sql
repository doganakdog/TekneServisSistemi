CREATE TABLE Invoices
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    ServiceRecordId INT NOT NULL,

    InvoiceNumber NVARCHAR(50) NOT NULL,

    InvoiceDate DATE NOT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    VatRate DECIMAL(5,2) NOT NULL DEFAULT 20,

    VatAmount DECIMAL(18,2) NOT NULL,

    TotalAmount DECIMAL(18,2) NOT NULL,

    Notes NVARCHAR(500) NULL,

    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Invoices_ServiceRecords
        FOREIGN KEY(ServiceRecordId)
        REFERENCES ServiceRecords(Id)
);
