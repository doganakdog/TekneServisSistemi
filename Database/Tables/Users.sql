CREATE TABLE Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    FullName NVARCHAR(150),
    Username NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(500),

    Email NVARCHAR(150),
    Phone NVARCHAR(50),

    Role NVARCHAR(50),

    CreatedDate DATETIME2 DEFAULT GETDATE(),

    IsActive BIT DEFAULT 1
);
