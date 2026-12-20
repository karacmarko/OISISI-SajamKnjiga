# Sajam knjiga - Informacioni sistem 

Desktop informacioni sistem za upravljanje sajmom knjiga razvijen u C# / WPF okruženju uz primenu **MVC**, **Observer** i **DTO** obrazaca.

## Autor projekta
* **Marko Karać** (RA 14/2023) - samostalna izrada kompletnog projekta

## Struktura rešenja
* **`Core`** - model podataka (`Models`), serijalizacija u CSV (`Serialization`, `Storage`), pristup podacima (`DAO`), `Observer` šablon (`Observer`) i `MVC` kontroleri (`Controller`)
* **`ConsoleClient`** - konzolni klijent za testiranje CRUD operacija i prikaza entiteta
* **`WpfClient`** - grafički korisnički interfejs (`MainWindow`, dijalozi u `View` i `DTO` klase)

## Implementirane funkcionalnosti

### KT1 (8.1 - 8.4)
* Model podataka za sve entitete (`Posetilac`, `Autor`, `Knjiga`, `Kupovina`, `Izdavac`, `Adresa`)
* CSV serijalizacija i deserijalizacija sa nezavisnim putanjama (`Path.DirectorySeparatorChar`)
* CRUD operacije i prikaz svih entiteta u konzoli

### KT2 (8.5 - 8.12)
* **8.5** Glavni prozor sa tabovima `Posetioci`, `Autori`, `Knjige`
* **8.6** `Menu Bar` (`File` -> `New`, `Save`, `Open` [Posetioci, Knjige, Autori, Izdavači], `Close`; `Edit` -> `Edit`, `Delete`; `Help` -> `About`)
* **8.7** `Toolbar` sa ikonicama, tooltip-ovima i poljem za pretragu
* **8.8** `Status Bar` sa nazivom aplikacije, aktivnim tabom i trenutnim vremenom/datumom
* **8.9** Tabelarni prikaz posetilaca, autora i knjiga preko DTO klasa i `Observer` šablona
* **8.10** Modalni dijalozi za dodavanje posetioca, autora i knjige sa validacijom unosa
* **8.11** Modalni dijalozi za izmenu posetioca, autora i knjige sa validacijom unosa
* **8.12** Brisanje označenog entiteta uz potvrdni dijalog i proveru referencijalnih zavisnosti
* Prozor za upravljanje izdavačima (`IzdavaciWindow`)