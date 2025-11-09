using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopApp.Data;
using ShopApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.ViewModels
{
    public partial class ProductsViewModel:ObservableObject
    {
        public ObservableCollection<Product> Products { get; set; }
        
        [ObservableProperty]
        Product selectedProduct;

        IProductsDatabase db;

        public ProductsViewModel(IProductsDatabase db)
        {
            this.db = db;
            Products = new ObservableCollection<Product>();
        }


        [RelayCommand]
        public void Delete()
        {
            db.DeleteProductAsync(SelectedProduct);
            this.Products.Remove(SelectedProduct);
            SelectedProduct = null;
        }

        [RelayCommand]
        public async void Edit()
        {
            
            if (SelectedProduct is not null)
            {
                var param = new ShellNavigationQueryParameters { 
                    { "Product", SelectedProduct}};

                await Shell.Current.GoToAsync("//TabBar/AddNew/ProductEditPage", param);
            }         
        }

        [RelayCommand]
        public void Details()
        {
            if (SelectedProduct is not null)
            {
                var param = new ShellNavigationQueryParameters
                {
                    { "Product", SelectedProduct}
                };
                Shell.Current.GoToAsync("//ProductDetailsPage", param);
            }
        }
        public async Task InitAsync()
        {
            this.Products.Clear();
            var products = await db.GetProductsAsync();
            products.ForEach(p => this.Products.Add(p));
        }


    }
}
