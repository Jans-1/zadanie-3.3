using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class ItemDetailsView : UserControl
{
    public event Action? BackRequested;

    public ItemDetailsView(CatalogItem item)
    {
        InitializeComponent();
        ShowItem(item);
    }

    private void ShowItem(CatalogItem item)
    {
        TitleText.Text = item.Title;
        YearText.Text = item.Year.ToString();
        RatingText.Text = $"{item.Rating} / 10";

        string summary;
        if (item.Rating >= 9)
        {
            summary = "Ulubiona pozycja — zdecydowanie warta polecenia.";
        }
        else if (item.Rating >= 7)
        {
            summary = "Bardzo dobra pozycja w katalogu.";
        }
        else if (item.Rating >= 5)
        {
            summary = "Przeciętna pozycja, do obejrzenia raz.";
        }
        else
        {
            summary = "Słabsza ocena — raczej nie wrócę do tej pozycji.";
        }

        SummaryText.Text = summary;
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        BackRequested?.Invoke();
    }
}
