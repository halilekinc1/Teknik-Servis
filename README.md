# Teknik-Servis

## Project Overview

A Windows Forms desktop application for managing a technical service business ("teknik servis"): products and categories, faulty-product records, customers ("cari"), invoices, employees and departments, with statistics and reports. It uses Entity Framework 6 against a SQL Server database. The user interface is in Turkish.

A web front end for the same database is in the separate [TeknikServis_Web](https://github.com/halilekinc1/TeknikServis_Web) repository.

## Features

The main window is an MDI container with a ribbon menu. Based on the menu entries and forms in the source, it includes:

- Login form (checks `TblAdmin`)
- Categories, products, product search and product sales
- Faulty product ("arızalı ürün") list, registration and description
- Customers ("cari"): list, new customer, movements, statistics by province
- Invoices: new invoice, invoice items, details, PDF, inactive invoices
- Employees and departments, employee movements
- Product and brand statistics (including gauge and chart views)
- QR code generation (`MessagingToolkit.QRCode`)
- Notes, calculator, currency page, contact directory and shortcuts to Word/Excel

## Technologies Used

- C#, Windows Forms, .NET Framework 4.6.1
- Entity Framework 6.2.0 (database-first model `Model1.edmx`)
- SQL Server
- DevExpress WinForms 20.1 (commercial, licensed components)
- MessagingToolkit.QRCode 1.3.0

## Project Structure

```
Teknik Servis.sln
Teknik Servis/
├── Form1.cs, FrmLogin.cs   Main MDI window and login (start-up) form
├── Formlar/                Feature forms (products, faults, invoices, customers, ...)
├── İletişim/               Contact directory form
├── Raporlar/               Report definitions
├── Model1.edmx             Entity Framework model (+ generated entity classes)
├── App.config
└── Program.cs
```

## Installation

Requirements: Windows, Visual Studio with the .NET desktop development workload, SQL Server, and a valid DevExpress WinForms 20.1 installation/licence (the project references DevExpress assemblies and will not build without them).

1. Clone the repository.
2. Create the SQL Server database used by the model. The repository does not include a schema script; the entity model (`Model1.edmx`) shows the expected tables (for example `TblUrun`, `TblKategori`, `TblCari`, `TblFaturaBilgi`, `TblPersonel`, `TblAdmin`).
3. Open `Teknik Servis.sln`, restore NuGet packages and build.

## Configuration

The Entity Framework connection string is in `Teknik Servis/App.config`. It points to the local SQL Server default instance (`data source=.`), database `TeknikServisveÜrünTakip`, with Windows integrated security. Change it if your instance or database name differs. No SQL credentials are stored in the repository.

## Usage

Run the project from Visual Studio (F5), sign in with an account from the `TblAdmin` table, and use the ribbon menu to open each module.

## Screenshots

No screenshots are included yet.

## Testing

The project has no automated tests.

## Future Improvements

- Store hashed passwords instead of comparing plain-text values on the login form.
- Provide a database schema/seed script.
- Add automated tests.

## License

No license has been specified for this repository.
