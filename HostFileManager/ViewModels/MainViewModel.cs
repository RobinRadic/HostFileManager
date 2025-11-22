using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using HostFileManager.Models;
using HostFileManager.Services;
using HostFileManager.Views;
using ReactiveUI;

namespace HostFileManager.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly HostFileService _service;
    private HostEntry? _selectedHostEntry;

    public ObservableCollection<HostEntry> HostEntries { get; } = new();

    public IEnumerable<HostEntry> VisibleHostEntries => HostEntries.Where(e => !e.IsBlank);

    public HostEntry? SelectedHostEntry
    {
        get => _selectedHostEntry;
        set => this.RaiseAndSetIfChanged(ref _selectedHostEntry, value);
    }

    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> AddCommand { get; }
    public ReactiveCommand<Unit, Unit> RemoveCommand { get; }
    public ReactiveCommand<Unit, Unit> PreviewCommand { get; }

    public MainViewModel()
    {
        _service = new HostFileService();
        LoadData();

        SaveCommand = ReactiveCommand.Create(SaveData);
        AddCommand = ReactiveCommand.Create(AddRow);
        var canRemove = this.WhenAnyValue(x => x.SelectedHostEntry).Select(x => x != null);
        RemoveCommand = ReactiveCommand.Create(RemoveRow, canRemove);
        PreviewCommand = ReactiveCommand.Create(ShowPreview);
    }

    private void ShowPreview()
    {
        string content = _service.GenerateHostFileContent(HostEntries);
        var previewVm = new PreviewWindowViewModel(content);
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
        UpdateList();
    }

    public void UpdateList()
    {
        this.RaisePropertyChanged(nameof(VisibleHostEntries));
    }

    private void AddRow()
    {
        var newEntry = new HostEntry
        {
            LineNumber = HostEntries.Count + 1,
            IsActive = true,
            IpAddress = "127.0.0.1",
            HostNames = "new-entry.local"
        };
        HostEntries.Add(newEntry);
    }

    private void RemoveRow()
    {
        if (SelectedHostEntry != null)
        {
            HostEntries.Remove(SelectedHostEntry);
            // this.RaisePropertyChanged(nameof(VisibleHostEntries));
            UpdateList();
        }
    }

    private void SaveData()
    {
        try
        {
            _service.SaveHosts(HostEntries);
        }
        catch (System.UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine("Error: Access Denied. Run as Administrator.");
        }
    }
}