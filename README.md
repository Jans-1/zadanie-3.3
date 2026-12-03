# Katalog filmów (Zadanie 3.3)

Prosta aplikacja desktopowa w Avalonii (.NET) do przeglądania i dodawania pozycji z pliku tekstowego `katalog/dane/pozycje.txt` (format `tytuł;rok;ocena`, kodowanie UTF-8).

Aplikacja ma trzy ekrany przełączane w jednym oknie (`MainWindow`):
- lista pozycji (`ItemListView`) wraz z ręcznie dodanym przyciskiem **Policz**,
- szczegóły wybranej pozycji (`ItemDetailsView`),
- formularz dodawania nowej pozycji (`AddItemView`).

## Uruchomienie

```bash
cd katalog
dotnet run
```

## Sprawdzanie pliku reguł `AGENTS.md` w świeżych sesjach

- Liczba reguł złamanych przy pierwszym sprawdzeniu świeżą sesją (ekran szczegółów): **2**
- Liczba reguł złamanych przy ostatnim sprawdzeniu świeżą sesją (ekran dodawania, po poprawieniu `AGENTS.md`): **0**

Przy pierwszym sprawdzeniu (drugi ekran) nie zadziałały dwie zbyt ogólne zasady:
1. „Nie zmieniaj niepotrzebnie innych plików” — agent dodatkowo zmodyfikował `App.axaml`, dodając styl dla przycisków. Po przepisaniu reguły na konkretną listę plików, których nie wolno dotykać (`App.axaml`, `Program.cs`, `katalog.csproj`), przy trzecim ekranie te pliki pozostały nietknięte.
2. „Krótkie metody, żeby kod był czytelny” — metoda `ShowItem` w `ItemDetailsView.axaml.cs` przekroczyła 20 linii. Po zamianie na twardy limit maksymalnie 20 linii na metodę wszystkie nowe metody przy trzecim ekranie były krótkie i rozbite na pomocnicze.

## Plik reguł w moim edytorze (Google Antigravity)

- **Nazwa pliku i lokalizacja:** `AGENTS.md` lub `GEMINI.md` w katalogu głównym repozytorium/projektu (ewentualnie `.agents/AGENTS.md` lub `.agents/GEMINI.md`). Można też trzymać osobne pliki reguł jako `*.md` w folderze `.agents/rules/` (wcześniej `.agent/rules/`), a reguły globalne w `~/.gemini/AGENTS.md` (lub `~/.gemini/GEMINI.md` i `~/.gemini/config/rules/*.md`).
- **Czy czyta `AGENTS.md`:** Tak — Google Antigravity obsługuje standard `AGENTS.md` i automatycznie dołącza jego zawartość do kontekstu zapytań.
- **Dokumentacja:** https://antigravity.google/docs/rules
- **Data sprawdzenia:** 2026-12-03
