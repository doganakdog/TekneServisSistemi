CREATE TABLE Customers
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerCode NVARCHAR(50) UNIQUE,
    CompanyName NVARCHAR(200),
    ContactPerson NVARCHAR(150),
    Phone NVARCHAR(50),
    Email NVARCHAR(150),
    TaxOffice NVARCHAR(150),
    TaxNumber NVARCHAR(50),
    Address NVARCHAR(500),

    CreatedDate DATETIME2 DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
