CREATE TABLE ServicePhotos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    ServiceRecordId INT NOT NULL,

    FileName NVARCHAR(300) NOT NULL,

    FilePath NVARCHAR(500) NOT NULL,

    UploadDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_ServicePhotos_ServiceRecords
        FOREIGN KEY (ServiceRecordId)
        REFERENCES ServiceRecords(Id)
);
