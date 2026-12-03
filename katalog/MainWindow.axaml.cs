using Avalonia.Controls;

namespace katalog;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowListScreen();
    }

    private void ShowListScreen()
    {
        var listView = new ItemListView();
        listView.DetailsRequested += ShowDetailsScreen;
        listView.AddRequested += ShowAddScreen;
        ScreenHost.Content = listView;
    }

    private void ShowDetailsScreen(CatalogItem item)
    {
        var detailsView = new ItemDetailsView(item);
        detailsView.BackRequested += ShowListScreen;
        ScreenHost.Content = detailsView;
    }

    private void ShowAddScreen()
    {
        var addView = new AddItemView();
        addView.ItemSaved += ShowListScreen;
        addView.CancelRequested += ShowListScreen;
        ScreenHost.Content = addView;
    }
}
