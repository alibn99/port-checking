using System.Windows;
using PortChcker.App.ViewModels;

namespace PortChcker.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    public MainWindow(MainViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnLoaded;

        if (DataContext is MainViewModel viewModel)
        {
            await viewModel.RefreshAsync();
        }
    }
}
