using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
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
        IProductsDatabase db;
        public ObservableCollection<Product> Products { get; set; }
        
        [ObservableProperty]
        Product selectedProduct;


        public ProductsViewModel(IProductsDatabase db)
        {
            this.db = db;
            Products = new ObservableCollection<Product>();
        }


        [RelayCommand]
        public void Delete()
        {
            if (SelectedProduct is null)
            {
                WeakReferenceMessenger.Default.Send("Válaszd ki a törölni kívánt terméket.");
                return;
            }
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
            else
            {
                WeakReferenceMessenger.Default.Send("Válaszd ki a módosítani kívánt terméket.");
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
            else
            {
                WeakReferenceMessenger.Default.Send("Válassz ki egy terméket.");
            }
        }
        public async Task InitAsync()
        {
            this.Products.Clear();
            var products = await db.GetProductsAsync();
            products.ForEach(p => this.Products.Add(p));
        }

        [RelayCommand]
        public async Task ShareAsync()
        {
            if (SelectedProduct is null)
            {
                WeakReferenceMessenger.Default.Send("Válassz ki egy terméket.");
                return;
            }
            if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                await Share.Default.RequestAsync(new ShareTextRequest()
                {
                    Title = "Share Product",
                    Text = SelectedProduct.ToString()
                });
            }
            else
            {
                WeakReferenceMessenger.Default.Send("Nincs internet kapcsolat");
            }
        }


    }
}
