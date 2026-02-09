using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaProjectExam.ViewModels;

namespace AvaloniaProjectExam.Views;

public partial class ProductCardView : UserControl
{
    public ProductCardView()
    {
        InitializeComponent();
        DataContext = new ProductCardViewModel();
    }
}