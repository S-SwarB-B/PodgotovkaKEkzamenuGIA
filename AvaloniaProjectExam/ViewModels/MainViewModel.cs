using AvaloniaProjectExam.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaProjectExam.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        KarpovContext karpovContext = new KarpovContext();

        [ObservableProperty]
        private List<Product>? _products;

        [ObservableProperty]
        private List<String>? _productCategories;

        public MainViewModel()
        {
            Products = karpovContext.Products
                .Include(x => x.ProductType)
                .ToList();

            ProductCategories = karpovContext.ProductCategories.Select(x => x.CategoryName).ToList();
            ProductCategories.Insert(0, "Без сортировки");
        }

        [RelayCommand]
        private void ProductCardOpen(Product product)
        {
            MainWindowViewModel.Instance.CurrentProduct = product;
            MainWindowViewModel.Instance.PageSwitcher = new ProductCardViewModel();
        }


        [ObservableProperty]
        private string _searchBar = "";

        [ObservableProperty]
        private int? _productCategoriesSearch = 0;

        [ObservableProperty]
        private int? _orderSearch = 0;

        [ObservableProperty]
        private int? _countProduct = 0;

        private void Filters()
        {
            Products = karpovContext.Products
                .Include(x => x.ProductType)
                .ToList();

            if (SearchBar != "")
            {
                Products = Products?.Where(x => x.ProductType.TypeName.Contains(SearchBar)).ToList();
            }

            if (OrderSearch != 0)
            {
                if (OrderSearch == 1)
                {
                    Products = Products?.OrderBy(x => x.ProductType.TypeName).ToList();
                }
                else if (OrderSearch == 2)
                {
                    Products = Products?.OrderByDescending(x => x.ProductType.TypeName).ToList();
                }
            }

            if (ProductCategoriesSearch != 0)
            {
                Products = Products?.Where(x => x.ProductCategoryId == ProductCategoriesSearch)
                           .ToList();
            }
            CountProduct = Products?.Count;
        }

        partial void OnSearchBarChanged(string value)
        {
            Filters();
        }

        partial void OnOrderSearchChanged(int? value)
        {
            Filters();
        }

        partial void OnProductCategoriesSearchChanged(int? value)
        {
            Filters();
        }
    }
}
