# Lab 11 — rozwiązanie dla prowadzącego

Katalog zawiera referencyjny workflow przygotowujący samodzielne paczki gry dla Windows x64 i Linux x64. Workflow zakłada, że ukończony projekt z laboratorium 10 znajduje się pod ścieżką:

`src/Wpr.Lab10.Bestiary/Wpr.Lab10.Bestiary.csproj`

Jeżeli projekt znajduje się gdzie indziej, zmień `PROJECT_PATH` w pliku workflow. Po ręcznym uruchomieniu albo pushu do `main` na stronie runu pojawią się dwa artefakty ZIP:

- `bestiary-windows-x64-<sha>` — zawiera plik `.exe`,
- `bestiary-linux-x64-<sha>` — zawiera plik wykonywalny dla Linuksa.

Obie paczki są self-contained, więc odbiorca nie musi instalować .NET Runtime.

