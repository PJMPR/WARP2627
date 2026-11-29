# Lab 09 — rozwiązanie docelowe

Kompletne rozwiązanie live codingu: kreator bohatera RPG zbudowany krok po kroku za pomocą `Spectre.Console`.

Program pokazuje:

- `Ask`, `SelectionPrompt` i `MultiSelectionPrompt`,
- kolorowy markup i bezpieczne `Markup.Escape`,
- panel podsumowania bohatera,
- tabelę statystyk,
- wykres słupkowy,
- pasek postępu tworzenia postaci,
- odczyt przeciwników z pliku CSV przez `CsvHelper`,
- kolorowe karty przeciwników generowane na podstawie danych zewnętrznych.

```powershell
dotnet restore
dotnet run --project "src/Wpr.Lab09.RogueScreen/Wpr.Lab09.RogueScreen.csproj"
```

Projekt docelowy służy do porównania po zakończeniu zajęć. W czasie live codingu kod powstaje małymi krokami w projekcie startowym.
