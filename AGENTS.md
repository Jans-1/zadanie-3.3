# Katalog — zasady projektu

- Interfejs (etykiety, przyciski, komunikaty) wyłącznie po polsku; nazwy plików, klas, metod i zmiennych po angielsku.
- Jeden ekran to jeden plik `.axaml` i jeden plik `.axaml.cs`.
- Wszystko piszemy wprost w kodzie `.axaml.cs` — bez `{Binding}` i bez MVVM.
- Nie dodawaj do `katalog.csproj` żadnych nowych pakietów ani bibliotek ponad to, co jest w szablonie.
- Dane wczytujemy i dopisujemy wyłącznie w pliku `dane/pozycje.txt` w formacie `tytuł;rok;ocena`.
- Wszystkie pliki zapisuj w UTF-8.
- Modyfikuj wyłącznie pliki ekranu z aktualnego zadania, `CatalogStorage.cs` (jeśli trzeba) oraz `MainWindow.axaml.cs` do przełączania ekranów; nie ruszaj `App.axaml`, `Program.cs` ani `katalog.csproj`.
- Każda metoda w plikach `.cs` ma mieć maksymalnie 20 linii; dłuższą logikę rozbij na osobne metody.
