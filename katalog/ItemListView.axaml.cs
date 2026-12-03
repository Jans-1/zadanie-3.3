using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class ItemListView : UserControl
{
    private List<CatalogItem> _items = new();

    public event Action<CatalogItem>? DetailsRequested;
    public event Action? AddRequested;

    public ItemListView()
    {
        InitializeComponent();
        LoadList();
    }

    public void LoadList()
    {
        _items = CatalogStorage.LoadItems();
        ItemsList.Items.Clear();

        foreach (var item in _items)
        {
            ItemsList.Items.Add(item.FormatListEntry());
        }

        StatusText.Text = _items.Count == 0
            ? "Brak pozycji w pliku dane/pozycje.txt."
            : $"Wczytano pozycji: {_items.Count}.";
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        var index = ItemsList.SelectedIndex;
        if (index < 0 || index >= _items.Count)
        {
            StatusText.Text = "Wybierz najpierw pozycję z listy.";
            return;
        }

        DetailsRequested?.Invoke(_items[index]);
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        AddRequested?.Invoke();
    }

    private void OnRefreshClick(object? sender, RoutedEventArgs e)
    {
        LoadList();
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines("dane/pozycje.txt");
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }
}
