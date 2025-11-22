using System.Collections.Specialized;
using Avalonia.Controls;
using Avalonia.Threading;
using HostFileManager.Models;
using HostFileManager.ViewModels;

namespace HostFileManager.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, System.EventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            viewModel.HostEntries.CollectionChanged += OnHostEntriesChanged;
        }
    }

    private void OnHostEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems?.Count > 0)
        {
            if (DataContext is MainViewModel viewModel)
            {
                // This is required to make the DataGrid aware of the new item,
                // as it's bound to a filtered IEnumerable property.
                viewModel.UpdateList();

                var newItem = e.NewItems[0] as HostEntry;
                if (newItem != null)
                {
                    // Defer scrolling and selection until after the layout has been updated.
                    Dispatcher.UIThread.Post(() =>
                    {
                        var dataGrid = this.FindControl<DataGrid>("HostEntriesGrid");
                        if (dataGrid != null)
                        {
                            dataGrid.ScrollIntoView(newItem, null);
                            dataGrid.SelectedItem = newItem;
                        }
                    }, DispatcherPriority.Loaded);
                }
            }
        }
    }
}
