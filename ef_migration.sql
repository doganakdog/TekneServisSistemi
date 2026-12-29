CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE TABLE `Customers` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `FullName` varchar(200) NOT NULL,
        `Phone` varchar(50) NULL,
        `Email` varchar(150) NULL,
        `TaxNumber` varchar(50) NULL,
        `Address` varchar(500) NULL,
        `CreatedAt` datetime(6) NOT NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE TABLE `Users` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `FullName` varchar(200) NOT NULL,
        `Email` varchar(150) NOT NULL,
        `PasswordHash` varchar(500) NOT NULL,
        `Role` varchar(50) NOT NULL,
        `IsActive` tinyint(1) NOT NULL,
        `CreatedAt` datetime(6) NOT NULL,
        PRIMARY KEY (`Id`)
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE TABLE `Boats` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `CustomerId` int NOT NULL,
        `Name` varchar(150) NOT NULL,
        `HullNumber` varchar(100) NULL,
        `Model` varchar(150) NULL,
        `Year` int NULL,
        `LengthMeters` decimal(6,2) NULL,
        `MarinaLocation` varchar(200) NULL,
        `CreatedAt` datetime(6) NOT NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_Boats_Customers_CustomerId` FOREIGN KEY (`CustomerId`) REFERENCES `Customers` (`Id`) ON DELETE RESTRICT
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE TABLE `ServiceTickets` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `BoatId` int NOT NULL,
        `Title` varchar(200) NOT NULL,
        `Description` varchar(2000) NULL,
        `Status` varchar(50) NOT NULL,
        `CreatedAt` datetime NOT NULL,
        `CompletedAt` datetime NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_ServiceTickets_Boats_BoatId` FOREIGN KEY (`BoatId`) REFERENCES `Boats` (`Id`) ON DELETE RESTRICT
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE TABLE `ServiceItems` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `ServiceTicketId` int NOT NULL,
        `Description` varchar(300) NOT NULL,
        `Quantity` decimal(10,2) NOT NULL,
        `UnitPrice` decimal(18,2) NOT NULL,
        `Amount` decimal(18,2) NOT NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_ServiceItems_ServiceTickets_ServiceTicketId` FOREIGN KEY (`ServiceTicketId`) REFERENCES `ServiceTickets` (`Id`) ON DELETE CASCADE
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE INDEX `IX_Boats_CustomerId` ON `Boats` (`CustomerId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE INDEX `IX_ServiceItems_ServiceTicketId` ON `ServiceItems` (`ServiceTicketId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE INDEX `IX_ServiceTickets_BoatId` ON `ServiceTickets` (`BoatId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    CREATE UNIQUE INDEX `IX_Users_Email` ON `Users` (`Email`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261216113748_InitialCreate')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261216113748_InitialCreate', '10.0.16');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `AuthorizedPersonName` varchar(120) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `Currency` varchar(8) NOT NULL DEFAULT '';
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `InvoiceNumber` varchar(64) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `InvoicedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `IsInvoiced` tinyint(1) NOT NULL DEFAULT FALSE;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `LaborAmount` decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `PartsAmount` decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `RecipientEmail` varchar(160) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `RecipientPhone` varchar(40) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `SignaturePath` varchar(255) NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `TechnicianId` int NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `TicketNumber` varchar(32) NOT NULL DEFAULT '';
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `TotalAmount` decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD `UpdatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    CREATE TABLE `ServiceDispatches` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `ServiceTicketId` int NOT NULL,
        `Channel` varchar(20) NOT NULL,
        `Recipient` varchar(160) NOT NULL,
        `Status` varchar(24) NOT NULL,
        `SentAt` datetime NOT NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_ServiceDispatches_ServiceTickets_ServiceTicketId` FOREIGN KEY (`ServiceTicketId`) REFERENCES `ServiceTickets` (`Id`) ON DELETE CASCADE
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    CREATE TABLE `ServicePhotos` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `ServiceTicketId` int NOT NULL,
        `Stage` varchar(24) NOT NULL,
        `FilePath` varchar(255) NOT NULL,
        `Caption` varchar(255) NULL,
        `UploadedAt` datetime NOT NULL,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_ServicePhotos_ServiceTickets_ServiceTicketId` FOREIGN KEY (`ServiceTicketId`) REFERENCES `ServiceTickets` (`Id`) ON DELETE CASCADE
    );
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    CREATE INDEX `IX_ServiceTickets_BoatId_CreatedAt` ON `ServiceTickets` (`BoatId`, `CreatedAt`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    CREATE INDEX `IX_ServiceTickets_Status_CreatedAt` ON `ServiceTickets` (`Status`, `CreatedAt`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    CREATE INDEX `IX_ServiceTickets_TechnicianId` ON `ServiceTickets` (`TechnicianId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN

                    UPDATE ServiceTickets
                    SET TicketNumber = CONCAT('SRV-2026-', LPAD(Id, 4, '0'))
                    WHERE TicketNumber IS NULL OR TicketNumber = '';
                
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    CREATE UNIQUE INDEX `IX_ServiceTickets_TicketNumber` ON `ServiceTickets` (`TicketNumber`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    CREATE INDEX `IX_ServiceDispatches_ServiceTicketId_SentAt` ON `ServiceDispatches` (`ServiceTicketId`, `SentAt`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    CREATE INDEX `IX_ServicePhotos_ServiceTicketId` ON `ServicePhotos` (`ServiceTicketId`);
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    ALTER TABLE `ServiceTickets` ADD CONSTRAINT `FK_ServiceTickets_Users_TechnicianId` FOREIGN KEY (`TechnicianId`) REFERENCES `Users` (`Id`) ON DELETE SET NULL;
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261222072605_AddServiceTicketFieldMediaAndDispatch')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261222072605_AddServiceTicketFieldMediaAndDispatch', '10.0.16');
END;

IF NOT EXISTS(SELECT * FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261228095619_MakeInvoicedAtNullable')
BEGIN
    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261228095619_MakeInvoicedAtNullable', '10.0.16');
END;

COMMIT;

