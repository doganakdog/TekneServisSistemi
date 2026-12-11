CREATE TABLE PDFReports
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    WorkOrderId INT NOT NULL,

    ReportPath NVARCHAR(1000),

    CreatedDate DATETIME2 DEFAULT GETDATE(),

    CONSTRAINT FK_PDFReports_WorkOrders
        FOREIGN KEY(WorkOrderId)
        REFERENCES WorkOrders(Id)
);
