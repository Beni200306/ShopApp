using CommunityToolkit.Mvvm.ComponentModel;
using ShopApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.ViewModels
{
    public class ProductsViewModel:ObservableObject
    {
        public ObservableCollection<Product> Products { get; set; }
        public ProductsViewModel()
        {
            Products = new ObservableCollection<Product>();
            Products.Add(new Product() { Name="Próba", Price=1500});
            Products.Add(new Product() { Name="Próba2", Price=2300});
        }
    }
}
