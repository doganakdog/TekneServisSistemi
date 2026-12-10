# Veritabanı Tasarımı

## Amaç

Tekne Servis ve Faturalandırma Yönetim Sistemi için temel veritabanı yapısı.

## Ana Tablolar

### Users
Sistem kullanıcıları.

Alanlar:
- Id
- Name
- Surname
- Email
- PasswordHash
- Role
- CreatedDate

### Customers
Müşteri bilgileri.

Alanlar:
- Id
- CustomerName
- Phone
- Email
- Address
- CreatedDate

### Boats
Tekne bilgileri.

Alanlar:
- Id
- CustomerId
- BoatName
- Brand
- Model
- SerialNumber
- ProductionYear
- WarrantyStartDate
- WarrantyEndDate

### ServiceRecords
Servis kayıtları.

Alanlar:
- Id
- BoatId
- ServiceDate
- Description
- PerformedWork
- Status
- CreatedDate

### ServicePhotos
Servis fotoğrafları.

Alanlar:
- Id
- ServiceRecordId
- PhotoPath
- UploadDate

### Signatures
Dijital imzalar.

Alanlar:
- Id
- ServiceRecordId
- SignaturePath
- SignedDate

### Invoices
Fatura kayıtları.

Alanlar:
- Id
- CustomerId
- InvoiceNumber
- InvoiceDate
- TotalAmount
- Status

## İlişkiler

- Customer → Boats (1-N)
- Boat → ServiceRecords (1-N)
- ServiceRecord → ServicePhotos (1-N)
- ServiceRecord → Signatures (1-1)
- Customer → Invoices (1-N)

## Durum

Bu yapı geliştirme sürecinde güncellenecektir.
