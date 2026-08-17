using ClipboardManager.Commands;
using ClipboardManager.Models;
using ClipboardManager.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace ClipboardManager.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ClipboardMonitor _clipboardMonitor;
    private readonly DatabaseService _databaseService;

    private ClipboardItem? _selectedItem;
    private string _searchText = string.Empty;

    public ObservableCollection<ClipboardItem> ClipboardItems { get; }
        = new();

    public ICollectionView ClipboardItemsView { get; }

    public ClipboardItem? SelectedItem
    {
        get => _selectedItem;

        set
        {
            _selectedItem = value;
            OnPropertyChanged();
        }
    }

    public string SearchText
    {
        get => _searchText;

        set
        {
            _searchText = value;
            OnPropertyChanged();

            ClipboardItemsView.Refresh();
        }
    }

    public ICommand CopyCommand { get; }

    public ICommand PinCommand { get; }

    public ICommand DeleteCommand { get; }

    public MainViewModel()
    {
        _databaseService = new DatabaseService();

        LoadItems();

        ClipboardItemsView =
            CollectionViewSource.GetDefaultView(ClipboardItems);

        ClipboardItemsView.Filter = FilterItems;

        CopyCommand = new RelayCommand(CopyItem);

        PinCommand = new RelayCommand(TogglePin);

        DeleteCommand = new RelayCommand(DeleteItem);

        _clipboardMonitor = new ClipboardMonitor();

        _clipboardMonitor.ClipboardChanged += OnClipboardChanged;

        _clipboardMonitor.Start();
    }

    private void LoadItems()
    {
        var items = _databaseService.GetItems();

        foreach (var item in items)
        {
            ClipboardItems.Add(item);
        }
    }

    private bool FilterItems(object obj)
    {
        if (obj is not ClipboardItem item)
            return false;

        if (string.IsNullOrWhiteSpace(SearchText))
            return true;

        return item.Content.Contains(
            SearchText,
            StringComparison.OrdinalIgnoreCase
        );
    }

    private void OnClipboardChanged(string text)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            var existingItem = ClipboardItems
                .FirstOrDefault(x => x.Content == text);

            if (existingItem != null)
            {
                return;
            }

            var newItem = _databaseService.AddItem(text);

            ClipboardItems.Insert(0, newItem);
        });
    }

    private void CopyItem(object? parameter)
    {
        if (parameter is not ClipboardItem item)
            return;

        try
        {
            Clipboard.SetText(item.Content);
        }
        catch
        {
        }
    }

    private void TogglePin(object? parameter)
    {
        if (parameter is not ClipboardItem item)
            return;

        _databaseService.TogglePin(item);

        ClipboardItems.Remove(item);

        if (item.IsPinned)
        {
            ClipboardItems.Insert(0, item);
        }
        else
        {
            ClipboardItems.Add(item);
        }

        ClipboardItemsView.Refresh();
    }

    private void DeleteItem(object? parameter)
    {
        if (parameter is not ClipboardItem item)
            return;

        _databaseService.DeleteItem(item.Id);

        ClipboardItems.Remove(item);
    }

    public void Stop()
    {
        _clipboardMonitor.Stop();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName)
        );
    }
}