# Lab 10 — projekt startowy

Projekt startowy do tutorialu o przerabianiu planszy znakowej na planszę `Spectre.Console.Canvas`.

Kod jest podzielony obiektowo na `Program`, `Game`, `MonsterLoader` i `MapRenderer`.

Program wczytuje potwory z `Data/monsters.csv`, pokazuje ich pozycje na planszy znakowej i pozwala poruszać graczem.

Wersja startowa korzysta z `Spectre.Console` i `CsvHelper`. W tutorialu student doda `Spectre.Console.ImageSharp`, a następnie zastąpi metodę rysującą wersją opartą na `Canvas`.
