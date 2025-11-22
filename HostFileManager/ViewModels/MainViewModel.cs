using System.Collections.ObjectModel;
using System.Reactive;
using HostFileManager.Models;
using HostFileManager.Services;
using HostFileManager.Views;
using ReactiveUI;

namespace HostFileManager.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly HostFileService _service;

    // The collection bound to the DataGrid
    public ObservableCollection<HostEntry> HostEntries { get; } = new();

    // Commands for buttons
    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> AddCommand { get; }
    public ReactiveCommand<Unit, Unit> PreviewCommand { get; }

    public MainViewModel()
    {
        _service = new HostFileService();

        // Load data immediately
        LoadData();

        // Initialize commands
        SaveCommand = ReactiveCommand.Create(SaveData);
        AddCommand = ReactiveCommand.Create(AddRow);
        PreviewCommand = ReactiveCommand.Create(ShowPreview);
    }

    private void ShowPreview()
    {
        // 1. Generate the text using the refactored service
        string content = _service.GenerateHostFileContent(HostEntries);
        // 2. Create the ViewModel
        var previewVm = new PreviewWindowViewModel(content);

        // 3. Create the window, passing the ViewModel
        var previewWindow = new PreviewWindow(previewVm);

        previewWindow.Show();
    }

    private void LoadData()
    {
        HostEntries.Clear();
        var data = _service.LoadHosts();
        foreach (var item in data)
        {
            HostEntries.Add(item);
        }
    }

    private void AddRow()
    {
        HostEntries.Add(new HostEntry
        {
            LineNumber = HostEntries.Count + 1,
            IsActive = true,
            IpAddress = "127.0.0.1",
            HostNames = "new-entry.local"
        });
    }

    private void SaveData()
    {
        try
        {
            _service.SaveHosts(HostEntries);
            // In a real app, you would show a "Success" dialog here
        }
        catch (System.UnauthorizedAccessException)
        {
            // In a real app, show a "Run as Admin" error dialog here
            System.Diagnostics.Debug.WriteLine("Error: Access Denied. Run as Administrator.");
        }
    }
}