using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class AddItemView : UserControl
{
    public event Action? ItemSaved;
    public event Action? CancelRequested;

    public AddItemView()
    {
        InitializeComponent();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (!TryBuildItem(out var item, out var error))
        {
            ErrorText.Text = error;
            return;
        }

        CatalogStorage.AppendItem(item!);
        ItemSaved?.Invoke();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        CancelRequested?.Invoke();
    }

    private bool TryBuildItem(out CatalogItem? item, out string error)
    {
        item = null;
        if (!TryReadTitle(out var title, out error))
            return false;
        if (!TryReadNumber(YearInput.Text, 1888, 2100, "Podaj poprawny rok wydania (1888–2100).", out var year, out error))
            return false;
        if (!TryReadNumber(RatingInput.Text, 1, 10, "Podaj ocenę jako liczbę całkowitą od 1 do 10.", out var rating, out error))
            return false;

        item = new CatalogItem(title, year, rating);
        return true;
    }

    private bool TryReadTitle(out string title, out string error)
    {
        title = (TitleInput.Text ?? string.Empty).Trim();
        error = string.Empty;

        if (string.IsNullOrEmpty(title))
        {
            error = "Wpisz tytuł pozycji.";
            return false;
        }

        if (title.Contains(';'))
        {
            error = "Tytuł nie może zawierać średnika (;).";
            return false;
        }

        return true;
    }

    private static bool TryReadNumber(string? text, int min, int max, string message, out int value, out string error)
    {
        error = string.Empty;
        if (!int.TryParse((text ?? string.Empty).Trim(), out value) || value < min || value > max)
        {
            error = message;
            return false;
        }

        return true;
    }
}
