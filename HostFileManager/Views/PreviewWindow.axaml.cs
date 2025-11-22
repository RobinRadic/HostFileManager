using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using HostFileManager.ViewModels;

namespace HostFileManager.Views;

public partial class PreviewWindow : Window
{
    // Update constructor to take the ViewModel
    public PreviewWindow(PreviewWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}