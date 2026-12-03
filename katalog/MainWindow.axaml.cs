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
        ScreenHost.Content = new ItemListView();
    }
}
