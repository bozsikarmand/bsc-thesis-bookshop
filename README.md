**English** · [Magyar](README.hu.md)

# BSc thesis: bookshop system

My BSc thesis at the University of Szeged, written in Hungarian in 2018–2019. Its title is *Könyvesbolti rendszer elemzése, digitális alapokra helyezése, új implementáció készítése C# nyelven, SQL adatbázis felhasználásával* (Analysis and digitisation of a bookshop system, with a new implementation in C# using an SQL database).

This repository holds the thesis document, the source code and the database backups from the working period. The packaged implementation that was handed in is in a separate repository: **bsc-thesis-implementation** ([GitHub](https://github.com/bozsikarmand/bsc-thesis-implementation) · [GitLab](https://gitlab.com/bozsikarmand/bsc-thesis-implementation)).

## What the thesis covers

- Analysis of the existing bookshop system with physical and logical data flow diagrams.
- Design of the new system using the SSADM method: requirements, data flow diagrams, entity model, entity-relationship diagram and its relational schema, normalisation, entity-event and role-function matrices, table designs.
- Implementation of a Windows desktop application, its main components and the database access through LINQ to SQL.
- Testing and plans for further development.

## The application

A WPF desktop application for customers and administrators.

- Splash screen, login with role check, registration, forgotten password by e-mail, password change.
- Customer side: user data, latest books, recommended books based on the user's interests, purchase history, order with a PDF e-invoice, contact form.
- Administrator side: management of books, authors and users (including adding administrators), and charts on the main window.
- Passwords are hashed with BCrypt.

## Layout

```
Szakdolgozat/      thesis document (.docx; earlier PDF versions, proofread versions),
                   screenshots (Kepek/), use case and data model diagrams (UseCase/, ArgoUML .zargo)
Implementacio/     Visual Studio 2017 solution: WPF application and a unit test project
  .../FelhasznaltForrasok/FelhasznaltForrasok.md   sources and licences used
Adatbazis/         SQL Server backups (.bak) dated February–May 2019
```

The most recently updated thesis text (June 2019) is `Szakdolgozat/Jelenlegi/0519/szakdolgozatSZTEBozsikArmandViktor.docx`.

## Tech

- C#, WPF, .NET Framework 4.6.1, Visual Studio 2017.
- Microsoft SQL Server 2017, LINQ to SQL (`AdatbazisOsztaly.dbml`).
- NuGet packages: BCrypt.Net-Next 3.1.3, Extended WPF Toolkit 3.5.0, FontAwesome.WPF 4.7.0.9, iTextSharp 5.5.13, LiveCharts and LiveCharts.Wpf 0.9.7.
- Unit test project with the MSTest framework.

## How to run

1. On Windows, restore one of the backups in `Adatbazis/` (the latest is `0514.bak`) to a local SQL Server instance as a database named `KONYVESBOLT`. The connection string in `App.config` uses the default local instance (`Data Source=.`) with Windows authentication.
2. Open `Implementacio/Szakdolgozat_Implementacio_BozsikArmandViktor/Szakdolgozat_Implementacio_BozsikArmandViktor.sln` in Visual Studio, restore the NuGet packages, then build and run.
3. The e-mail features (forgotten password, contact form, e-invoice) use SMTP settings written into the code-behind files. Replace them with your own before use.
4. Interface language: Hungarian (the original) or English. By default the application follows the Windows display language: Hungarian on a Hungarian Windows, English otherwise. To force a language, start it with `--lang hu` or `--lang en`, or set `UiLanguage` to `hu` or `en` in `App.config`. The command-line switch wins over the setting.

This has not been re-tested recently.

## Test data

The user records in the database were generated with the [Fake Name Generator](https://www.fakenamegenerator.com/) and are not real people. Fake Name Generator identities are dual-licensed under the GNU GPLv3 and CC BY-SA 3.0 US and require attribution. Details are in `FelhasznaltForrasok.md`.

## Status

Finished in 2019. Kept for reference and not maintained.

- The interface is in Hungarian (the original texts, written without accents, as in the code) and English. The texts are in `Properties/Strings.resx` (Hungarian, neutral) and `Properties/Strings.en.resx` (English). The e-mails and the PDF e-invoice stay in Hungarian.
- The English interface was added in December 2026 and has only been compiled, not run; see "How to run".
- There is no live demo, and no demo login is documented; running it needs
  Windows, SQL Server and Visual Studio, as described above.

## Licence

No licence file is included. All rights reserved. Third-party packages and the generated test data are under their own licences.

## Author

Armand Viktor Bozsik
