using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.ViewModels
{
    [QueryProperty(nameof(Product), "Product")]
    public partial class ProductDetailsViewModel:ObservableObject
    {
        [ObservableProperty]
        Product product;

        [RelayCommand]
        public void MainPage()
        {
            Shell.Current.GoToAsync("//TabBar/MainPage/Productpage");
        }
        [RelayCommand]
        public void Edit()
        {
            var param = new ShellNavigationQueryParameters { { 
                "Product", Product
                } };
            Shell.Current.GoToAsync("//TabBar/AddNew/ProductEditPage",param);
        }

    }
}
