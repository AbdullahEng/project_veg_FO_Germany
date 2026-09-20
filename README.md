# 🍏 Frucht-Oase: Invoicing for a Fruit & Vegetable Wholesaler

[![Build](https://github.com/AbdullahEng/project_veg_FO_Germany/actions/workflows/build.yml/badge.svg)](https://github.com/AbdullahEng/project_veg_FO_Germany/actions/workflows/build.yml)
![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![C#](https://img.shields.io/badge/C%23-WinForms-239120)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A Windows desktop app that creates and prints German invoices for a fruit and vegetable wholesaler.
You pick products from a price list, enter the number of boxes and their weight, and the app prints an
A4 invoice with 7 % VAT, a letterhead and sequential invoice numbers.

I first built it in 2019 for a real customer, a small fruit and vegetable business in Germany, and **sold it to them**
for their day-to-day invoicing. I refactored it in 2026 ([what changed](#2026-refactor)). The user interface and the invoices are in German.

📖 **Full documentation:** [docs/DOCUMENTATION.md](docs/DOCUMENTATION.md): user guide, business rules,
architecture, database, invoice layout, security notes, troubleshooting and how to extend the project.

<p align="center">
  <img src="docs/invoice-sample.png" width="620" alt="Sample invoice printed by the app">
</p>

<!-- Add a Windows screenshot of the main window as docs/main-window.png and uncomment:
<p align="center"><img src="docs/main-window.png" width="800" alt="Main window"></p>
-->

## Features

- **Invoice screen:** customer name and address, products from a drop-down list, boxes × kg per box
  (or loose weight), running net / VAT / gross totals
- **Printing:** print preview, printer selection (including *Microsoft Print to PDF*), A4 layout with
  letterhead and footer, automatic page breaks for long invoices
- **Invoice numbers** are sequential and only used up when an invoice is actually printed
- **Price list management:** add, rename, reprice and delete products; set the next invoice number
- **Correct money maths:** `decimal` amounts, commercial rounding to the cent, German number format (`1.234,50 €`)
- **Configurable:** company address, bank details and tax number live in `App.config`, not in the code
- **Zero setup:** the database is created automatically on first start, with a few sample products

## Tech stack

C# · Windows Forms · .NET Framework 4.8 · Microsoft Access (`.accdb`) via OLE DB · GDI+ printing · GitHub Actions

## Getting started

### Requirements

- Windows 10 or 11
- Visual Studio 2019 or 2022 with the **.NET desktop development** workload
- The **Microsoft Access Database Engine 2016 Redistributable** (free from Microsoft), 64-bit version

### Build and run

```bash
git clone https://github.com/AbdullahEng/project_veg_FO_Germany.git
```

Open `FruchtOase.sln` in Visual Studio and press **F5**.

On first start the app creates `%LOCALAPPDATA%\FruchtOase\FruchtOase.accdb` with ten sample products.

> **Only the 32-bit Access Database Engine installed?** (common with 32-bit Office)
> Build for x86 instead: `msbuild FruchtOase.sln /p:Configuration=Release /p:PlatformTarget=x86`

### Configuration

Everything printed on the invoice comes from `App.config` (`FruchtOase.exe.config` next to the built exe):

| Key | Example | Purpose |
| --- | --- | --- |
| `DatabasePath` | `%LOCALAPPDATA%\FruchtOase\FruchtOase.accdb` | Where the database lives |
| `VatRatePercent` | `7` | VAT rate (7 % is the reduced German rate for food) |
| `Company.Name`, `Company.LegalForm`, `Company.Tagline` | `Frucht-Oase`, `UG (haftungsbeschränkt)` | Letterhead |
| `Company.Street`, `Company.City`, `Company.Phone`, `Company.Fax` | `Musterstraße 1` | Seller address |
| `Company.BankName`, `Company.Iban`, `Company.Bic`, `Company.TaxNumber` | `DE00 0000 …` | Payment and tax details |
| `Company.RegisterEntry`, `Company.ManagingDirector` | `Amtsgericht …, HRB …` | Legal footer |
| `Invoice.PaymentTerms` | `Zahlbar innerhalb von 8 Tagen …` | Footer text |

The repository only contains placeholder values. Put the real bank and tax details into the config file
on the computer that prints invoices, never into Git.

## How the totals are calculated

| Step | Formula |
| --- | --- |
| Line total | boxes × kg per box × price per kg (loose goods: kg × price per kg), rounded to the cent |
| Net total | sum of all line totals |
| VAT | net total × 7 %, rounded to the cent |
| Invoice total | net total + VAT |

Prices in the price list are net prices per kilogram.

## Project structure

```
src/FruchtOase/
├── Configuration/  ShopSettings, CompanyInfo: read from App.config
├── Data/           IShopRepository + Access implementation (parameterized OLE DB queries)
├── Forms/          MainForm (invoice screen), ProductsForm (price list)
├── Models/         Invoice, InvoiceLine, Product, Money: pure logic, no UI
├── Printing/       InvoiceRenderer draws the pages, InvoicePrintDocument runs the print job
└── Program.cs      startup, German culture, error handling
```

## 2026 refactor

The 2019 version worked, but it had bugs and the repository was hard to use. What changed:

**Bugs fixed**
- The running total was never reset, so the next invoice started with the previous invoice's amount.
- Deleting a line subtracted the amount of a *different* line, and deleting the last line left the old total behind.
- Just opening the print preview used up an invoice number and cleared the invoice, even if nothing was printed.
- Prices with cents (e.g. 2,49 €) could not be typed into the price list.
- Amounts were `double`, which can show values like `10,700000000000001`. Money is now `decimal` and rounded to the cent.
- Invoices with more than 16 lines ran over the footer. They now continue on a new page.
- Database connections, fonts and images were never released. They are now disposed properly.
- The installer placed the database in *Program Files*, where normal users cannot write. It now lives in the user's AppData folder.

**Code and repository**
- Split one large form into models, data access, printing and UI; all queries are parameterized.
- Renamed misspelled classes, controls and database tables, and removed dead event handlers and commented-out code.
- Removed build output, installer files, five copies of the database and a code-signing key from the repository.
- Moved the company's bank and tax details out of the source code into configuration.
- Replaced a watermarked stock image and a third-party icon with an original logo.
- Added this README, a `.gitignore`, a license and a CI build.

> **Upgrading from the 2019 version?** The new version uses a new database file. Re-enter the price list
> and set the next invoice number under **Artikel verwalten** so the numbering continues.

## Ideas for the future

- Keep an archive of every printed invoice (data + PDF copy); German bookkeeping rules (GoBD) require storing issued invoices for years
- Customer list with saved addresses
- Unit-test project for the invoice calculations
- E-invoices (XRechnung / ZUGFeRD), which German B2B businesses are gradually required to use from 2025
- Port to .NET 8 with SQLite, so the Access Database Engine is no longer needed

## Documentation

Everything else (step-by-step user guide, glossary of the German terms, configuration reference,
architecture diagrams, database schema, invoice layout, error handling, test checklist and troubleshooting)
is in **[docs/DOCUMENTATION.md](docs/DOCUMENTATION.md)**.

## License

[MIT](LICENSE) © Abdullah Darwish
