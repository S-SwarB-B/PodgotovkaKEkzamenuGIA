using AvaloniaProjectExam.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaProjectExam.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase _pageSwitcher = new MainViewModel();

        [ObservableProperty]
        private Product? _currentProduct = null;

        public static MainWindowViewModel? Instance { get; set; }

        public MainWindowViewModel()
        {
            Instance = this;
        }
    }
}
