# FastighetsFix

En webbapplikation för felanmälningar i bostadsfastigheter, byggd med ASP.NET Core, Blazor och MySQL.

Projektets mål är att göra det enklare för hyresgäster att anmäla problem, för tekniker att hantera arbetet och för administratörer att få en överblick.

## Om projektet

Jag utvecklar FastighetsFix som ett eget portfolio- och lärandeprojekt under min utbildning till .NET-utvecklare, inför LIA.

Projektet ger mig praktisk erfarenhet av att bygga en applikation från databas och backend till användargränssnitt. Jag arbetar stegvis med funktioner i separata Git-grenar och sammanför ändringarna genom pull requests.

**Status:** Under utveckling. Datamodellen och grunden för registrering, inloggning och behörigheter är implementerade. Nästa fokus är själva hanteringen av felanmälningar.

## Implementerat hittills

### Databas och datamodell

- Datamodell för fastigheter, lägenheter och felanmälningar.
- Stöd i datamodellen för kommentarer och statushistorik.
- Databasrelationer och migrationer med Entity Framework Core.
- Roller och demodata för lokal utveckling.

### Konton och behörigheter

- Registrering, inloggning och profilvisning i Blazor.
- Kontohantering och lösenordshashning med ASP.NET Core Identity.
- Tre roller: hyresgäst, tekniker och administratör.
- Rollskyddade API-endpoints och tester för åtkomstkontroll.
- Nya användare tilldelas rollen hyresgäst av backend.

### Inloggningssessioner

- Inloggningen behålls vid omladdning av sidan med hjälp av en skyddad cookie.
- Access- och refresh-token lagras på Web-servern.
- Automatisk förnyelse av access-token.
- Utloggning med återkallning av användarens befintliga token.

Sessionerna lagras för närvarande i serverns minne. De har en maximal livstid på sju dagar och försvinner om Web-servern startas om.

## Tekniker

| Område | Teknik |
| --- | --- |
| Språk | C# |
| Plattform | .NET 10 |
| Backend | ASP.NET Core Minimal API |
| Gränssnitt | Blazor med Interactive Server |
| Databas | MySQL |
| Databasåtkomst | Entity Framework Core |
| Kontohantering | ASP.NET Core Identity |
| Versionshantering | Git och GitHub |

## Projektstruktur

Projektet är uppdelat i flera lager med olika ansvar:

- **Domain:** Entiteterna som beskriver exempelvis fastigheter och felanmälningar.
- **Application:** Gränssnitt och modeller för applikationens funktioner.
- **Infrastructure:** Databasåtkomst och implementation av kontohantering.
- **Api:** HTTP-endpoints för kommunikationen med backend.
- **Web:** Användargränssnittet i Blazor.
- **Tests:** Tester, bland annat för rollbaserad åtkomst.

Web-projektet kommunicerar med backend genom API-anrop.

## Planerad vidareutveckling

- Skapa och visa felanmälningar i gränssnittet.
- Låta hyresgäster följa sina egna ärenden.
- Tilldela ärenden till tekniker.
- Uppdatera status och lägga till kommentarer.
- Utveckla administratörens överblick.
- Utöka testningen när fler funktioner tillkommer.

## Lokal utveckling

Projektet kräver .NET 10 SDK och MySQL. Både API-projektet och Web-projektet behöver köras.

Databasanslutning och lösenord för demokonton konfigureras lokalt med .NET User Secrets. Dessa uppgifter ska inte sparas i Git.

Projektet är ännu inte publicerat som en tillgänglig webbdemo.
