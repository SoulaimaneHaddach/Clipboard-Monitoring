using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly ClipboardMonitor _monitor;

        public ObservableCollection<ClipboardItem> Items { get; set; }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                RefreshList();
            }
        }
        public ICommand PinCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CopyCommand { get; }
        public MainViewModel(Window window)
        {
            _db = new DatabaseService();
            Items = new ObservableCollection<ClipboardItem>(_db.GetAll());

            _monitor = new ClipboardMonitor(window);
            _monitor.OnClipboardChanged += HandleNewClipboardText;
            _monitor.Start();

            PinCommand = new RelayCommand(obj => TogglePin((ClipboardItem)obj));
            DeleteCommand = new RelayCommand(obj => DeleteItem((ClipboardItem)obj));
            CopyCommand = new RelayCommand(obj => CopyToClipboard((ClipboardItem)obj));
        }

        private void HandleNewClipboardText(string text)
        {
            if (Items.Count > 0 && Items[0].Content == text)
                return;

            var newItem = new ClipboardItem { Content = text };
            _db.Insert(newItem);
e.
            RefreshList();
        }

        private void TogglePin(ClipboardItem item)
        {
            item.IsPinned = !item.IsPinned;
            _db.SetPinned(item.Id, item.IsPinned);
            RefreshList();
        }

        private void DeleteItem(ClipboardItem item)
        {
            _db.Delete(item.Id);
            RefreshList();
        }

        private void CopyToClipboard(ClipboardItem item)
        {
            System.Windows.Clipboard.SetText(item.Content);
        }

        private void RefreshList()
        {
            var all = _db.GetAll();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                all = all
                    .Where(i => i.Content.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var ordered = all.OrderByDescending(i => i.IsPinned)
                              .ThenByDescending(i => i.CopiedAt);

            Items.Clear();
            foreach (var item in ordered)
                Items.Add(item);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
    public class RelayCommand : ICommand
    {
        private readonly System.Action<object> _execute;

        public RelayCommand(System.Action<object> execute)
        {
            _execute = execute;
        }

        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _execute(parameter);

        public event System.EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}