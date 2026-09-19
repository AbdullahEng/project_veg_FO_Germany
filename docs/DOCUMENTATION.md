# Frucht-Oase: Project Documentation

**Version 2.0** · September 2026 · Author: Abdullah Darwish ([github.com/AbdullahEng](https://github.com/AbdullahEng))

This document explains everything about this project: what it is for, how to use it, how it is built,
how the code is organised, how the database and the printed invoice work, and how to change or extend it.
It is written for anyone who opens this repository in the future, including the author.

> **In one sentence:** Frucht-Oase is a Windows desktop program that lets a fruit and vegetable wholesaler
> build an invoice from a price list (boxes × kilograms × price per kilogram) and print it as a German A4
> invoice with 7 % VAT and a sequential invoice number.

---

## Contents

1. [What this project is](#1-what-this-project-is)
2. [Background and history](#2-background-and-history)
3. [Glossary of German terms](#3-glossary-of-german-terms)
4. [User guide](#4-user-guide)
5. [Business rules](#5-business-rules)
6. [Installation and setup](#6-installation-and-setup)
7. [Configuration reference](#7-configuration-reference)
8. [Architecture](#8-architecture)
9. [Source code guide](#9-source-code-guide)
10. [Database](#10-database)
11. [The printed invoice](#11-the-printed-invoice)
12. [Error handling](#12-error-handling)
13. [Security and privacy](#13-security-and-privacy)
14. [Building, CI and releases](#14-building-ci-and-releases)
15. [Testing](#15-testing)
16. [Troubleshooting](#16-troubleshooting)
17. [How to extend the project](#17-how-to-extend-the-project)
18. [Known limitations](#18-known-limitations)
19. [Roadmap](#19-roadmap)
20. [Changelog](#20-changelog)
21. [License and credits](#21-license-and-credits)

---

## 1. What this project is

A small business that sells fruit and vegetables to shops and restaurants needs to write many invoices a day.
Every invoice lists products sold by weight, often packed in boxes (German: *Kisten*), and must follow German
invoice rules: a unique sequential number, the seller's tax number and bank details, net amounts, the VAT rate
and the VAT amount.

This program does exactly that job:

1. The user types the customer's name and address.
2. The user adds lines: pick a product, enter the number of boxes and the kilograms per box.
3. The program calculates each line, the net total, 7 % VAT and the invoice total.
4. The user previews and prints the invoice (or prints it to PDF).
5. The invoice number goes up by one for the next invoice.

### At a glance

| Item | Value |
| --- | --- |
| Type | Windows desktop application (single user) |
| Language | C# |
| UI framework | Windows Forms (WinForms) |
| Runtime | .NET Framework 4.8 |
| Database | Microsoft Access file (`.accdb`) through the ACE OLE DB provider |
| Printing | `System.Drawing.Printing` (GDI+) |
| UI and invoice language | German |
| Code, comments and documentation language | English |
| External packages | None (no NuGet packages) |
| License | MIT |
| Status | Working, refactored in 2026 (version 2.0) |

### Repository layout

```
project_veg_FO_Germany/
├── .github/workflows/build.yml   CI: builds the app on every push (GitHub Actions)
├── docs/
│   ├── DOCUMENTATION.md          this document
│   └── invoice-sample.png        picture of a printed invoice
├── src/FruchtOase/               the application (one Visual Studio project)
│   ├── Configuration/            settings read from App.config
│   ├── Data/                     database access
│   ├── Forms/                    the two windows
│   ├── Models/                   invoice logic (no UI, no database)
│   ├── Printing/                 draws and prints the invoice
│   ├── Properties/               assembly info and embedded resources
│   ├── Resources/                logo.png and app.ico
│   ├── App.config                settings file (company details, VAT, database path)
│   ├── FruchtOase.csproj         project file
│   └── Program.cs                entry point
├── .editorconfig                 code style rules for editors
├── .gitattributes                line-ending rules for Git
├── .gitignore                    files Git must never commit (build output, databases, keys)
├── FruchtOase.sln                Visual Studio solution
├── LICENSE                       MIT license
└── README.md                     short overview for GitHub visitors
```

---

## 2. Background and history

- **2019 (version 1.0):** The first version was written in October 2019 for a small fruit and vegetable business
  in Germany. It was built with Visual Studio 2013, .NET Framework 4.5 and an InstallShield installer.
  It worked, but it had calculation bugs, stored money as `double`, kept the company's real bank and tax
  details in the source code, and the repository contained build output, installers and several copies of
  the database.
- **2026 (version 2.0):** The project was refactored for the author's GitHub portfolio. The bugs were fixed,
  the code was split into clear layers, sensitive data was moved to configuration, the database is now
  created automatically, the invoice layout was redesigned, and documentation and a CI build were added.
  See the [changelog](#20-changelog) for the full list.

The original business details are **not** part of this repository. All company data in `App.config` are
placeholders (`Musterstraße 1`, `DE00 0000 …`, `Max Mustermann`), which is the usual way to write sample
data in German.

---

## 3. Glossary of German terms

The program's screens and the invoice are in German. These are the words you will meet:

| German | English | Where |
| --- | --- | --- |
| Rechnung | Invoice | Everywhere |
| Rechnung Nr. / Rechnungsnummer | Invoice number | Main window, invoice |
| Datum | Date | Main window, invoice |
| Kunde | Customer | Main window |
| Name / Anschrift | Name / Address | Main window |
| Position hinzufügen | Add a line | Main window |
| Artikel / Artikelbezeichnung | Product / product description | Main window, invoice |
| Preis/kg | Price per kilogram | Main window, invoice |
| Kisten | Boxes, crates | Main window, invoice |
| kg je Kiste | Kilograms per box | Main window |
| Gewicht | Weight | Invoice |
| Gesamt | Total (of a line) | Main window, invoice |
| Hinzufügen / Entfernen / Löschen / Ändern | Add / Remove / Delete / Change | Buttons |
| Summe netto | Net total (before VAT) | Main window, invoice |
| zzgl. 7 % MwSt. | Plus 7 % VAT (*Mehrwertsteuer*) | Main window, invoice |
| Rechnungsbetrag | Invoice total (after VAT) | Main window, invoice |
| Vorschau | Preview | Button |
| Drucken | Print | Button |
| Neue Rechnung | New invoice | Button |
| Artikel verwalten | Manage products | Button |
| Nächste Nummer / Übernehmen | Next number / Apply | Products window |
| netto, ohne MwSt. | Net, without VAT | Products window |
| Schließen | Close | Products window |
| Lieferdatum entspricht Rechnungsdatum | Delivery date is the invoice date | Invoice |
| Seite 1 von 2 / Fortsetzung auf Seite 2 | Page 1 of 2 / Continued on page 2 | Invoice |
| Steuer-Nr. | Tax number (issued by the tax office) | Invoice |
| Amtsgericht …, HRB … | Local court and commercial register number | Invoice footer |
| Geschäftsführung | Management / managing director | Invoice footer |
| UG (haftungsbeschränkt) | German limited-liability company form (small GmbH) | Letterhead |
| Obst · Gemüse · Früchte | Fruit · Vegetables · Fruits (tagline) | Letterhead |
| Zahlbar innerhalb von 8 Tagen netto Kasse | Payable within 8 days without deduction | Invoice footer |

---

## 4. User guide

### 4.1 First start

When the program starts for the first time it creates its database at
`%LOCALAPPDATA%\FruchtOase\FruchtOase.accdb` (for example
`C:\Users\<name>\AppData\Local\FruchtOase\FruchtOase.accdb`) and fills the price list with ten sample
products. Before real use:

1. Open **Artikel verwalten …** and replace the sample products with the real price list.
2. In the same window, set the **next invoice number** (for example, continue from the last paper invoice).
3. Put the real company details into `FruchtOase.exe.config` (see [section 7](#7-configuration-reference)).

### 4.2 The main window

| Area | Labels on screen | Purpose |
| --- | --- | --- |
| Logo | – | Company logo (top left) |
| Customer | **Kunde**: Name, Anschrift | Customer name (required, max. 60 characters) and address (optional, up to 4 printed lines) |
| Add a line | **Position hinzufügen**: Artikel, Preis/kg, Kisten, kg je Kiste | Choose a product, see its price, enter boxes and kilograms per box |
| Line buttons | Hinzufügen, Entfernen | Add the line / remove the selected line |
| Header | Rechnung Nr. 00042, Datum: 19.09.2026 | Number and date the invoice will get |
| Lines table | Kisten, Gewicht (kg), Artikel, Preis/kg, Gesamt | All lines of the current invoice |
| Totals | Summe netto, zzgl. 7 % MwSt., Rechnungsbetrag | Updated after every change |
| Bottom buttons | Artikel verwalten …, Neue Rechnung, Vorschau, Drucken … | Price list, start over, preview, print |

The window can be resized. The table and the totals move with the window edges.

### 4.3 Creating an invoice

1. Type the customer name in **Name**. Optionally type the address in **Anschrift** (press Enter for a new line).
2. Choose a product in **Artikel**. Its net price per kg appears in **Preis/kg**.
3. Enter the number of boxes in **Kisten**.
   Enter **0** for loose goods that are not in boxes.
4. Enter the weight in **kg je Kiste** (kilograms in one box; for loose goods, the total weight).
5. Click **Hinzufügen** or press **Enter** in the Kisten or kg field. The line appears in the table and the
   totals update. The kg field is cleared so the next line can be typed straight away.
6. Repeat steps 2–5 for all products.

Tips:
- When you move into a number field (Tab or click), its content is selected, so you can type the new value directly.
- The table shows the **total** weight of a line (boxes × kg per box), which is also what is printed.

### 4.4 Correcting an invoice

- **Remove one line:** click the line in the table, then **Entfernen** (or press the **Delete** key).
- **Start again:** **Neue Rechnung** clears the customer and all lines. If there are lines, the program asks
  first. The invoice number does not change.
- **Closing the program** with lines on screen also asks for confirmation, so an unprinted invoice is not lost by accident.

### 4.5 Preview and printing

- **Vorschau** opens a full-screen print preview. Closing the preview does **not** use up the invoice number.
  The preview also has a printer button; if you print from there, the invoice counts as printed.
- **Drucken …** opens the Windows print dialog. Choose a printer and click **OK**.
- **Save as PDF:** in the print dialog choose **Microsoft Print to PDF** and pick a file name.
  Keeping a PDF copy of every invoice is recommended (see [known limitations](#18-known-limitations)).

After a successful print, the program:
1. saves *invoice number + 1* as the next number, and
2. starts a new, empty invoice.

Printing is only possible when a customer name is entered and at least one line exists.

### 4.6 Managing the price list (Artikel verwalten)

The **Artikel verwalten** window shows all products with their net price per kg.

| To … | Do this |
| --- | --- |
| Add a product | Type **Bezeichnung** (name) and **Preis/kg (€)**, click **Hinzufügen** |
| Change a product | Click it in the list, change name and/or price, click **Ändern** |
| Delete a product | Click it in the list, click **Löschen**, confirm |

Rules: the name is required and must be unique (upper/lower case does not matter, so "tomaten" and "Tomaten"
are the same), and the price must be greater than 0. Prices are **net** prices (without VAT).

Changing a price does not change lines that are already on the current invoice; they keep the price they
were added with. After the window closes, the main window reloads the product list.

### 4.7 Invoice numbers

- Numbers are printed with five digits: `00001`, `00042`, `12345`.
- A number is only used when an invoice is really printed (to a printer or to PDF).
- The next number can be set in **Artikel verwalten → Rechnungsnummer → Nächste Nummer → Übernehmen**.
  Setting a **lower** number shows a warning, because German law requires every invoice number to be unique.

### 4.8 Messages you may see

| Message (German) | Meaning | What to do |
| --- | --- | --- |
| Bitte wählen Sie einen Artikel aus. | No product selected | Choose a product |
| Bitte geben Sie ein Gewicht größer als 0 kg ein. | Weight is 0 | Enter the weight |
| Bitte markieren Sie die Position, die entfernt werden soll. | No line selected | Click a line first |
| Bitte geben Sie den Namen des Kunden ein. | Customer name missing | Type the name |
| Die Rechnung enthält noch keine Positionen. | Invoice has no lines | Add at least one line |
| Die aktuelle Rechnung verwerfen und eine neue beginnen? | Discard this invoice? | Yes = clear, No = keep |
| Die aktuelle Rechnung wurde noch nicht gedruckt. Programm trotzdem beenden? | Invoice not printed, quit anyway? | Yes = quit, No = stay |
| Der Drucker ist nicht verfügbar. | Printer not available | Check the printer, choose another one |
| Die Rechnung konnte nicht gedruckt werden. | Printing failed | Read the detail text, try again |
| Die Rechnung wurde gedruckt, aber die nächste Rechnungsnummer konnte nicht gespeichert werden … | Printed, but the counter was not saved | Set the next number manually in Artikel verwalten |
| Ein Artikel mit dem Namen „…" existiert bereits. | Product name already used | Choose another name |
| Bitte geben Sie eine Bezeichnung ein. / … einen Preis größer als 0 € ein. | Name or price missing | Fill in the field |
| Die Datenbank konnte nicht geöffnet werden … | Database cannot be opened (at start) | See [troubleshooting](#16-troubleshooting) |
| Die Konfigurationsdatei (FruchtOase.exe.config) ist fehlerhaft. | Settings file has an invalid value | Fix the value named in the message |

---

## 5. Business rules

### 5.1 Calculation

| Value | Formula |
| --- | --- |
| Billed weight of a line | boxes × kg per box; if boxes = 0 (loose goods): kg |
| Line total | billed weight × net price per kg, **rounded to the cent** |
| Net total (*Summe netto*) | sum of all line totals |
| VAT (*MwSt.*) | net total × VAT rate ÷ 100, **rounded to the cent** |
| Invoice total (*Rechnungsbetrag*) | net total + VAT |

**Worked example** (the invoice in `docs/invoice-sample.png`, VAT 7 %):

| Kisten | kg je Kiste | Product | Price/kg | Billed weight | Line total |
| ---: | ---: | --- | ---: | ---: | ---: |
| 3 | 10,00 | Tomaten | 2,79 € | 30,00 kg | 83,70 € |
| 2 | 12,50 | Äpfel | 2,49 € | 25,00 kg | 62,25 € |
| 5 | 25,00 | Kartoffeln | 0,99 € | 125,00 kg | 123,75 € |
| 1 | 5,00 | Paprika rot | 3,99 € | 5,00 kg | 19,95 € |
| 0 | 3,50 | Bananen | 1,79 € | 3,50 kg | 6,265 → **6,27 €** |
| 2 | 4,50 | Weintrauben | 3,49 € | 9,00 kg | 31,41 € |
| | | | | **Summe netto** | **327,33 €** |
| | | | | **zzgl. 7 % MwSt.** (22,9131) | **22,91 €** |
| | | | | **Rechnungsbetrag** | **350,24 €** |

### 5.2 Rounding and number types

- All money is stored and calculated as `decimal`, never `double`. `decimal` stores cents exactly, so values
  like `0.1 + 0.2` do not turn into `0.30000000000000004`.
- Rounding is **commercial rounding** (`MidpointRounding.AwayFromZero`): 6,265 → 6,27; 6,264 → 6,26.
  This is what German accounting expects. (.NET's default would round 6,265 to 6,26.)
- Each line is rounded, then the lines are added, then VAT is calculated on the rounded net total.
- Amounts are shown in German format: `1.234,50 €`, weights as `12,50`. The program forces the German
  culture (`de-DE`) even on an English Windows, so the invoice always looks the same.

### 5.3 Invoice numbering

- Stored in the database table `AppState` (one row, `Id = 1`, column `NextInvoiceNumber`).
- Read when a new invoice starts; saved as *number + 1* only after a successful print.
- A preview never uses a number.
- The user can change the next number; lowering it asks for confirmation.

### 5.4 Validation rules

| Field | Rule |
| --- | --- |
| Customer name | Required for printing, max. 60 characters |
| Customer address | Optional, max. 200 characters, the first 4 non-empty lines are printed |
| Product (on an invoice line) | Must be selected from the list |
| Kisten (boxes) | Whole number 0 – 9 999 |
| kg je Kiste | Greater than 0, max. 99 999, two decimals, arrow step 0,5 |
| Product name (price list) | Required, max. 100 characters, unique (case-insensitive) |
| Price per kg (price list) | Greater than 0, max. 99 999, two decimals |
| Next invoice number | 1 – 99 999 999 |
| VAT rate (config) | Number from 0 to below 100 |

The rules are enforced twice: in the windows (friendly message) and in the model/data classes (exceptions),
so bad data cannot reach the database or an invoice even if a future change forgets a check in the UI.

---

## 6. Installation and setup

### 6.1 Requirements

| For | Needed |
| --- | --- |
| Running | Windows 10 or 11, .NET Framework 4.8 (built into Windows 10 1903+ and Windows 11) |
| Running | **Microsoft Access Database Engine 2016 Redistributable**, free from Microsoft, same bitness as the program (64-bit by default) |
| Building | Visual Studio 2019 or 2022 with the **.NET desktop development** workload (includes the 4.8 targeting pack) |

### 6.2 Build from source

```bash
git clone https://github.com/AbdullahEng/project_veg_FO_Germany.git
cd project_veg_FO_Germany
```

Then either open `FruchtOase.sln` in Visual Studio and press **F5**, or build from a *Developer Command Prompt*:

```bash
msbuild FruchtOase.sln /p:Configuration=Release
```

The result is in `src\FruchtOase\bin\Release\`: `FruchtOase.exe` and `FruchtOase.exe.config`.

### 6.3 Installing on a shop computer

1. Install the Access Database Engine 2016 Redistributable (64-bit).
2. Copy `FruchtOase.exe` and `FruchtOase.exe.config` into one folder, for example `C:\FruchtOase`.
   No installer is needed.
3. Open `FruchtOase.exe.config` in Notepad and enter the real company details (see section 7).
4. Start `FruchtOase.exe`, set the price list and the next invoice number.

You can also download a ready-made build from GitHub: **Actions → latest "Build" run → Artifacts → FruchtOase**.

### 6.4 32-bit or 64-bit?

The program runs as a 64-bit process on 64-bit Windows and then needs the **64-bit** Access Database Engine.
If the computer has 32-bit Microsoft Office, the 64-bit engine usually cannot be installed. In that case,
install the 32-bit engine and build the program for x86:

```bash
msbuild FruchtOase.sln /p:Configuration=Release /p:PlatformTarget=x86
```

The error message at start-up tells you which bitness the program is running as.

### 6.5 Where data is stored, backup and reset

| What | Where |
| --- | --- |
| Price list and invoice counter | `%LOCALAPPDATA%\FruchtOase\FruchtOase.accdb` (or the path in `DatabasePath`) |
| Company details, VAT rate, payment terms | `FruchtOase.exe.config` next to the program |
| Printed invoices | **Not stored** by the program (paper or PDF only) |
| Customers | **Not stored** (typed for each invoice) |

- **Backup:** close the program and copy `FruchtOase.accdb` (and your `FruchtOase.exe.config`) somewhere safe.
- **Move to another computer:** copy both files to the same places on the new computer.
- **Reset:** close the program and delete `FruchtOase.accdb`. On the next start a fresh database with the
  sample products is created. **The invoice counter restarts at 1**, so set the next number again.

---

## 7. Configuration reference

All settings are in `src/FruchtOase/App.config`. When the program is built, this file becomes
`FruchtOase.exe.config` next to the exe. Edit that copy on the computer that prints the invoices.
Missing or empty values fall back to the default.

| Key | Default | Meaning |
| --- | --- | --- |
| `DatabasePath` | `%LOCALAPPDATA%\FruchtOase\FruchtOase.accdb` | Database file. Environment variables are expanded. A relative path is relative to the exe folder. The folder is created if needed. |
| `VatRatePercent` | `7` | VAT rate in percent. `7` and `7,5` and `7.5` are accepted. An invalid value stops the program with a clear message. |
| `Company.Name` | `Frucht-Oase` | Large green name in the letterhead; also the window title |
| `Company.LegalForm` | – | Printed under the name, e.g. `UG (haftungsbeschränkt)` |
| `Company.Tagline` | – | Small italic line under the name |
| `Company.Street`, `Company.City` | – | Seller address (right column and the small return-address line) |
| `Company.Phone`, `Company.Fax` | – | Contact numbers |
| `Company.BankName`, `Company.Iban`, `Company.Bic` | – | Bank details for payment |
| `Company.TaxNumber` | – | *Steuernummer* from the tax office (required on German invoices) |
| `Company.RegisterEntry` | – | e.g. `Amtsgericht Oldenburg, HRB 123456` (footer) |
| `Company.ManagingDirector` | – | Printed as `Geschäftsführung: …` in the footer |
| `Invoice.PaymentTerms` | – | First footer line (payment terms, retention of title) |

Empty company values are simply left out of the invoice. For example, with no fax number the "Telefax" row disappears.

> **Important:** the repository only contains placeholder values. Real bank and tax details belong in the
> `FruchtOase.exe.config` of the shop computer, never in Git.

---

## 8. Architecture

### 8.1 Overview

The code is split into layers. Each layer only knows the layers below it. The invoice logic (`Models`) has no
idea about windows, printers or databases, which makes it easy to understand and to test.

```mermaid
flowchart TD
    Program["Program.cs<br/>startup and error handling"] --> Settings["ShopSettings + CompanyInfo<br/>reads App.config"]
    Program --> Repo["AccessShopRepository"]
    Program --> Main["MainForm<br/>invoice window"]
    Main --> ProductsWin["ProductsForm<br/>price list window"]
    Main --> Models["Models<br/>Invoice, InvoiceLine, Product, Money"]
    Main --> PrintDoc["InvoicePrintDocument<br/>print job"]
    PrintDoc --> Renderer["InvoiceRenderer<br/>draws the pages"]
    Renderer --> Models
    Main -- "IShopRepository" --> Repo
    ProductsWin -- "IShopRepository" --> Repo
    Repo --> DB[("FruchtOase.accdb")]
```

| Layer | Folder | Responsibility | Depends on |
| --- | --- | --- | --- |
| Startup | `Program.cs` | Culture, error handlers, settings, database check, open main window | everything |
| UI | `Forms/` | Windows, user input, messages | Models, Data (interface), Printing, Configuration |
| Printing | `Printing/` | Page layout and print job | Models, Configuration |
| Data | `Data/` | Read/write the Access database | Models |
| Models | `Models/` | Invoice maths, rounding, formatting | nothing |
| Configuration | `Configuration/` | Read and validate `App.config` | nothing |

### 8.2 Start-up sequence

```mermaid
flowchart TD
    A[Program starts] --> B[Set German culture de-DE]
    B --> C[Install global error handlers]
    C --> D{Read App.config}
    D -- invalid value --> E[Show configuration error and exit]
    D -- ok --> F{Database file exists?}
    F -- no --> G[Create .accdb with ADOX, create tables, add sample products]
    F -- yes --> H{Test query: read next invoice number}
    G --> H
    H -- fails --> I[Show database error with Access Engine hint and exit]
    H -- ok --> J[Open MainForm]
```

### 8.3 Printing sequence

```mermaid
sequenceDiagram
    actor User
    participant Main as MainForm
    participant Doc as InvoicePrintDocument
    participant R as InvoiceRenderer
    participant Repo as IShopRepository
    User->>Main: clicks Drucken
    Main->>Main: ValidateForPrinting
    Main->>Doc: create from an Invoice snapshot
    Main->>User: Windows print dialog
    User->>Main: OK
    Main->>Doc: Print
    loop every page
        Doc->>R: DrawPage(graphics, margins, pageIndex)
        R-->>Doc: more pages?
    end
    Doc-->>Main: WasPrinted = true
    Main->>Repo: SetNextInvoiceNumber(number + 1)
    Main->>Main: StartNewInvoice
```

For **Vorschau** the same document is shown in a `PrintPreviewDialog`. The preview renders the pages with
`PrintAction.PrintToPreview`, so `WasPrinted` stays `false`. Only if the user presses the printer button inside
the preview does `WasPrinted` become `true`, and only then is the invoice number used.

### 8.4 Design decisions

| Decision | Why |
| --- | --- |
| `decimal` for money | Exact cents; `double` caused visible rounding errors in version 1.0 |
| Totals are always recalculated from the list of lines | Version 1.0 kept a separate running total that got out of sync (wrong totals after deleting a line or after printing) |
| `IShopRepository` interface | Windows depend on an interface, not on Access. The database can be replaced, and the windows can be tested with a fake in-memory repository |
| Invoice is an immutable snapshot | The printed invoice cannot change while it is being printed or previewed |
| Company details in `App.config` | No sensitive data in source code or Git; each installation has its own details |
| Keep Microsoft Access | The original business already used Access; no server needed; the file is easy to back up |
| Create the database at runtime | No binary database in Git, no stale test data, and the file lives in a folder the user can write to |
| Renderer separate from `PrintDocument` | The same drawing code serves printing, preview and image export (the sample picture in `docs/` was made this way) |
| No NuGet packages | Builds anywhere with only Visual Studio; nothing to restore; smaller attack surface |
| German culture forced at start | Invoices must look the same on every computer, whatever the Windows language |

---

## 9. Source code guide

All paths are relative to `src/FruchtOase/`.

### Startup

| File | Contents |
| --- | --- |
| `Program.cs` | `Main()`: sets `de-DE`, installs handlers for unexpected errors, loads `ShopSettings`, creates `AccessShopRepository`, calls `EnsureCreated()` and a test read, then runs `MainForm`. `TryOpenDatabase` shows a helpful message (including the needed 32/64-bit engine) if the database cannot be opened. |

### Configuration

| File | Contents |
| --- | --- |
| `Configuration/ShopSettings.cs` | `ShopSettings.Load()` reads `App.config`. `FromAppSettings()` does the parsing (testable without a config file): trims values, applies defaults, expands `%VARIABLES%` in the database path, resolves relative paths, validates the VAT rate. |
| `Configuration/CompanyInfo.cs` | Plain data class with the seller details. `FullName` = name + legal form. |

### Models (pure logic)

| File | Contents |
| --- | --- |
| `Models/Money.cs` | `Round()` (commercial rounding to cents), `Format()` (`1.234,50 €`), `FormatWeight()` (`12,50`), and the fixed German `Culture`. |
| `Models/Product.cs` | Price-list entry: `Id`, `Name`, `PricePerKg`. `ToString()` returns the name (used by the drop-down list). |
| `Models/InvoiceLine.cs` | One line: `ProductName`, `PricePerKg`, `Boxes`, `WeightPerBoxKg`; calculated `TotalWeightKg` and `Total`. The constructor rejects invalid values. |
| `Models/Invoice.cs` | `Number`, `Date`, `CustomerName`, `CustomerAddress`, read-only `Lines`, `VatRatePercent`; calculated `NetTotal`, `VatAmount`, `GrossTotal`; `FormatNumber()` (5 digits) and `CalculateVat()`. |

### Data

| File | Contents |
| --- | --- |
| `Data/IShopRepository.cs` | The six operations the program needs: `GetProducts`, `AddProduct`, `UpdateProduct`, `DeleteProduct`, `GetNextInvoiceNumber`, `SetNextInvoiceNumber`. |
| `Data/AccessShopRepository.cs` | Access implementation. `EnsureCreated()` builds a new database (see [section 10.3](#103-how-the-database-is-created)). Every method opens a connection, runs one parameterized command and closes the connection. `EnsureNameIsFree()` blocks duplicate product names. Also contains `DuplicateProductException`. |

### Printing

| File | Contents |
| --- | --- |
| `Printing/InvoiceRenderer.cs` | Draws one page of an invoice on any `Graphics` object: letterhead, return-address line, recipient, seller details, title and date, table, totals or "continued" note, footer with page number. Layout constants are at the top of the class. `GetPageCount()` and `DrawPage()` are the public methods. Owns and disposes its fonts, brushes and pens. |
| `Printing/InvoicePrintDocument.cs` | A `PrintDocument` that calls the renderer page by page and sets `WasPrinted` in `OnEndPrint` when the output went to a printer (not to the preview). Uses 0.5-inch margins. |

### Forms (windows)

| File | Contents |
| --- | --- |
| `Forms/MainForm.cs` | Invoice window logic. Keeps the lines in a `BindingList<InvoiceLine>` bound to the table; any change to the list recalculates the totals. Key methods: `LoadProducts`, `AddLine`, `StartNewInvoice`, `CreateInvoice`, `ValidateForPrinting`, `buttonPreview_Click`, `buttonPrint_Click`, `CompleteInvoice`, `TryLoad`. |
| `Forms/MainForm.Designer.cs` | Layout of the invoice window (generated style; editable in the Visual Studio designer). |
| `Forms/ProductsForm.cs` | Price-list window: `RefreshProducts`, add/change/delete, `LoadInvoiceNumber`, `buttonSaveInvoiceNumber_Click`, `TryRun` (shows database errors as messages). |
| `Forms/ProductsForm.Designer.cs` | Layout of the price-list window. |

### Resources and project files

| File | Contents |
| --- | --- |
| `Properties/Resources.resx` / `Resources.Designer.cs` | Embeds `Resources/logo.png` (as `Logo`) and `Resources/app.ico` (as `AppIcon`). |
| `Properties/AssemblyInfo.cs` | Title, author, version 2.0.0.0. |
| `Resources/logo.png`, `Resources/app.ico` | Original logo (green badge with a white apple), drawn in 2026 for this project. |
| `App.config` | Settings (section 7). |
| `FruchtOase.csproj` | Classic .NET Framework project; target 4.8; `Prefer32Bit=false`; no external references. |

### Naming conventions

- Private fields: `_camelCase`. Controls: type prefix + meaning, e.g. `buttonPrint`, `textBoxCustomerName`,
  `numericWeight`, `dataGridViewLines`.
- Code, identifiers and comments are in English; text shown to the user is in German.
- Style rules are in `.editorconfig`.

---

## 10. Database

### 10.1 Schema

```mermaid
erDiagram
    Products {
        COUNTER Id PK "auto number"
        TEXT ProductName "max 100, unique"
        CURRENCY PricePerKg "net price per kg"
    }
    AppState {
        INTEGER Id PK "always 1"
        INTEGER NextInvoiceNumber "starts at 1"
    }
```

| Table | Column | Access type | Rules |
| --- | --- | --- | --- |
| `Products` | `Id` | `COUNTER` (auto number) | Primary key `PK_Products` |
| | `ProductName` | `TEXT(100)` | Not null; unique index `UX_Products_ProductName` |
| | `PricePerKg` | `CURRENCY` | Not null; maps to C# `decimal` |
| `AppState` | `Id` | `INTEGER` | Primary key `PK_AppState`; the program uses the row with `Id = 1` |
| | `NextInvoiceNumber` | `INTEGER` | Not null |

The two tables are independent (no relationship). Customers and printed invoices are not stored.

### 10.2 Queries

All queries use `?` placeholders and `OleDbParameter` objects. OLE DB parameters are **positional**, so they
are added in the same order as the `?` marks.

| Method | SQL |
| --- | --- |
| `GetProducts` | `SELECT Id, ProductName, PricePerKg FROM Products ORDER BY ProductName` |
| `AddProduct` | `INSERT INTO Products (ProductName, PricePerKg) VALUES (?, ?)` |
| `UpdateProduct` | `UPDATE Products SET ProductName = ?, PricePerKg = ? WHERE Id = ?` |
| `DeleteProduct` | `DELETE FROM Products WHERE Id = ?` |
| duplicate check | `SELECT COUNT(*) FROM Products WHERE ProductName = ? AND Id <> ?` |
| `GetNextInvoiceNumber` | `SELECT NextInvoiceNumber FROM AppState WHERE Id = ?` |
| `SetNextInvoiceNumber` | `UPDATE AppState SET NextInvoiceNumber = ? WHERE Id = ?` |

### 10.3 How the database is created

`AccessShopRepository.EnsureCreated()` runs at every start and does nothing if the file already exists.
Otherwise it:

1. creates the folder;
2. creates an empty `.accdb` file with **ADOX** (`ADOX.Catalog`, a COM component that ships with Windows),
   using the ACE provider, and closes the connection ADOX leaves open;
3. runs `CREATE TABLE` / `CREATE UNIQUE INDEX` for both tables;
4. inserts `AppState (1, 1)` and ten sample products: Äpfel 2,49 · Bananen 1,79 · Birnen 2,99 · Gurken 1,49 ·
   Karotten 1,19 · Kartoffeln 0,99 · Paprika rot 3,99 · Tomaten 2,79 · Weintrauben 3,49 · Zwiebeln 1,29 (€/kg, net).

If step 3 or 4 fails, the half-created file is deleted so the next start tries again from scratch.

### 10.4 The 2019 database (for reference)

Version 1.0 used a file `Database1.accdb` next to the exe with the tables `ProtectTable` (`ID`, `Produktname`,
`PreisproKilo` as `Double`) and `NamberBillTable` (`ID`, `numberBill`). Version 2.0 does not read that file.
When upgrading, enter the price list again and set the next invoice number to continue the numbering.

---

## 11. The printed invoice

See `docs/invoice-sample.png` for a real example.

### 11.1 Layout

All measurements are in **1/100 inch** (the default unit of Windows printing), measured from the top-left corner
of the printable area. The page margins are 0.5 inch (50 units) on all sides.

```
┌──────────────────────────────────────────────────────────────┐
│ Frucht-Oase                                        (logo 95) │  0   letterhead: name, legal form, tagline
│ UG (haftungsbeschränkt)                                      │
│ Obst · Gemüse · Früchte                                      │
│══════════════════════════════════════════════════════════════│ 105  green line
│ return-address line (tiny)          Musterstraße 1           │ 123  seller details (right, 270 wide):
│ ─────────────────────               12345 Musterstadt        │      address, phone, fax,
│ CUSTOMER NAME (bold)                Telefon / Telefax        │      bank, IBAN, BIC, tax number
│ address lines (max 4)               Bank / IBAN / BIC        │
│                                     Steuer-Nr.               │
│ Rechnung Nr. 00042                         Datum: 19.09.2026 │ 280  title and date
│                           Lieferdatum entspricht Rechnungsd. │
│┌──────┬─────────┬──────────────────────┬──────────┬─────────┐│ 330  table header (26 high)
││Kisten│ Gewicht │ Artikelbezeichnung   │ Preis/kg │ Gesamt  ││
│├──────┼─────────┼──────────────────────┼──────────┼─────────┤│      rows (22 high each)
││   3  │30,00 kg │ Tomaten              │   2,79 € │ 83,70 € ││
│└──────┴─────────┴──────────────────────┴──────────┴─────────┘│
│                              Summe netto           327,33 €  │      totals (last page)
│                              zzgl. 7 % MwSt.        22,91 €  │      or "Fortsetzung auf Seite 2"
│                              Rechnungsbetrag       350,24 €  │
│                                                              │
│──────────────────────────────────────────────────────────────│ bottom − 62  footer line
│ payment terms                                  Seite 1 von 1 │
│ register entry · Geschäftsführung: …                         │
└──────────────────────────────────────────────────────────────┘
```

Column widths are shares of the page width: Kisten 9 %, Gewicht 14 %, Artikelbezeichnung the rest (46 %),
Preis/kg 15 %, Gesamt 16 %. Product names that are too long end with "…".

Fonts: Arial throughout (company name 24 pt bold green, title 15 pt bold, table 10 pt, details 9 pt, footer 8 pt).
Accent colour: green `#2E7D32`.

### 11.2 Page breaks

Every page repeats the letterhead, addresses, title and footer. Space for the totals is reserved on every page,
which keeps the calculation simple:

- A4 with 0.5-inch margins: **25 lines per page**.
- US Letter: 21 lines per page.
- Pages that are not the last one show *"Fortsetzung auf Seite N"* instead of the totals.
- The footer shows *"Seite X von Y"*.

### 11.3 German invoice requirements

German law (§ 14 Umsatzsteuergesetz) lists what an invoice must contain. This table shows where the program
covers each point:

| Requirement | Covered by |
| --- | --- |
| Full name and address of the seller | Letterhead + seller details (from config) |
| Full name and address of the customer | Customer name and address fields; **the address is optional in the program, so fill it in** |
| Tax number or VAT ID of the seller | `Company.TaxNumber` |
| Invoice date | Printed date (the day of printing) |
| Unique, sequential invoice number | Invoice counter |
| Quantity and type of goods | Table (boxes, weight, product) |
| Date of delivery | "Lieferdatum entspricht Rechnungsdatum" |
| Net amount per tax rate | Summe netto |
| Tax rate and tax amount | zzgl. 7 % MwSt. |

This list is a helpful summary, not legal advice. A tax adviser should confirm the final invoice layout for a
real business.

---

## 12. Error handling

| Where | What can go wrong | What the user sees | Code |
| --- | --- | --- | --- |
| Start-up | Invalid `VatRatePercent` | Configuration error, program closes | `Program.Main` |
| Start-up | ACE provider missing, file locked, no write permission, broken file | Database error with the path, the technical message and the 32/64-bit hint; program closes | `Program.TryOpenDatabase` |
| Main window | Database error while loading products or the invoice number | Error message; the window stays usable | `MainForm.TryLoad` |
| Main window | Printer missing or print failure | Error message; invoice stays on screen, number not used | `buttonPrint_Click` |
| Main window | Printed, but counter could not be saved | Error message asking to check the number | `CompleteInvoice` |
| Products window | Duplicate name | Warning, focus back on the name field | `ProductsForm.TryRun` |
| Products window | Database error | Error message | `ProductsForm.TryRun` |
| Anywhere | Any other unexpected exception | "Ein unerwarteter Fehler ist aufgetreten." with the message; the program keeps running where possible | `Application.ThreadException`, `AppDomain.UnhandledException` |

Only database-type exceptions (`OleDbException`, `InvalidOperationException`) are turned into messages by
`TryLoad`/`TryRun`; programming errors are not hidden and go to the global handler.

---

## 13. Security and privacy

This project is part of a cybersecurity portfolio, so security was reviewed during the 2026 refactor.

| Topic | How it is handled |
| --- | --- |
| SQL injection | Every query is parameterized (`?` + `OleDbParameter`). No SQL is built from user input. |
| Secrets in source code | None. The company's bank and tax details were removed from the code in 2.0 and are read from the config file. The repository only has placeholders. |
| Secrets in Git | `.gitignore` blocks databases (`*.accdb`, `*.mdb`), signing keys (`*.pfx`, `*.snk`, `*.p12`), build output and installers. |
| Personal data | Customer names and addresses are only printed, never stored. The database holds only products, prices and the invoice counter. |
| Least privilege | Runs as a normal user and writes only to the user's own AppData folder. No admin rights needed. |
| Network | The program makes no network connections. |
| Dependencies | Only .NET Framework and the Access Database Engine; no third-party packages. |
| Input validation | Limits on every field, enforced in both the UI and the model/data layer (section 5.4). |
| Resource handling | Connections, readers, commands, fonts, brushes, pens and images are disposed (`using` / `Dispose`). |
| Data at rest | The `.accdb` file and the config file are not encrypted. They are protected by Windows user permissions. On a shared or portable computer, use disk encryption (BitLocker) and keep backups. |
| Assets and licensing | The logo and icon are original. The 2019 version used a watermarked stock image and a third-party icon; both were removed. |

---

## 14. Building, CI and releases

### 14.1 Local build

| Command | Result |
| --- | --- |
| `msbuild FruchtOase.sln /p:Configuration=Debug` | Debug build in `src\FruchtOase\bin\Debug\` |
| `msbuild FruchtOase.sln /p:Configuration=Release` | Release build in `src\FruchtOase\bin\Release\` |
| `msbuild FruchtOase.sln /p:Configuration=Release /p:PlatformTarget=x86` | 32-bit build (for the 32-bit Access engine) |

### 14.2 GitHub Actions

`.github/workflows/build.yml` runs on every push to `main`, on pull requests and on demand:

1. checks out the code on a `windows-latest` runner;
2. sets up MSBuild;
3. builds the Release configuration;
4. uploads `FruchtOase.exe` and `FruchtOase.exe.config` as the artifact **FruchtOase**.

The **Build** badge at the top of the README shows whether the last build passed.

### 14.3 Making a release (optional)

1. Update the version in `Properties/AssemblyInfo.cs` and add an entry to the [changelog](#20-changelog).
2. Commit and push; wait for the green build.
3. Download the artifact from the build run.
4. On GitHub: **Releases → Draft a new release**, tag e.g. `v2.0.0`, attach the zip, publish.

---

## 15. Testing

### 15.1 What was checked in 2026

During the refactor the code was compiled against the .NET Framework 4.8 reference assemblies with no warnings,
and an automated test harness (kept outside this repository) ran:

- **31 logic checks:** line totals, loose goods, commercial rounding (6,265 → 6,27), VAT rounding, empty invoice,
  invalid input rejected, number and money formatting, config parsing (defaults, `7,5`, invalid values,
  relative paths), and page counts (1, 25, 26 and 60 lines).
- **23 UI-flow checks** against the real windows with a fake in-memory repository: adding lines, removing the
  middle line (the 1.0 bug), removing all lines and adding again (the 1.0 bug), totals and VAT shown correctly,
  buttons enabled/disabled, new invoice, invoice counter advance, adding and renaming a product, the main window
  seeing the updated price list.
- **Rendering:** the invoice was drawn to images (single page and two pages) and checked visually. The picture
  in `docs/` comes from this step.

The Access database layer and physical printing need Windows and could not be checked by that harness.
Use the checklist below on Windows.

### 15.2 Manual test checklist (Windows)

- [ ] Delete `%LOCALAPPDATA%\FruchtOase\FruchtOase.accdb` if it exists, start the program → it opens with 10 sample products.
- [ ] Artikel verwalten: add "Mango" 4,50 → appears in the list; add "mango" → duplicate warning.
- [ ] Change "Mango" to 4,99 → saved; delete it → asks, then removed.
- [ ] Set next number to 100 → "Die nächste Rechnung erhält die Nummer 00100."; set it to 50 → warning appears.
- [ ] Main window shows "Rechnung Nr. 00100" (if 100 was kept).
- [ ] Add 3 × 10 kg Tomaten and 0 × 3,5 kg Bananen → totals match section 5.1.
- [ ] Remove the first line → only Bananen left, totals correct.
- [ ] Vorschau → preview looks right; close it → number unchanged, invoice still there.
- [ ] Drucken → Microsoft Print to PDF → PDF created; the form is empty and the number went up by one.
- [ ] Add 30 lines, print to PDF → 2 pages, "Fortsetzung auf Seite 2", totals only on page 2.
- [ ] Close the program with lines on screen → confirmation appears.
- [ ] Change `Company.Name` in `FruchtOase.exe.config` → the window title and the invoice use the new name.
- [ ] Set `VatRatePercent` to `abc` → clear configuration error at start.

---

## 16. Troubleshooting

| Problem | Cause | Solution |
| --- | --- | --- |
| "The 'Microsoft.ACE.OLEDB.12.0' provider is not registered on the local machine" or "Provider cannot be found" | Access Database Engine missing, or wrong bitness | Install the Access Database Engine 2016 Redistributable in the bitness named in the error message |
| The 64-bit engine installer refuses because 32-bit Office is installed | Office and the engine must match | Install the 32-bit engine and build with `/p:PlatformTarget=x86` (section 6.4) |
| "Die Datenbank konnte nicht geöffnet werden" and the file is locked | The database is open in Access or another copy of the program | Close Access and other copies; delete a leftover `FruchtOase.laccdb` lock file if no program is running |
| Build error "reference assemblies for .NETFramework,Version=v4.8 were not found" | 4.8 targeting pack missing | Install the ".NET Framework 4.8 targeting pack" in the Visual Studio Installer |
| Invoice prints on Letter paper / cut off | Printer default paper size | Choose A4 in the print dialog's printer settings |
| Wrong company details on the invoice | Edited `App.config` in the source folder, not the copy next to the exe | Edit `FruchtOase.exe.config` next to `FruchtOase.exe`, restart |
| Program looks blurry on a high-resolution screen | The program is not DPI-aware | Known limitation (section 18) |
| Need to start over | – | Close the program, delete `FruchtOase.accdb`, restart, set the invoice number again |

---

## 17. How to extend the project

| Task | Where to change |
| --- | --- |
| Change the VAT rate | `VatRatePercent` in the config; no code change |
| Add a new company detail (e.g. e-mail) | 1) property in `CompanyInfo`; 2) read it in `ShopSettings.FromAppSettings`; 3) add a `Row(...)` in `InvoiceRenderer.DrawSellerDetails`; 4) add the key to `App.config` |
| Move things on the invoice | Constants at the top of `InvoiceRenderer` (`TableTop`, `RowHeight`, `LogoSize`, …) in 1/100 inch; column shares in `GetColumnWidths` |
| Add a column to the invoice table | `GetColumnWidths`, the `alignRight` array and the two `DrawCells` calls in `DrawTable`; the grid columns in `MainForm.Designer.cs` for the screen |
| Change the logo or icon | Replace `Resources/logo.png` (square PNG) and `Resources/app.ico` |
| Use another database (SQLite, SQL Server, …) | Write a class that implements `IShopRepository` and create it in `Program.Main` instead of `AccessShopRepository` |
| Store printed invoices | Add a table (e.g. `Invoices`, `InvoiceLines`), extend `IShopRepository` with `SaveInvoice(Invoice)`, call it in `MainForm.CompleteInvoice` |
| Different VAT rates per product | Add a VAT rate to `Product` and `InvoiceLine`, group totals per rate in `Invoice`, print one VAT row per rate |
| Add unit tests | Create a test project (MSTest/NUnit/xUnit) that references `FruchtOase`; `Models` and `ShopSettings.FromAppSettings` need no UI or database |
| Translate the UI | Texts are in the `Designer.cs` files and in the message strings in `Forms/`; move them into `.resx` resource files per language |

Rules that keep the code clean:
- Keep `Models` free of UI, database and printing code.
- Never build SQL by joining strings with user input; always use parameters.
- Never put real company, bank or customer data into the repository.
- Dispose everything that holds a Windows or database resource.

---

## 18. Known limitations

- **One VAT rate for all products.** Fine for fruit and vegetables (all 7 %), but not for mixed goods.
- **Printed invoices are not archived.** German bookkeeping rules (GoBD) require keeping issued invoices for years.
  Until an archive exists, print a PDF copy of every invoice as well.
- **Customers are not saved;** the name and address are typed each time.
- **Prices are per kilogram only;** no prices per piece or per box.
- **Single user.** The database lives in each Windows user's profile. It can be moved to a shared folder with
  `DatabasePath`, but two people printing at the same moment could get the same invoice number.
- **Windows only,** and the Access Database Engine must be installed.
- **Not DPI-aware:** on high-resolution screens Windows scales the window, which can look slightly blurry.
- **No e-invoice formats** (XRechnung / ZUGFeRD).

---

## 19. Roadmap

1. Invoice archive: save every printed invoice (data + PDF) and allow reprinting.
2. Customer list with saved addresses.
3. Unit-test project in the repository, run by the CI workflow.
4. E-invoices (XRechnung / ZUGFeRD); German B2B businesses are gradually required to use them from 2025.
5. VAT rate per product.
6. Port to .NET 8 with SQLite, removing the need for the Access Database Engine.

---

## 20. Changelog

### 2.0.0 (September 2026): refactor

**Fixed**
- The running total was never reset, so the next invoice started with the previous invoice's amount.
- Deleting a line subtracted the amount of a different line; deleting the last line kept the old total.
- Opening the print preview used up an invoice number and cleared the invoice even when nothing was printed.
- Prices with cents could not be typed into the price list (only digits were allowed).
- Money used `double` (values like `10,700000000000001`); now `decimal` with commercial rounding.
- More than 16 lines ran over the footer; now automatic page breaks.
- Database connections, readers, fonts and images were never released.
- The installer put the database into *Program Files*, where normal users cannot write.

**Changed**
- Code split into `Configuration`, `Data`, `Models`, `Printing` and `Forms`; misspelled names fixed
  (`VegetablsShope` → `MainForm`, `Optione` → `ProductsForm`, `ProtectTable` → `Products`, …).
- Company, bank and tax details moved from code to `App.config` (placeholders in Git).
- Database created automatically in AppData; new schema with a unique product name and `CURRENCY` prices.
- New invoice layout: customer address, return-address line, seller details, zebra table, page numbers,
  delivery-date note.
- Separate **Vorschau** and **Drucken …** buttons; printer selection; PDF via Microsoft Print to PDF.
- Number fields instead of free text; the "0.5" button replaced by a decimal kg field.
- Products window: select a product to edit it, delete asks for confirmation, next invoice number can be set.
- Target framework .NET Framework 4.5 → 4.8; Visual Studio 2013 solution → Visual Studio 2019/2022 solution.
- Removed: InstallShield project, build output, `.suo`, signing key (`.pfx`), five copies of the database,
  the unused iTextSharp reference, a watermarked stock image, a third-party icon, and dead code.
- Added: README, this documentation, MIT license, `.gitignore`, `.gitattributes`, `.editorconfig`, CI build.

### 1.0 (October 2019): first version

- Invoice window with a product list, boxes, kilograms and a "0.5 kg" button.
- 7 % VAT and invoice total.
- Print preview and printing of an A4 invoice with the company letterhead.
- Options window to add, update and delete products.
- Access database with a product table and an invoice counter.
- InstallShield Express installer.

---

## 21. License and credits

- License: [MIT](../LICENSE). You may use, copy and change the code; keep the copyright notice.
- Author: Abdullah Darwish, 2019–2026.
- Logo and icon: original artwork created for this project in 2026.
- No third-party code or assets are included.
