# Acceptansbedömning: Snooker Tournament API

**Datum:** 2026-12-21
**Testresultat som ligger till grund:** `dotnet test`: 27 av 27 gröna (13 enhetstester, 14 integrationstester). Testfallen TC-01 till TC-24 finns i [TestPlan.md](TestPlan.md).

## Bedömning per krav

| Krav | Resultat | Kommentar |
|---|---|---|
| KRAV-01 Registrera spelare | Godkänd | Spelare registreras (TC-01, 201). Dubblett-e-post nekas med 409 (TC-02, TC-03 till TC-05). Felet i [Felrapport.md](Felrapport.md) är åtgärdat. Hela flödet skapa, anmäl, lista testas i TC-24. |
| KRAV-02 Visa spelare | Godkänd | Hämta alla spelare fungerar (TC-19). Hämta en spelare på Id fungerar (TC-01) och okänt Id ger 404 (TC-06). |
| KRAV-03 Anmälan till turnering | Godkänd | Registrerad spelare anmäls (TC-07, 200) och syns i deltagarlistan. Oregistrerad spelare nekas med 404 (TC-08) och av enhetstestet TC-23. Gränsen 15 tillåts (TC-09). |
| KRAV-04 Dubbelanmälan | Godkänd | Samma spelare två gånger ger 409 (TC-10). Enhetstestet TC-11 bekräftar att ingen rad sparas. |
| KRAV-05 Max 16 deltagare | Godkänd | 17:e spelaren nekas med 409 (TC-12). Enhetstestet TC-13 kontrollerar att en full turnering inte tar emot fler. |
| KRAV-06 Visa deltagare | Godkänd | Deltagarlistan innehåller den anmälda spelaren (TC-07). Testet täcker ett fall: en turnering med en deltagare. |
| KRAV-07 Lottning | Godkänd | 8 och 16 spelare paras, varje spelare en gång (TC-15). 0, 1, 7 och 9 spelare nekas (TC-16, TC-17). 8 spelare ger 4 matcher (TC-18). |

## Sammanfattande bedömning

Systemet uppfyller alla sju krav (KRAV-01 till KRAV-07) enligt testerna. Testerna körs mot SQLite, och appen har startat mot SQL Server (databasen skapades vid körning).

**Kan systemet godkännas?** Ja, enligt kravspecifikationen.

## Kända begränsningar

- **Samtidiga anmälningar:** Två anmälningar samtidigt kan överskrida 16. Det är inte testat, och det påverkar KRAV-05 i teorin.
- **Lottning två gånger:** En turnering kan lottas flera gånger. Kravet nämner inte detta.
- **Slumpen i lottningen:** Testerna kontrollerar att paren är korrekta, inte ordningen.
