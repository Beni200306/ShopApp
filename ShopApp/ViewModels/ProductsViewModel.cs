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
        }


        [RelayCommand]
        public void Delete()
        {
            
        }
        public void AddProduct(Product p)
        {
            
        }

        public async Task InitAsync()
        {
            this.Products.Clear();
            var products = await db.GetProductsAsync();
            products.ForEach(p => this.Products.Add(p));
        }
    }
}
