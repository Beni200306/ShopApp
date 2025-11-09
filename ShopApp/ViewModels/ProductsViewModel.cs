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

        ProductService ps;

        public ProductsViewModel(ProductService ps)
        {
            Products = new ObservableCollection<Product>();
            this.ps = ps;
            foreach (Product item in ps.products)
            {
                Products.Add(item);
            }
        }
        [RelayCommand]
        public void Delete()
        {
            if (SelectedProduct is not null)
            {
                Products.Remove(SelectedProduct);
            }
        }
        public void Init()
        {
            Products = new ObservableCollection<Product>();
            foreach (Product item in ps.products)
            {
                Products.Add(item);
            }
        }
    }
}
