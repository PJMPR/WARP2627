# Propozycje laboratoriów 08–15

## Założenia organizacyjne

- Laboratorium 07 było prowadzone w formule live coding i dotyczyło GitHub Actions.
- Od laboratorium 08 spotkania prowadzone przeplatają się z pracą samodzielną.
- Każde laboratorium samodzielne wykorzystuje tematykę poprzedniego spotkania.
- Laboratorium 15 jest projektem końcowym.
- W całym cyklu zachowana zostaje przybliżona równowaga między zajęciami prowadzonymi i samodzielnymi.

## Proponowany układ

| Laboratorium | Forma | Temat |
|---|---|---|
| 08 | Praca samodzielna | Rozbudowa workflow GitHub Actions |
| 09 | Live coding | NuGet — korzystanie z paczek i tworzenie własnej paczki |
| 10 | Praca samodzielna | Własna paczka NuGet i aplikacja kliencka |
| 11 | Live coding | Powrót do GitHub Actions — artefakty gry dla Windows i Linux |
| 12 | Praca samodzielna | Aplikacja korzystająca z API |
| 13 | Live coding | Podstawy Dockera |
| 14 | Praca samodzielna | Konteneryzacja i integracja projektu |
| 15 | Projekt końcowy | Projekt zespołowy |

## 08. Rozbudowa GitHub Actions — praca samodzielna

Studenci wykorzystują workflow przygotowany podczas laboratorium 07 i samodzielnie go rozbudowują.

### Zakres

- analiza istniejącego pliku workflow,
- dodanie nowego kroku lub zadania,
- uruchamianie workflow dla `push` i Pull Requesta,
- celowe wywołanie błędu,
- znalezienie przyczyny błędu w logach,
- poprawienie workflow,
- opisanie automatycznych kontroli w README,
- opcjonalne dodanie statusu workflow do README.

### Możliwe poziomy trudności

- podstawowy: uruchomienie prostego skryptu,
- średni: sprawdzenie struktury projektu lub formatowania,
- rozszerzony: przygotowanie artefaktu albo automatyczna publikacja strony.

## 09. NuGet — korzystanie z paczek i tworzenie własnej paczki — live coding

Prowadzący wspólnie ze studentami pokazuje pełny cykl pracy z paczkami NuGet: od dodania gotowej zależności do projektu, przez analizę konfiguracji i wersji, aż po zbudowanie własnej paczki i użycie jej w osobnej aplikacji.

### Zakres

- rola NuGeta i repozytorium `nuget.org`,
- wyszukiwanie i ocena paczek,
- dodawanie, aktualizowanie i usuwanie zależności poleceniami `dotnet add package` i `dotnet remove package`,
- analiza wpisów `PackageReference` w pliku projektu,
- odtwarzanie zależności za pomocą `dotnet restore`,
- wersjonowanie paczek i zależności przechodnie,
- utworzenie biblioteki klas przeznaczonej do dystrybucji,
- uzupełnienie metadanych paczki w pliku projektu,
- zbudowanie paczki poleceniem `dotnet pack`,
- utworzenie lokalnego źródła NuGet i instalacja własnej paczki w osobnej aplikacji,
- diagnozowanie typowych problemów z wersją, źródłem lub odtwarzaniem paczki.

### Rezultat

Powstaje prosta biblioteka spakowana do pliku `.nupkg` oraz aplikacja kliencka, która korzysta z niej przez lokalne źródło NuGet.

## 10. Własna paczka NuGet i aplikacja kliencka — praca samodzielna

Studenci wykorzystują materiał z laboratorium 09, samodzielnie przygotowując niewielką bibliotekę, publikując ją w lokalnym źródle NuGet i wykorzystując w oddzielnej aplikacji klienckiej. Biblioteka może dotyczyć np. walidacji danych, formatowania tekstu, prostych obliczeń, konwersji jednostek albo generowania identyfikatorów.

### Minimalne wymagania

1. Utworzenie biblioteki klas z publicznym API i co najmniej kilkoma sensownymi metodami.
2. Dodanie do biblioteki co najmniej jednej zewnętrznej paczki NuGet i uzasadnienie jej wyboru.
3. Uzupełnienie metadanych własnej paczki, w tym nazwy, wersji, autora i opisu.
4. Zbudowanie biblioteki poleceniem `dotnet pack`.
5. Przygotowanie lokalnego źródła NuGet i dodanie do niego pliku `.nupkg`.
6. Utworzenie osobnej aplikacji klienckiej i zainstalowanie w niej własnej paczki.
7. Zaprezentowanie działania biblioteki oraz obsłużenie niepoprawnych danych wejściowych.
8. Zwiększenie numeru wersji, ponowne zbudowanie paczki i zaktualizowanie jej w aplikacji klienckiej.
9. Opisanie budowania, instalowania i używania paczki w README.
10. Wykonanie pracy na osobnym branchu i przygotowanie Pull Requesta.

### Zadanie dodatkowe

Dodanie testów jednostkowych biblioteki albo skonfigurowanie GitHub Actions tak, aby automatycznie budował paczkę jako artefakt workflow. Publikowanie paczki w publicznym repozytorium nie jest wymagane.

## 11. Powrót do GitHub Actions — artefakty gry — live coding

Prowadzący wspólnie ze studentami wraca do workflow GitHub Actions i przygotowuje ukończoną grę z poprzednich laboratoriów do pobrania przez użytkownika.

### Zakres

- różnica między `dotnet build` i `dotnet publish`,
- publikacja self-contained dla wybranego Runtime Identifier,
- zachowanie plików danych CSV oraz obrazów w katalogu publikacji,
- przygotowanie paczek dla `win-x64` i `linux-x64`,
- użycie matrix strategy bez duplikowania jobów,
- wysyłanie katalogu publikacji przez `actions/upload-artifact`,
- nazwy artefaktów zawierające platformę i SHA commita,
- pobranie ZIP-a ze strony uruchomienia workflow,
- uruchomienie gry poza repozytorium, bez zainstalowanego .NET Runtime,
- rozróżnienie artefaktu workflow, deploymentu i GitHub Release.

### Rezultat

Każde zielone uruchomienie workflow udostępnia dwie gotowe paczki gry: dla Windows x64 i Linux x64.

## 12. Aplikacja korzystająca z API — praca samodzielna

Studenci przygotowują aplikację korzystającą z wybranego publicznego API, np. wyszukiwarkę państw, katalog książek, przeglądarkę postaci albo aplikację z kursami walut.

### Minimalne wymagania

- pobranie danych z API,
- czytelna prezentacja wyników,
- wyszukiwanie albo filtrowanie,
- obsługa ładowania,
- obsługa błędu i braku wyników,
- zapis wybranych lub ulubionych elementów w `localStorage`,
- instrukcja uruchomienia w README,
- praca na branchu i przygotowanie Pull Requesta.

## 13. Podstawy Dockera — live coding

Laboratorium stanowi praktyczne wprowadzenie do konteneryzacji.

### Zakres

- różnica między obrazem a kontenerem,
- pobranie obrazu poleceniem `docker pull`,
- uruchomienie kontenera za pomocą `docker run`,
- podstawowe użycie `docker ps`, `docker stop` i `docker logs`,
- mapowanie portów,
- uruchomienie gotowego obrazu Nginx,
- przygotowanie prostego `Dockerfile`,
- budowanie własnego obrazu,
- przygotowanie `.dockerignore`,
- krótkie wprowadzenie do Docker Compose.

### Rezultat

Aplikacja WWW wykonana podczas wcześniejszych laboratoriów zostaje uruchomiona w kontenerze.

## 14. Konteneryzacja i integracja projektu — praca samodzielna

Studenci samodzielnie przygotowują aplikację z laboratorium 12 do uruchomienia w Dockerze.

### Minimalne wymagania

1. Przygotowanie pliku `Dockerfile`.
2. Przygotowanie pliku `.dockerignore`.
3. Zbudowanie własnego obrazu.
4. Uruchomienie kontenera z mapowaniem portu.
5. Sprawdzenie działania aplikacji i logów kontenera.
6. Dodanie prostego pliku `compose.yaml`.
7. Opisanie sposobu uruchomienia w README.
8. Wykonanie pracy na osobnym branchu.
9. Przygotowanie Pull Requesta.
10. Przeprowadzenie wzajemnego code review.

### Zadanie dodatkowe

Rozszerzenie GitHub Actions o automatyczne sprawdzenie, czy obraz Dockera poprawnie się buduje. Publikowanie obrazu w rejestrze nie jest wymagane.

## 15. Projekt końcowy

Studenci realizują projekt zespołowy wykorzystujący umiejętności zdobyte podczas całego cyklu laboratoriów.

### Oczekiwane elementy

- opis wymagań za pomocą Issues,
- podział pracy w zespole,
- praca na branchach,
- Pull Requesty i code review,
- interfejs HTML, CSS i JavaScript,
- wykorzystanie danych lokalnych lub API,
- automatyzacja w GitHub Actions,
- konteneryzacja aplikacji,
- dokumentacja w README,
- prezentacja rezultatu i krótka retrospektywa.

## Rytm zajęć

```text
07 GitHub Actions — live coding
        ↓
08 GitHub Actions — praktyka samodzielna

09 Paczki NuGet — live coding
        ↓
10 Własna paczka NuGet i aplikacja kliencka — praktyka samodzielna

11 Artefakty gry w GitHub Actions — live coding
        ↓
12 Aplikacja z API — praktyka samodzielna

13 Docker — live coding
        ↓
14 Konteneryzacja i integracja — praktyka samodzielna
        ↓
15 Projekt końcowy
```
