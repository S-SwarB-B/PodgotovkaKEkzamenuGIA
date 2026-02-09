using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaProjectExam.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        ViewModelBase _pageSwitcher = new MainViewModel();

        public static MainWindowViewModel? Instance { get; set; }

        public MainWindowViewModel()
        {
            Instance = this;
        }
    }
}
