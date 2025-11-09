using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopApp.Data;
using ShopApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.ViewModels
{
    public partial class ProductEditViewModel:ObservableObject
    {
        ProductService ps;


        [ObservableProperty]
        Product editedProduct;

        public ProductEditViewModel(ProductService ps)
        {
            this.ps = ps;
            EditedProduct = new Product();
        }

        [RelayCommand]
        public void Add()
        {            
            if (EditedProduct is not null)
            { ps.Add(EditedProduct); }
            EditedProduct = new Product();
        }
        [RelayCommand]
        public void Cancel()
        {
            EditedProduct = new Product();
        }

    }
}
